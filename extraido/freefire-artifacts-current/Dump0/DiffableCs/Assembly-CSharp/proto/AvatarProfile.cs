// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AvatarProfile : IMessage // TypeDefIndex: 6645
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(3)]
	public uint skin_color; // 0x14
	[ProtoMember(4, IsPacked = true)]
	public uint[] clothes; // 0x18
	[ProtoMember(5)]
	public List<AvatarSkillSlot> equiped_skills; // 0x20
	[ProtoMember(6)]
	public bool is_selected; // 0x28
	[ProtoMember(7)]
	public uint pve_primary_weapon; // 0x2C
	[ProtoMember(8)]
	public bool is_selected_awaken; // 0x30
	[ProtoMember(9)]
	public uint end_time; // 0x34
	[ProtoMember(10)]
	public EProfile.UnlockType unlock_type; // 0x38
	[ProtoMember(11)]
	public uint unlock_time; // 0x3C
	[ProtoMember(12)]
	public bool is_marked_star; // 0x40
	[ProtoMember(13, IsPacked = true)]
	public uint[] clothes_tailor_effects; // 0x48
	[ProtoMember(14)]
	public List<ItemTagInfo> item_tag_info; // 0x50

	// Methods

	// RVA: 0x3A83114 Offset: 0x3A83114 VA: 0x3A83114
	public void .ctor() { }

	// RVA: 0x3A831F4 Offset: 0x3A831F4 VA: 0x3A831F4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
