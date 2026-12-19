// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameMasterGMInfo // TypeDefIndex: 7472
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string lock_region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string gm_name; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string head_cdn_url; // 0x28
	[ProtoMember(5)]
	public long start_time; // 0x30
	[ProtoMember(6)]
	public long end_time; // 0x38
	[ProtoMember(7)]
	public List<GameMasterRewardLimitInfo> limit_infos; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string desc; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string banner_cdn_url; // 0x50

	// Methods

	// RVA: 0x3A93470 Offset: 0x3A93470 VA: 0x3A93470
	public void .ctor() { }
}
