// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWinterLand24BInfoRes // TypeDefIndex: 9544
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public bool is_free; // 0x20
	[ProtoMember(4)]
	public List<WinterLand24BFriendInfo> friends; // 0x28
	[ProtoMember(5)]
	public uint cur_friend_token_num; // 0x30

	// Methods

	// RVA: 0x3DAE2E0 Offset: 0x3DAE2E0 VA: 0x3DAE2E0
	public void .ctor() { }
}
