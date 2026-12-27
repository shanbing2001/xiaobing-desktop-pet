// The standalone csc build otherwise runs with legacy runtime compatibility
// switches, even when launched on a machine with .NET Framework 4.8 installed.
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]
