// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingCertificationSummary : IMessage // TypeDefIndex: 7465
{

	// Fields
	[ProtoMember(1)]
	public uint rank_stage; // 0x10
	[ProtoMember(2)]
	public ERankingCertification.Level certification_level; // 0x14
	[ProtoMember(3)]
	public float peak_rating; // 0x18

	// Methods

	// RVA: 0x3A93328 Offset: 0x3A93328 VA: 0x3A93328
	public void .ctor() { }

	// RVA: 0x3A93330 Offset: 0x3A93330 VA: 0x3A93330 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
