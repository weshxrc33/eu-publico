// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NColor24BCollectionSettingDesc // TypeDefIndex: 10919
{

	// Fields
	[ProtoMember(1)]
	public uint share_activity_id; // 0x10
	[ProtoMember(2)]
	public uint unlock_award_num; // 0x14
	[ProtoMember(3)]
	public AwardDesc award; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string title_cdn_url; // 0x20
	[ProtoMember(5)]
	public uint web_go_pos; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string web_sub_go_pos; // 0x30
	[ProtoMember(7)]
	public long start_timestamp; // 0x38
	[ProtoMember(8)]
	public long end_timestamp; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string share_cdn_url; // 0x48

	// Methods

	// RVA: 0x40ABB10 Offset: 0x40ABB10 VA: 0x40ABB10
	public void .ctor() { }
}
