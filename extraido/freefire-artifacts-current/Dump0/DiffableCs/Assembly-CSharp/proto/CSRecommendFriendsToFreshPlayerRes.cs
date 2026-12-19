// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRecommendFriendsToFreshPlayerRes // TypeDefIndex: 8155
{

	// Fields
	[ProtoMember(1)]
	public List<CSRecommendFriendsToFreshPlayerRes.Player> players; // 0x10
	[ProtoMember(2)]
	public uint page_show_count; // 0x18

	// Methods

	// RVA: 0x3BA7A60 Offset: 0x3BA7A60 VA: 0x3BA7A60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Player // TypeDefIndex: 8154
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic account_info; // 0x10
	[ProtoMember(2)]
	public EFriend.FreshPlayerRecommendSource source; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string social_willingness; // 0x20
	[ProtoMember(4)]
	public uint booyah_times; // 0x28
	[ProtoMember(5)]
	public uint saving_times; // 0x2C
	[ProtoMember(6)]
	public uint match_times; // 0x30

	// Methods

	// RVA: 0x3BA7AEC Offset: 0x3BA7AEC VA: 0x3BA7AEC
	public void .ctor() { }
}
