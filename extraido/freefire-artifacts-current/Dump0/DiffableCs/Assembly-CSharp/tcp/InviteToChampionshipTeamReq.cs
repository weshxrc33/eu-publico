// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class InviteToChampionshipTeamReq // TypeDefIndex: 1618
{

	// Fields
	[ProtoMember(1)]
	public ulong inviter_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string inviter_name; // 0x18
	[ProtoMember(3)]
	public ulong team_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string team_name; // 0x28

	// Methods

	// RVA: 0x2200DBC Offset: 0x2200DBC VA: 0x2200DBC
	public void .ctor() { }
}
