// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class TopUpTeamLeaveNtf // TypeDefIndex: 2451
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] account_id; // 0x18

	// Methods

	// RVA: 0x231752C Offset: 0x231752C VA: 0x231752C
	public void .ctor() { }
}
