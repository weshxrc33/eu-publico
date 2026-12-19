// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimeLevelDesc : IMessage // TypeDefIndex: 10732
{

	// Fields
	[ProtoMember(1)]
	public uint level; // 0x10
	[ProtoMember(2)]
	public int points; // 0x14
	[ProtoMember(3)]
	public uint badge; // 0x18
	[ProtoMember(4)]
	public uint profile_skin; // 0x1C
	[ProtoMember(5)]
	public uint profile_ani; // 0x20
	[ProtoMember(6)]
	public uint interface_skin; // 0x24
	[ProtoMember(7)]
	public uint set_share; // 0x28
	[ProtoMember(8)]
	public uint avatar_frame; // 0x2C
	[ProtoMember(9)]
	public uint name_color; // 0x30
	[ProtoMember(10)]
	public uint festival; // 0x34
	[ProtoMember(11)]
	public uint big_screen; // 0x38
	[ProtoMember(12)]
	public uint matchmaking_blacklist; // 0x3C
	[ProtoMember(13)]
	public uint add_set; // 0x40
	[ProtoMember(14)]
	public uint add_friend; // 0x44
	[ProtoMember(15)]
	public uint exclusive_shop; // 0x48
	[ProtoMember(16)]
	public uint exclusive_gacha; // 0x4C
	[ProtoMember(17)]
	public uint emote; // 0x50
	[ProtoMember(18)]
	public uint avatar_banner1; // 0x54
	[ProtoMember(19)]
	public uint avatar_banner2; // 0x58
	[ProtoMember(20)]
	public uint avatar_banner3; // 0x5C
	[ProtoMember(21)]
	public uint gloo_wall; // 0x60
	[ProtoMember(22)]
	public uint prime_leader_board; // 0x64
	[ProtoMember(23)]
	public uint profile_badge; // 0x68

	// Methods

	// RVA: 0x3FBEFB4 Offset: 0x3FBEFB4 VA: 0x3FBEFB4
	public void .ctor() { }

	// RVA: 0x3FBEFBC Offset: 0x3FBEFBC VA: 0x3FBEFBC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
