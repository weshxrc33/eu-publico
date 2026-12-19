// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupSpectateReq // TypeDefIndex: 1891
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

	// Methods

	// RVA: 0x220974C Offset: 0x220974C VA: 0x220974C
	public void .ctor() { }
}
