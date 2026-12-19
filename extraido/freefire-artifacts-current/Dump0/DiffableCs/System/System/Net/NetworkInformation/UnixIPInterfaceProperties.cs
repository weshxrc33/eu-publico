// Dll : System.dll
// Namespace: System.Net.NetworkInformation
internal abstract class UnixIPInterfaceProperties : IPInterfaceProperties // TypeDefIndex: 43374
{

	// Fields
	protected UnixNetworkInterface iface; // 0x10
	private List<IPAddress> addresses; // 0x18
	private static Regex ns; // 0x0
	private static Regex search; // 0x8

	// Properties
	public override UnicastIPAddressInformationCollection UnicastAddresses { get; }

	// Methods

	// RVA: 0x8CC33B0 Offset: 0x8CC33B0 VA: 0x8CC33B0
	public void .ctor(UnixNetworkInterface iface, List<IPAddress> addresses) { }

	// RVA: 0x8CC7894 Offset: 0x8CC7894 VA: 0x8CC7894 Slot: 4
	public override UnicastIPAddressInformationCollection get_UnicastAddresses() { }

	// RVA: 0x8CC7C04 Offset: 0x8CC7C04 VA: 0x8CC7C04
	private static void .cctor() { }
}
