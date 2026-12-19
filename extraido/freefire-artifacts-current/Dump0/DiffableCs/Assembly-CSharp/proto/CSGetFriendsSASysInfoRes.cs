// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFriendsSASysInfoRes // TypeDefIndex: 10177
{

	// Fields
	[ProtoMember(1)]
	public List<CSGetFriendsSASysInfoRes.FriendInfo> friend_infos; // 0x10
	[ProtoMember(2)]
	public uint self_liked_count; // 0x18

	// Methods

	// RVA: 0x3DBB970 Offset: 0x3DBB970 VA: 0x3DBB970
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class FriendInfo // TypeDefIndex: 10176
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint total_prestige; // 0x18
	[ProtoMember(3)]
	public SASysModeMatchData br_data; // 0x20
	[ProtoMember(4)]
	public SASysModeMatchData cs_data; // 0x28
	[ProtoMember(5)]
	public uint liked_count; // 0x30
	[ProtoMember(6)]
	public bool is_liked; // 0x34
	[ProtoMember(7)]
	public uint flame_level; // 0x38
	[ProtoMember(8)]
	public uint choose_clan_id; // 0x3C
	[ProtoMember(9)]
	[DefaultValue("")]
	public string role_cdn_url; // 0x40

	// Methods

	// RVA: 0x3DBB9FC Offset: 0x3DBB9FC VA: 0x3DBB9FC
	public void .ctor() { }
}
