// Dll : System.dll
// Namespace: System.Net.NetworkInformation
internal abstract class UnixNetworkInterfaceAPI : NetworkInterfaceFactory // TypeDefIndex: 43375
{

	// Methods

	// RVA: 0x8CC5230 Offset: 0x8CC5230 VA: 0x8CC5230
	protected static extern int getifaddrs(out IntPtr ifap) { }

	// RVA: 0x8CC5108 Offset: 0x8CC5108 VA: 0x8CC5108
	protected static extern void freeifaddrs(IntPtr ifap) { }

	// RVA: 0x8CC4DBC Offset: 0x8CC4DBC VA: 0x8CC4DBC
	protected void .ctor() { }
}
