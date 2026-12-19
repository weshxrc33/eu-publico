// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchGameMasterInfo // TypeDefIndex: 2318
{

	// Fields
	[ProtoMember(1)]
	public bool is_gm; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string gm_name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string head_cdn_url; // 0x20
	[ProtoMember(4)]
	public EMatch.GMEntryType entry_type; // 0x28
	[ProtoMember(5)]
	public byte[] preset_data; // 0x30
	[ProtoMember(6)]
	public ulong target_account_id; // 0x38
	[ProtoMember(7)]
	public List<MatchGameMasterRewardInfo> reward_infos; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string desc; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string banner_cdn_url; // 0x50

	// Methods

	// RVA: 0x220FFF8 Offset: 0x220FFF8 VA: 0x220FFF8
	public void .ctor() { }
}
