// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahDay24BSettingDesc // TypeDefIndex: 10909
{

	// Fields
	[ProtoMember(1)]
	public uint share_activity_id; // 0x10
	[ProtoMember(2)]
	public uint booyah_web_cdn_id; // 0x14
	[ProtoMember(3)]
	public uint booyah_web_gopos; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string booyah_web_sub_gopos; // 0x20
	[ProtoMember(5)]
	public bool is_enable_title; // 0x28
	[ProtoMember(6)]
	public uint dimension_gopos; // 0x2C
	[ProtoMember(7)]
	[DefaultValue("")]
	public string dimension_sub_gopos; // 0x30
	[ProtoMember(8)]
	[DefaultValue("")]
	public string dimension_backup_sub_gopos; // 0x38
	[ProtoMember(9)]
	public uint unlock_level; // 0x40
	[ProtoMember(10)]
	public uint dimension_compare_val; // 0x44

	// Methods

	// RVA: 0x40AB630 Offset: 0x40AB630 VA: 0x40AB630
	public void .ctor() { }
}
