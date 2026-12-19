// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RankingCertificationSummary : IMessage // TypeDefIndex: 2444
{

	// Fields
	[ProtoMember(1)]
	public uint rank_stage; // 0x10
	[ProtoMember(2)]
	public uint certification_level; // 0x14
	[ProtoMember(3)]
	public float peak_rating; // 0x18

	// Methods

	// RVA: 0x2317468 Offset: 0x2317468 VA: 0x2317468
	public void .ctor() { }

	// RVA: 0x2317470 Offset: 0x2317470 VA: 0x2317470 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
