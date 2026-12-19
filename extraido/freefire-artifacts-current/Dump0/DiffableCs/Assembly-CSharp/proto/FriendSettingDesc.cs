// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FriendSettingDesc : IMessage // TypeDefIndex: 10460
{

	// Fields
	[ProtoMember(1)]
	public uint friend_limited; // 0x10
	[ProtoMember(2)]
	public List<string> open_recommend_list_filter_regions; // 0x18
	[ProtoMember(3)]
	public uint membership_friend_limited; // 0x20
	[ProtoMember(4)]
	public uint un_active_friend_threshold; // 0x24
	[ProtoMember(5)]
	public uint intimacy_remind_limit; // 0x28
	[ProtoMember(6)]
	public uint prime_friend_limited_add; // 0x2C
	[ProtoMember(7)]
	public List<string> open_cross_regions; // 0x30
	[ProtoMember(8)]
	public List<string> open_cross_regions_special; // 0x38
	[ProtoMember(9)]
	public uint friend_daily_leaderboard_size; // 0x40

	// Methods

	// RVA: 0x3EC65D4 Offset: 0x3EC65D4 VA: 0x3EC65D4
	public void .ctor() { }

	// RVA: 0x3EC66A8 Offset: 0x3EC66A8 VA: 0x3EC66A8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
