// Dll : System.dll
// Namespace: System.Net.NetworkInformation
internal sealed class MacOsNetworkInterface : UnixNetworkInterface // TypeDefIndex: 43369
{

	// Fields
	private uint _ifa_flags; // 0x34

	// Methods

	// RVA: 0x8CC7538 Offset: 0x8CC7538 VA: 0x8CC7538
	internal void .ctor(string name, uint ifa_flags) { }

	// RVA: 0x8CC75A0 Offset: 0x8CC75A0 VA: 0x8CC75A0 Slot: 5
	public override IPInterfaceProperties GetIPProperties() { }
}
