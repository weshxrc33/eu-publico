// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRankingAwardExhibitDesc : IMessage // TypeDefIndex: 10498
{

	// Fields
	[ProtoMember(1)]
	public uint module; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] id_award_exhibit; // 0x18

	// Methods

	// RVA: 0x3FB61C8 Offset: 0x3FB61C8 VA: 0x3FB61C8
	public void .ctor() { }

	// RVA: 0x3FB61D0 Offset: 0x3FB61D0 VA: 0x3FB61D0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
