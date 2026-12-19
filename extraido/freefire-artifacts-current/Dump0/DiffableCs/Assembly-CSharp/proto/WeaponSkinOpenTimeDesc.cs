// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponSkinOpenTimeDesc // TypeDefIndex: 10551
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_set; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string open_time; // 0x18
	[ProtoMember(3)]
	public long open_time_stamp; // 0x20
	[ProtoMember(4)]
	public bool is_open; // 0x28
	[ProtoMember(5)]
	public uint go_pos; // 0x2C
	[ProtoMember(6)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x30
	[ProtoMember(7)]
	public uint sort; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string go_pos_start_time; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string go_pos_end_time; // 0x48

	// Methods

	// RVA: 0x3FB8E60 Offset: 0x3FB8E60 VA: 0x3FB8E60
	public void .ctor() { }
}
