// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBPGrabSkillResponseNtf // TypeDefIndex: 2190
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public ulong requester_id; // 0x18
	[ProtoMember(3)]
	public ulong receiver_id; // 0x20
	[ProtoMember(4)]
	public bool accept; // 0x28

	// Methods

	// RVA: 0x220DA64 Offset: 0x220DA64 VA: 0x220DA64
	public void .ctor() { }
}
