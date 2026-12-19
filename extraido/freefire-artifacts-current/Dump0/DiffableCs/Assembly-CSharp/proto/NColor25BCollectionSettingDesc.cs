// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NColor25BCollectionSettingDesc // TypeDefIndex: 10958
{

	// Fields
	[ProtoMember(1)]
	public uint share_activity_id; // 0x10
	[ProtoMember(2)]
	public uint unlock_award_num; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string title_cdn_id; // 0x18
	[ProtoMember(4)]
	public AwardDesc award; // 0x20
	[ProtoMember(5)]
	public long start_time; // 0x28
	[ProtoMember(6)]
	public long end_time; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string cg_res; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string cg_frame_bg; // 0x40
	[ProtoMember(9)]
	public uint mail_receive_day; // 0x48

	// Methods

	// RVA: 0x40AD314 Offset: 0x40AD314 VA: 0x40AD314
	public void .ctor() { }
}
