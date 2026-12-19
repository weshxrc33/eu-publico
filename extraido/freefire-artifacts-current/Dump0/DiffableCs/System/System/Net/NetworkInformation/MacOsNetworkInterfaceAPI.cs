// Dll : System.dll
// Namespace: System.Net.NetworkInformation
internal class MacOsNetworkInterfaceAPI : UnixNetworkInterfaceAPI // TypeDefIndex: 43368
{

	// Fields
	protected readonly int AF_INET6; // 0x10

	// Methods

	// RVA: 0x8CC6860 Offset: 0x8CC6860 VA: 0x8CC6860
	public void .ctor() { }

	// RVA: 0x8CC4FB4 Offset: 0x8CC4FB4 VA: 0x8CC4FB4
	protected void .ctor(int AF_INET6) { }

	// RVA: 0x8CC688C Offset: 0x8CC688C VA: 0x8CC688C Slot: 4
	public override NetworkInterface[] GetAllNetworkInterfaces() { }
}
