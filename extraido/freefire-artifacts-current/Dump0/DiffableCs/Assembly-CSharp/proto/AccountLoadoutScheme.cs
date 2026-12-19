// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountLoadoutScheme // TypeDefIndex: 7403
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string region; // 0x20
	[ProtoMember(4)]
	public uint scheme_id; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string name; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string description; // 0x38
	[ProtoMember(7)]
	public List<AvatarSkillSlot> equiped_skills; // 0x40
	[ProtoMember(8)]
	public uint pet_skill; // 0x48
	[ProtoMember(9)]
	public uint loadout_id; // 0x4C
	[ProtoMember(10, IsPacked = true)]
	public uint[] tags; // 0x50
	[ProtoMember(11)]
	public uint role; // 0x58
	[ProtoMember(12)]
	public uint game_mode; // 0x5C
	[ProtoMember(13)]
	public uint like_count; // 0x60
	[ProtoMember(14)]
	public long update_time; // 0x68
	[ProtoMember(15)]
	public bool is_published; // 0x70
	[ProtoMember(17)]
	public LoadoutScheme.RecommendTag recommend_tag; // 0x74

	// Methods

	// RVA: 0x3A92138 Offset: 0x3A92138 VA: 0x3A92138
	public void .ctor() { }
}
