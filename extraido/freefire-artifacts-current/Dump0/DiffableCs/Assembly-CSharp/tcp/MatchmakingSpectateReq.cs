// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchmakingSpectateReq // TypeDefIndex: 1989
{

	// Fields
	[ProtoMember(1)]
	public ulong spectate_account_id; // 0x10
	[ProtoMember(2)]
	public List<AccountIDCPingInfo> ping_list; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] available_maps; // 0x20
	[ProtoMember(4)]
	public uint system_platform; // 0x28
	[ProtoMember(5)]
	public MatchClientInfo client_info; // 0x30
	[ProtoMember(6)]
	public List<MapVersionInfo> map_versions; // 0x38
	[ProtoMember(7)]
	public ulong pre_group_id; // 0x40

	// Methods

	// RVA: 0x220AE7C Offset: 0x220AE7C VA: 0x220AE7C
	public void .ctor() { }
}
