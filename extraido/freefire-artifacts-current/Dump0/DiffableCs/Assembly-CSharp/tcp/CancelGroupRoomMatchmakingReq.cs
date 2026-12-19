// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CancelGroupRoomMatchmakingReq // TypeDefIndex: 2155
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] group_member_ids; // 0x18

	// Methods

	// RVA: 0x220D494 Offset: 0x220D494 VA: 0x220D494
	public void .ctor() { }
}
