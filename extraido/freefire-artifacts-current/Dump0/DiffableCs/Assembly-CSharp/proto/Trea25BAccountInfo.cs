// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Trea25BAccountInfo // TypeDefIndex: 9906
{

	// Fields
	[ProtoMember(1)]
	public uint goldenshovel_count; // 0x10
	[ProtoMember(2)]
	public uint daily_be_helped_count; // 0x14
	[ProtoMember(3)]
	public long update_time; // 0x18
	[ProtoMember(4)]
	public long help_send_time; // 0x20
	[ProtoMember(5)]
	public List<Trea25BMapInfo> maps; // 0x28
	[ProtoMember(6)]
	public List<Trea25BAccountInfo.HelpFriendInfo> help_friend_infos; // 0x30
	[ProtoMember(7)]
	public Trea25BAccountInfo.EAccountTag account_tag; // 0x38
	[ProtoMember(8)]
	public long account_tag_update_time; // 0x40
	[ProtoMember(9)]
	public uint continuous_mining_obstacles_count; // 0x48
	[ProtoMember(10)]
	public bool is_already_event_push; // 0x4C

	// Methods

	// RVA: 0x3DB5868 Offset: 0x3DB5868 VA: 0x3DB5868
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class HelpFriendInfo // TypeDefIndex: 9904
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint help_count; // 0x18

	// Methods

	// RVA: 0x3DB5948 Offset: 0x3DB5948 VA: 0x3DB5948
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EAccountTag // TypeDefIndex: 9905
{

	// Fields
	public int value__; // 0x0
	public const Trea25BAccountInfo.EAccountTag EAT_NONE = 0;
	public const Trea25BAccountInfo.EAccountTag EAT_ODD = 1;
	public const Trea25BAccountInfo.EAccountTag EAT_EVEN = 2;
}
