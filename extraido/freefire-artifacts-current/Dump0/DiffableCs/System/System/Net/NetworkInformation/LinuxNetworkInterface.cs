// Dll : System.dll
// Namespace: System.Net.NetworkInformation
internal sealed class LinuxNetworkInterface : UnixNetworkInterface // TypeDefIndex: 43358
{

	// Fields
	private string iface_path; // 0x38
	private string iface_operstate_path; // 0x40
	private string iface_flags_path; // 0x48

	// Properties
	internal string IfacePath { get; }

	// Methods

	// RVA: 0x8CC6130 Offset: 0x8CC6130 VA: 0x8CC6130
	internal string get_IfacePath() { }

	// RVA: 0x8CC5F3C Offset: 0x8CC5F3C VA: 0x8CC5F3C
	internal void .ctor(string name) { }

	// RVA: 0x8CC6138 Offset: 0x8CC6138 VA: 0x8CC6138 Slot: 5
	public override IPInterfaceProperties GetIPProperties() { }
}
