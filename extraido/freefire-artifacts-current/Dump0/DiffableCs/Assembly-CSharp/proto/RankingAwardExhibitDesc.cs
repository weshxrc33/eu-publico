// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingAwardExhibitDesc : IMessage // TypeDefIndex: 10350
{

	// Fields
	[ProtoMember(1)]
	public uint module; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] id_award_exhibit; // 0x18

	// Methods

	// RVA: 0x3EBC114 Offset: 0x3EBC114 VA: 0x3EBC114
	public void .ctor() { }

	// RVA: 0x3EBC11C Offset: 0x3EBC11C VA: 0x3EBC11C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
