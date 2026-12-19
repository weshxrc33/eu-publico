// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SocialHallInfo // TypeDefIndex: 2440
{

	// Fields
	[ProtoMember(1)]
	public uint arena_streak_wins; // 0x10
	[ProtoMember(2)]
	public uint dance_time; // 0x14
	[ProtoMember(3)]
	public uint dance_title_level; // 0x18
	[ProtoMember(4)]
	public uint choose_title; // 0x1C
	[ProtoMember(5)]
	public uint total_streak_wins; // 0x20
	[ProtoMember(6)]
	public List<PrivilegeItemInfo> privilege_items; // 0x28
	[ProtoMember(7)]
	public uint social_hall_peak_rank_pos; // 0x30
	[ProtoMember(8)]
	public uint social_hall_cs_peak_rank_pos; // 0x34
	[ProtoMember(9)]
	public uint arena_title_level; // 0x38

	// Methods

	// RVA: 0x23173C4 Offset: 0x23173C4 VA: 0x23173C4
	public void .ctor() { }
}
