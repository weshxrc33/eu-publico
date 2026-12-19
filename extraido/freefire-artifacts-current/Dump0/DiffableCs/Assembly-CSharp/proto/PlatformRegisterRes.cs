// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PlatformRegisterRes // TypeDefIndex: 6669
{

	// Fields
	[ProtoMember(1)]
	public bool success; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string reason; // 0x18
	[ProtoMember(3)]
	public ulong account_id; // 0x20
	[ProtoMember(4)]
	public bool first_game_open; // 0x28
	[ProtoMember(5)]
	public bool br_tutorial_open; // 0x29
	[ProtoMember(6)]
	public bool cs_tutorial_open; // 0x2A
	[ProtoMember(7)]
	public bool cs_abtest; // 0x2B
	[ProtoMember(8)]
	public bool basic_guide_open; // 0x2C
	[DefaultValue("")]
	[ProtoMember(9)]
	public string nickname; // 0x30
	[ProtoMember(10)]
	public bool mode_teach; // 0x38
	[ProtoMember(11)]
	public bool basic_tutorial_voice_open; // 0x39
	[ProtoMember(12)]
	public bool pop_up1_open; // 0x3A
	[ProtoMember(13)]
	public bool pop_up2_open; // 0x3B
	[ProtoMember(14)]
	public bool br_second_open; // 0x3C
	[ProtoMember(15)]
	public bool is_cs_first; // 0x3D

	// Methods

	// RVA: 0x3A8577C Offset: 0x3A8577C VA: 0x3A8577C
	public void .ctor() { }
}
