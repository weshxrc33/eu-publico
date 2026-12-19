// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NB1ReSysCollectionSettingDesc // TypeDefIndex: 10923
{

	// Fields
	[ProtoMember(1)]
	public uint share_activity_id; // 0x10
	[ProtoMember(2)]
	public uint unlock_award_num; // 0x14
	[ProtoMember(3)]
	public AwardDesc award; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string title_cdn_id; // 0x20
	[ProtoMember(5)]
	public uint web_go_pos; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string web_sub_go_pos; // 0x30
	[ProtoMember(7)]
	public long start_timestamp; // 0x38
	[ProtoMember(8)]
	public long end_timestamp; // 0x40
	[ProtoMember(9)]
	public uint mail_receive_day; // 0x48

	// Methods

	// RVA: 0x40ABC74 Offset: 0x40ABC74 VA: 0x40ABC74
	public void .ctor() { }
}
