// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ConfirmAddCupTeamReq // TypeDefIndex: 1703
{

	// Fields
	[ProtoMember(1)]
	public ulong cup_team_id; // 0x10
	[ProtoMember(2)]
	public ulong confirmer_id; // 0x18
	[ProtoMember(3)]
	public uint cup_type; // 0x20
	[ProtoMember(4)]
	public uint cup_id; // 0x24

	// Methods

	// RVA: 0x2201CEC Offset: 0x2201CEC VA: 0x2201CEC
	public void .ctor() { }
}
