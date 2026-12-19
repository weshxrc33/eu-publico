// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditAwardDesc : IMessage // TypeDefIndex: 10762
{

	// Fields
	[ProtoMember(1)]
	public uint index; // 0x10
	[ProtoMember(2)]
	public ECreditScore.AwardType award_type; // 0x14
	[ProtoMember(3)]
	public uint need_credit_score; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> rewards; // 0x20

	// Methods

	// RVA: 0x3FC11AC Offset: 0x3FC11AC VA: 0x3FC11AC
	public void .ctor() { }

	// RVA: 0x3FC1238 Offset: 0x3FC1238 VA: 0x3FC1238 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
