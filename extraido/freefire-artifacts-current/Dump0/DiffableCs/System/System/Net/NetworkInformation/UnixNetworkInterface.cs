// Dll : System.dll
// Namespace: System.Net.NetworkInformation
internal abstract class UnixNetworkInterface : NetworkInterface // TypeDefIndex: 43376
{

	// Fields
	protected IPInterfaceProperties ipproperties; // 0x10
	private string name; // 0x18
	protected List<IPAddress> addresses; // 0x20
	private byte[] macAddress; // 0x28
	private NetworkInterfaceType type; // 0x30

	// Properties
	public override string Name { get; }

	// Methods

	// RVA: 0x8CC4DC4 Offset: 0x8CC4DC4 VA: 0x8CC4DC4
	internal void .ctor(string name) { }

	// RVA: 0x8CC4B8C Offset: 0x8CC4B8C VA: 0x8CC4B8C
	internal void AddAddress(IPAddress address) { }

	// RVA: 0x8CC4C58 Offset: 0x8CC4C58 VA: 0x8CC4C58
	internal void SetLinkLayerInfo(int index, byte[] macAddress, NetworkInterfaceType type) { }

	// RVA: 0x8CC7CE4 Offset: 0x8CC7CE4 VA: 0x8CC7CE4 Slot: 4
	public override string get_Name() { }
}
