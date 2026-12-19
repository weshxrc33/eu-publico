// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetVeteranInfoRes // TypeDefIndex: 8545
{

	// Fields
	[ProtoMember(1)]
	public CSGetVeteranConfigDescRes config_desc; // 0x10
	[ProtoMember(2)]
	public CSGetVeteranTaskDescRes task_desc; // 0x18
	[ProtoMember(3)]
	public CSGetVeteranTaskInfoRes task_info; // 0x20
	[ProtoMember(4)]
	public List<VeteranRightsDesc> rights_desc; // 0x28
	[ProtoMember(5)]
	public List<VeteranModeDesc> mode_desc; // 0x30
	[ProtoMember(6)]
	public uint cs_rank; // 0x38

	// Methods

	// RVA: 0x3C9AF30 Offset: 0x3C9AF30 VA: 0x3C9AF30
	public void .ctor() { }
}
