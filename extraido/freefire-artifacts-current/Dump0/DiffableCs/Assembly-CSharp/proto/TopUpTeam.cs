// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TopUpTeam // TypeDefIndex: 7384
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public uint team_state; // 0x18
	[ProtoMember(3)]
	public uint activate_status; // 0x1C
	[ProtoMember(4)]
	public ulong leader_account_id; // 0x20
	[ProtoMember(5)]
	public List<TopUpMember> members; // 0x28
	[ProtoMember(6)]
	public long unlock_deadline_setting; // 0x30
	[ProtoMember(7)]
	public long team_create_timestamp; // 0x38
	[ProtoMember(8)]
	public ulong creator_account_id; // 0x40

	// Methods

	// RVA: 0x3A91E70 Offset: 0x3A91E70 VA: 0x3A91E70
	public void .ctor() { }
}
