// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahDaySettingDesc // TypeDefIndex: 10547
{

	// Fields
	[ProtoMember(1)]
	public uint process_start_timestamp; // 0x10
	[ProtoMember(2)]
	public uint process_end_timestamp; // 0x14
	[ProtoMember(3)]
	public uint web_open_timestamp; // 0x18
	[ProtoMember(4)]
	public uint web_close_timestamp; // 0x1C
	[DefaultValue("")]
	[ProtoMember(5)]
	public string web_jump; // 0x20
	[ProtoMember(6)]
	public uint mode_jump_gopos; // 0x28
	[ProtoMember(7)]
	public uint mode_jump_sub_gopos; // 0x2C
	[ProtoMember(8)]
	public uint chess_open_timestamp; // 0x30
	[ProtoMember(9)]
	public uint chess_close_timestamp; // 0x34
	[ProtoMember(10)]
	public uint sign_in_switch; // 0x38
	[ProtoMember(11)]
	public uint store_switch; // 0x3C
	[ProtoMember(12)]
	public uint ranking_switch; // 0x40
	[ProtoMember(13)]
	public uint store_jump; // 0x44
	[ProtoMember(14)]
	[DefaultValue("")]
	public string store_jump_cdn; // 0x48
	[ProtoMember(15)]
	public uint store_start; // 0x50
	[ProtoMember(16)]
	public uint store_end; // 0x54
	[ProtoMember(17)]
	public uint exchange_token; // 0x58
	[ProtoMember(18)]
	public uint sugar_token; // 0x5C
	[ProtoMember(19)]
	[DefaultValue("")]
	public string background_cdn; // 0x60

	// Methods

	// RVA: 0x3FB8C9C Offset: 0x3FB8C9C VA: 0x3FB8C9C
	public void .ctor() { }
}
