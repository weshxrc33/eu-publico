// Dll : System.dll
// Namespace: System.Net.NetworkInformation
internal sealed class AixNetworkInterface : UnixNetworkInterface // TypeDefIndex: 43351
{

	// Fields
	private uint _ifa_flags; // 0x34
	private int _ifru_mtu; // 0x38

	// Methods

	// RVA: 0x8CC4B58 Offset: 0x8CC4B58 VA: 0x8CC4B58
	internal void .ctor(string name, uint ifa_flags, int ifru_mtu) { }

	// RVA: 0x8CC4E6C Offset: 0x8CC4E6C VA: 0x8CC4E6C Slot: 5
	public override IPInterfaceProperties GetIPProperties() { }
}
