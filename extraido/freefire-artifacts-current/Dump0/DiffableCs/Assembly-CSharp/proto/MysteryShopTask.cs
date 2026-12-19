// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MysteryShopTask // TypeDefIndex: 8399
{

	// Fields
	[ProtoMember(1)]
	public uint task_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string task_desc_string; // 0x18
	[ProtoMember(3)]
	public uint task_type; // 0x20
	[ProtoMember(4)]
	public uint go_pos; // 0x24
	[ProtoMember(5)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] param1; // 0x30
	[ProtoMember(7, IsPacked = true)]
	public uint[] param2; // 0x38
	[ProtoMember(8, IsPacked = true)]
	public uint[] param3; // 0x40
	[ProtoMember(9)]
	public uint reward_draw_chance; // 0x48
	[ProtoMember(10)]
	public uint cur_progress; // 0x4C
	[ProtoMember(11)]
	public bool completed; // 0x50
	[ProtoMember(12)]
	public List<TaskExtraParam> extra_param; // 0x58
	[ProtoMember(13)]
	public uint role_level; // 0x60

	// Methods

	// RVA: 0x3C97B10 Offset: 0x3C97B10 VA: 0x3C97B10
	public void .ctor() { }
}
