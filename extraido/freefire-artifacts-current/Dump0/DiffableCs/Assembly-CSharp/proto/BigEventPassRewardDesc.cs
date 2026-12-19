// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventPassRewardDesc // TypeDefIndex: 10641
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x14
	[ProtoMember(3)]
	public uint big_event_badge_id; // 0x18
	[ProtoMember(4)]
	public uint required_badge_num; // 0x1C
	[ProtoMember(5)]
	public bool is_elite_award; // 0x20
	[ProtoMember(6)]
	public BigEventEPAward reward; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string award_cdn_url; // 0x30

	// Methods

	// RVA: 0x3FBBD1C Offset: 0x3FBBD1C VA: 0x3FBBD1C
	public void .ctor() { }
}
