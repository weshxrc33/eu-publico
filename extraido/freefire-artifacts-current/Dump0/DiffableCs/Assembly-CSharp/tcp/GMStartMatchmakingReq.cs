// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GMStartMatchmakingReq // TypeDefIndex: 1990
{

	// Fields
	[ProtoMember(1)]
	public EMatch.GMEntryType entry_type; // 0x10
	[ProtoMember(2)]
	public List<AccountIDCPingInfo> ping_list; // 0x18
	[ProtoMember(3)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0x20
	[ProtoMember(4)]
	public ulong target_account_id; // 0x28
	[ProtoMember(5)]
	public MatchGameMasterInfo gm_info; // 0x30
	[ProtoMember(6)]
	public ulong match_id; // 0x38
	[ProtoMember(7, IsPacked = true)]
	public uint[] map_ids; // 0x40
	[ProtoMember(8)]
	public List<MapVersionInfo> map_versions; // 0x48

	// Methods

	// RVA: 0x220AF5C Offset: 0x220AF5C VA: 0x220AF5C
	public void .ctor() { }
}
