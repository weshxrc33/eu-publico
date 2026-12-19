// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountFriendRes : IMessage // TypeDefIndex: 6754
{

	// Fields
	[ProtoMember(1)]
	public List<AccountInfoWithPresence> friends; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] star_friends; // 0x18
	[ProtoMember(3)]
	public List<FriendAliasInfo> friends_alias_info; // 0x20

	// Methods

	// RVA: 0x3A86310 Offset: 0x3A86310 VA: 0x3A86310
	public void .ctor() { }

	// RVA: 0x3A863F0 Offset: 0x3A863F0 VA: 0x3A863F0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
