// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ModeStatsScoreUpdateNtf // TypeDefIndex: 2040
{

	// Fields
	[ProtoMember(1)]
	public uint score_before; // 0x10
	[ProtoMember(2)]
	public uint score_after; // 0x14
	[ProtoMember(3)]
	public List<ModeStatsScoreDetail> score_update_details; // 0x18

	// Methods

	// RVA: 0x220B8E8 Offset: 0x220B8E8 VA: 0x220B8E8
	public void .ctor() { }
}
