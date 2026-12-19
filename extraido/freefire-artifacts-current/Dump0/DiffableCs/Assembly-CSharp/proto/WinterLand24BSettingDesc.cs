// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterLand24BSettingDesc // TypeDefIndex: 10926
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint token_consume; // 0x14
	[ProtoMember(3)]
	public uint token_progress; // 0x18
	[ProtoMember(4)]
	public uint friend_token_num; // 0x1C
	[ProtoMember(5)]
	public uint friend_token_daily_total; // 0x20
	[ProtoMember(6)]
	public uint friend_snowball_num; // 0x24
	[ProtoMember(7)]
	public uint go_pos; // 0x28
	[ProtoMember(8)]
	[DefaultValue("")]
	public string sub_gopos; // 0x30

	// Methods

	// RVA: 0x40ABDF0 Offset: 0x40ABDF0 VA: 0x40ABDF0
	public void .ctor() { }
}
