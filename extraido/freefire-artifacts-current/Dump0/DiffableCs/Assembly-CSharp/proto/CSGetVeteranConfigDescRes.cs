// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetVeteranConfigDescRes // TypeDefIndex: 7893
{

	// Fields
	[ProtoMember(1)]
	public List<VeteranAwardDesc> veteran_award; // 0x10
	[ProtoMember(3)]
	public VeteranConfigDesc veteran_config; // 0x18
	[ProtoMember(4)]
	public List<TeamUpBonusVeteranDesc> bonus_veteran_config; // 0x20
	[ProtoMember(7)]
	public List<VeteranModeMainDesc> vet_mode_main_configs; // 0x28
	[ProtoMember(8)]
	public List<VeteranModeSubDesc> vet_mode_sub_configs; // 0x30

	// Methods

	// RVA: 0x3B9DFEC Offset: 0x3B9DFEC VA: 0x3B9DFEC
	public void .ctor() { }
}
