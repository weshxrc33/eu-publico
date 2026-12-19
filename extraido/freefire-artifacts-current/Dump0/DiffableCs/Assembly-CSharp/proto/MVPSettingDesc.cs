// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MVPSettingDesc // TypeDefIndex: 10616
{

	// Fields
	[ProtoMember(1)]
	public uint web_open; // 0x10
	[ProtoMember(2)]
	public uint web_close; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string web_jump; // 0x18
	[ProtoMember(4)]
	public uint chess_open; // 0x20
	[ProtoMember(5)]
	public uint chess_close; // 0x24
	[ProtoMember(6)]
	public uint sign_in_open; // 0x28
	[ProtoMember(7)]
	public uint sign_in_close; // 0x2C
	[ProtoMember(8)]
	public uint exchange_store_open; // 0x30
	[ProtoMember(9)]
	public uint exchange_store_close; // 0x34
	[ProtoMember(10)]
	public uint gacha_jump; // 0x38
	[ProtoMember(11)]
	public uint gacha_jump_start; // 0x3C
	[ProtoMember(12)]
	public uint gacha_jump_end; // 0x40
	[ProtoMember(13)]
	public uint exchange_token; // 0x44
	[ProtoMember(14)]
	public uint sugar_token; // 0x48
	[ProtoMember(15)]
	[DefaultValue("")]
	public string background_cdn; // 0x50

	// Methods

	// RVA: 0x3FBB150 Offset: 0x3FBB150 VA: 0x3FBB150
	public void .ctor() { }
}
