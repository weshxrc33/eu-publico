// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetRecommendedFriendRes // TypeDefIndex: 8121
{

	// Fields
	[ProtoMember(1)]
	public List<AccountInfoWithPresence> rand_friend_list; // 0x10
	[ProtoMember(2)]
	public List<AccountInfoWithPresence> common_friend_list; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] common_friend_nums; // 0x20
	[ProtoMember(4)]
	public uint recommend_source; // 0x28
	[ProtoMember(5)]
	public List<CommonFriendIdList> common_friend_id_lists; // 0x30

	// Methods

	// RVA: 0x3BA7240 Offset: 0x3BA7240 VA: 0x3BA7240
	public void .ctor() { }
}
