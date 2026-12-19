// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MajorRegisterRes // TypeDefIndex: 8306
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public bool first_game_open; // 0x18
	[ProtoMember(3)]
	public bool br_tutorial_open; // 0x19
	[ProtoMember(4)]
	public bool cs_tutorial_open; // 0x1A
	[ProtoMember(5)]
	public bool cs_abtest; // 0x1B
	[ProtoMember(6)]
	public bool basic_guide_open; // 0x1C
	[ProtoMember(7)]
	public bool is_nickname_success; // 0x1D
	[ProtoMember(8)]
	[DefaultValue("")]
	public string nickname; // 0x20
	[ProtoMember(9)]
	public bool mode_teach; // 0x28
	[ProtoMember(10)]
	public bool basic_tutorial_voice_open; // 0x29
	[ProtoMember(11)]
	public bool pop_up1_open; // 0x2A
	[ProtoMember(12)]
	public bool pop_up2_open; // 0x2B
	[ProtoMember(13)]
	public bool br_second_open; // 0x2C
	[ProtoMember(14)]
	public bool is_cs_first; // 0x2D

	// Methods

	// RVA: 0x3BB3CF4 Offset: 0x3BB3CF4 VA: 0x3BB3CF4
	public void .ctor() { }
}
