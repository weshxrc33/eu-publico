// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSTeamMemberRes // TypeDefIndex: 8460
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public ulong member_id; // 0x18
	[ProtoMember(3)]
	public uint member_type; // 0x20
	[ProtoMember(4)]
	public ulong join_at; // 0x28
	[ProtoMember(5)]
	public bool is_not_in_team; // 0x30

	// Methods

	// RVA: 0x3C996C0 Offset: 0x3C996C0 VA: 0x3C996C0
	public void .ctor() { }
}
