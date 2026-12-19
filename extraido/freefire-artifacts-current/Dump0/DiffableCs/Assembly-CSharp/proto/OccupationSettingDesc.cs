// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OccupationSettingDesc : IMessage // TypeDefIndex: 10896
{

	// Fields
	[ProtoMember(1)]
	public bool enable; // 0x10
	[ProtoMember(2)]
	public bool show_enable; // 0x11
	[ProtoMember(3)]
	public uint show_limit_percent; // 0x14
	[ProtoMember(4)]
	public uint show_limit_games; // 0x18
	[ProtoMember(5, IsPacked = true)]
	public uint[] rank_sort_ids; // 0x20
	[ProtoMember(6, IsPacked = true)]
	public float[] rank_proficiency_fixs; // 0x28
	[ProtoMember(7)]
	public uint auto_select_level; // 0x30
	[ProtoMember(8, IsPacked = true)]
	public uint[] show_weapon_types; // 0x38
	[ProtoMember(9)]
	public uint history_save_length; // 0x40
	[ProtoMember(10)]
	public uint recruit_limit_scores; // 0x44
	[ProtoMember(11)]
	public bool elite_show_enable; // 0x48

	// Methods

	// RVA: 0x40AA4E4 Offset: 0x40AA4E4 VA: 0x40AA4E4
	public void .ctor() { }

	// RVA: 0x40AA4EC Offset: 0x40AA4EC VA: 0x40AA4EC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
