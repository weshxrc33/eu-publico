// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NB2ReSysCollectionSettingDesc // TypeDefIndex: 10968
{

	// Fields
	[ProtoMember(1)]
	public uint share_activity_id; // 0x10
	[ProtoMember(2)]
	public uint unlock_award_num; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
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
	[DefaultValue("")]
	[ProtoMember(8)]
	public string cg_frame_bg; // 0x40

	// Methods

	// RVA: 0x40AD6C4 Offset: 0x40AD6C4 VA: 0x40AD6C4
	public void .ctor() { }
}
