// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAllFriendDescRes : IMessage // TypeDefIndex: 8157
{

	// Fields
	[ProtoMember(2)]
	public List<RelationTypeInfoDesc> relation_type_info_desc; // 0x10
	[ProtoMember(3)]
	public FriendSettingDesc friend_setting_desc; // 0x18
	[ProtoMember(4)]
	public InviteAbtestDesc invite_abtest_desc; // 0x20
	[ProtoMember(5)]
	public List<ItemIntimacyOverrideDesc> item_intimacy_override_desc; // 0x28
	[ProtoMember(6)]
	public MatchmakingBlacklistParamDesc matchmaking_blacklist_desc; // 0x30
	[ProtoMember(7)]
	public bool whisper_friend_cross_region_enable; // 0x38

	// Methods

	// RVA: 0x3BA7C30 Offset: 0x3BA7C30 VA: 0x3BA7C30
	public void .ctor() { }

	// RVA: 0x3BA7D10 Offset: 0x3BA7D10 VA: 0x3BA7D10 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
