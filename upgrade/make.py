"""Build patches for the supplied baselines and verify every decoded segment independently."""
from pathlib import Path
import gzip, hashlib, struct, sys

root = Path(__file__).resolve().parent
target_id = 10602
target_label = "10.6.2"
baselines = {
    10500: "BC87C40C27A74285F4237F1C1AC0EA42C79715870B1B490EEBB7994BF1BDC8DD",
    10501: "A73F70B68A0A3B63A1944F7E9C89DE9F937AC6ED146417C688BC416F6BB05255",
    10502: "25D8D560BC684EBC2169D612FCE4DFB64B769709D5AA90EEE440B3AA3A62B56B",
    10503: "9159634B055DF68569E74CA7BD9FA43DA4E701F4A3F79DAFA4D3D58332EA7B48",
    10600: "A5A11FDC16D4760FB4D9C9C4ADBFC31488E7728E162D2630A6C7857BCAED3C10",
    10601: "807D6085EC04A24734D819402181F642B41D716E0A6B33CD26320B898ECA70D2",
}

def sha(data):
    return hashlib.sha256(data).hexdigest().upper()

def same(x,y,a,b,limit,reverse):
    l,r=0,limit+1
    while l+1<r:
        m=(l+r)//2
        match=x[a-m:a]==y[b-m:b] if reverse else x[a:a+m]==y[b:b+m]
        if match:l=m
        else:r=m
    return l
def segments(x,y):
    # Match long stretches of unchanged art, sound and compiled resources.
    # Search near the previous offset first to keep builds reproducible and fast.
    start=pos=offset=0
    while pos+4096<=len(y):
        token=y[pos:pos+4096]
        loc=x.find(token,max(0,pos+offset-131072),pos+offset+131072)
        if loc<0:
            pos+=1024
            continue
        before=same(x,y,loc,pos,min(loc,pos-start),True)
        if start<pos-before: yield -1,y[start:pos-before]
        tail=same(x,y,loc+4096,pos+4096,min(len(x)-loc,len(y)-pos)-4096,False)
        n=before+4096+tail
        yield loc-before,n
        offset=loc-pos
        start=pos=pos+4096+tail
    if start!=len(y):yield -1,y[start:]

def build(version, source, new):
    old = Path(source).read_bytes()
    if sha(old) != baselines[version]:
        raise ValueError(f"Unexpected baseline {version}")
    parts = list(segments(old, new))
    if not 1 <= len(parts) <= 4096:
        raise ValueError("Too many delta segments")
    output = root / f"from{version}.gz"
    header = struct.pack('<iii', target_id, version, len(parts))
    with output.open('wb') as dest, gzip.GzipFile(filename='', mode='wb', fileobj=dest, compresslevel=9, mtime=0) as w:
        w.write(header)
        for src, what in parts:
            w.write(struct.pack('<ii', src, len(what) if src < 0 else what))
            if src < 0:
                w.write(what)
    with gzip.open(output, 'rb') as stream:
        if stream.read(len(header)) != header:
            raise ValueError("Wrong patch header")
        i = 0
        for _ in parts:
            src, n = struct.unpack('<ii', stream.read(8))
            piece = stream.read(n) if src < 0 else old[src:src+n]
            if len(piece) != n or new[i:i+n] != piece:
                raise ValueError(f"Mismatch at offset {i}")
            i += n
        if i != len(new) or stream.read():
            raise ValueError("Unexpected patch length")
    print(f"Verified {version} -> {target_id}, {len(parts)} segments, {output.stat().st_size} bytes")
    return len(old)

def main():
    if len(sys.argv) != len(baselines)+2:
        raise ValueError("Expected 10.5.0, 10.5.1, 10.5.2, 10.5.3, 10.6.0, 10.6.1, then 10.6.2")
    *sources, target = sys.argv[1:]
    new = Path(target).read_bytes()
    target_hash = sha(new)
    if not (32768000 < len(new) < 134217728 and new.startswith(b'MZ')) or target_hash in baselines.values():
        raise ValueError(f"An original {target_label} target EXE is required")
    records = []
    for version, source in zip(baselines, sources):
        if source == "-":
            continue
        size = build(version, source, new)
        label = f'{version // 1000}.{version // 100 % 10}.{version % 100}'
        records.append(f'        new Baseline({version}, "{label}", {size}, "{baselines[version]}", "From{version}.gz"),')
    if not records:
        raise ValueError("Supply at least one baseline EXE")
    (root / "Payload.g.cs").write_text(
        'static partial class Upgrade {\n'
        f'    internal const int NewVersion={target_id}, NewSize={len(new)};\n'
        f'    internal const string NewLabel="{target_label}", NewHash="{target_hash}";\n'
        '    static readonly Baseline[] Originals={\n' + '\n'.join(records) + '\n    };\n'
        '}\n', encoding='utf8')
    print(target_label, "SHA-256:", target_hash)

if __name__ == "__main__":
    main()
