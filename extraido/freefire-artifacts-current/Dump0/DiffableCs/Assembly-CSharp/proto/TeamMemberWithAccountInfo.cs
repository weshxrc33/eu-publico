// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TeamMemberWithAccountInfo // TypeDefIndex: 8445
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic basic_info; // 0x10
	[ProtoMember(2)]
	public ulong team_id; // 0x18
	[ProtoMember(3)]
	public uint member_type; // 0x20
	[ProtoMember(4)]
	public ulong join_at; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string region; // 0x30

	// Methods

	// RVA: 0x3C988D8 Offset: 0x3C988D8 VA: 0x3C988D8
	public void .ctor() { }
}
