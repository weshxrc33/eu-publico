// Dll : System.dll
// Namespace: System.Net.NetworkInformation
internal struct ifaddrs // TypeDefIndex: 43360
{

	// Fields
	public IntPtr ifa_next; // 0x0
	public string ifa_name; // 0x8
	public uint ifa_flags; // 0x10
	public IntPtr ifa_addr; // 0x18
	public IntPtr ifa_netmask; // 0x20
	public ifa_ifu ifa_ifu; // 0x28
	public IntPtr ifa_data; // 0x30
}
