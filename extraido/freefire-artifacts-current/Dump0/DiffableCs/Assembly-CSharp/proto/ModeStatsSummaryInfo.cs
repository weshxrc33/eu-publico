// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ModeStatsSummaryInfo : IMessage // TypeDefIndex: 6658
{

	// Fields
	[ProtoMember(1)]
	public uint reached_heroic_cnt; // 0x10
	[ProtoMember(2)]
	public uint max_score; // 0x14

	// Methods

	// RVA: 0x3A85014 Offset: 0x3A85014 VA: 0x3A85014
	public void .ctor() { }

	// RVA: 0x3A8501C Offset: 0x3A8501C VA: 0x3A8501C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
