// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSDeclineInviteToCupTeamReq // TypeDefIndex: 7731
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] inviter_ids; // 0x10
	[ProtoMember(2)]
	public uint cup_type; // 0x18
	[ProtoMember(3)]
	public uint cup_id; // 0x1C

	// Methods

	// RVA: 0x3A9A4C0 Offset: 0x3A9A4C0 VA: 0x3A9A4C0
	public void .ctor() { }
}
