// Dll : System.dll
// Namespace: System.Net.NetworkInformation
internal class LinuxNetworkInterfaceAPI : UnixNetworkInterfaceAPI // TypeDefIndex: 43357
{

	// Methods

	// RVA: 0x8CC5074 Offset: 0x8CC5074 VA: 0x8CC5074
	private static void FreeInterfaceAddresses(IntPtr ifap) { }

	// RVA: 0x8CC519C Offset: 0x8CC519C VA: 0x8CC519C
	private static int GetInterfaceAddresses(out IntPtr ifap) { }

	// RVA: 0x8CC52C4 Offset: 0x8CC52C4 VA: 0x8CC52C4 Slot: 4
	public override NetworkInterface[] GetAllNetworkInterfaces() { }

	// RVA: 0x8CC6128 Offset: 0x8CC6128 VA: 0x8CC6128
	public void .ctor() { }
}
