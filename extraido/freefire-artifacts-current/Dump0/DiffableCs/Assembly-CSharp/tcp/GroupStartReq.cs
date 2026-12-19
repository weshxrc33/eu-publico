// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupStartReq // TypeDefIndex: 1814
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public uint workshop_group_mode; // 0x18
	[ProtoMember(3)]
	public List<string> workshop_codes; // 0x20
	[ProtoMember(4)]
	public bool is_workshop_team_contest; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string workshop_name; // 0x30
	[ProtoMember(6, IsPacked = true)]
	public uint[] workshop_team_counts; // 0x38
	[ProtoMember(7)]
	public List<AccountIDCPingInfo> ping_list; // 0x40
	[ProtoMember(8, IsPacked = true)]
	public ulong[] in_social_friends; // 0x48
	[ProtoMember(9)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0x50
	[ProtoMember(10)]
	public List<AccountIDCPingInfo> voice_ping_list; // 0x58
	[ProtoMember(11)]
	public uint matchmaking_reason; // 0x60

	// Methods

	// RVA: 0x2204240 Offset: 0x2204240 VA: 0x2204240
	public void .ctor() { }
}
