// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EPDailyProcessRewardDesc : IMessage // TypeDefIndex: 10387
{

	// Fields
	[ProtoMember(1)]
	public uint ep_event_id; // 0x10
	[ProtoMember(2)]
	public uint node_id; // 0x14
	[ProtoMember(3)]
	public uint challenge_num; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> awards; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string award_end_time; // 0x28
	[ProtoMember(6)]
	public long award_end_timestamp; // 0x30

	// Methods

	// RVA: 0x3EBF568 Offset: 0x3EBF568 VA: 0x3EBF568
	public void .ctor() { }

	// RVA: 0x3EBF620 Offset: 0x3EBF620 VA: 0x3EBF620 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
