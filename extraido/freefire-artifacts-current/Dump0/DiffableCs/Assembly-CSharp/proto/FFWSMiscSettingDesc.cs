// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWSMiscSettingDesc // TypeDefIndex: 10629
{

	// Fields
	[ProtoMember(1)]
	public uint sugar_token_id; // 0x10
	[ProtoMember(2)]
	public uint exchange_token_id; // 0x14
	[ProtoMember(3)]
	public long guessing_deadline; // 0x18
	[ProtoMember(4)]
	public long award_announced_time; // 0x20
	[ProtoMember(5)]
	public long live_start_time; // 0x28
	[ProtoMember(6)]
	public long live_end_time; // 0x30
	[ProtoMember(7)]
	public List<string> live_cdn_urls; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string live_url; // 0x40
	[ProtoMember(9)]
	public long final_team_url_show_start_time; // 0x48
	[ProtoMember(10)]
	public long final_team_url_show_end_time; // 0x50
	[DefaultValue("")]
	[ProtoMember(11)]
	public string final_team_url; // 0x58
	[ProtoMember(12)]
	public long champion_url_show_switch_time; // 0x60
	[ProtoMember(13)]
	[DefaultValue("")]
	public string champion_url; // 0x68
	[ProtoMember(14)]
	public long store_unlock_time; // 0x70
	[ProtoMember(15)]
	public List<string> live_cdn_gopos; // 0x78

	// Methods

	// RVA: 0x3FBB854 Offset: 0x3FBB854 VA: 0x3FBB854
	public void .ctor() { }
}
