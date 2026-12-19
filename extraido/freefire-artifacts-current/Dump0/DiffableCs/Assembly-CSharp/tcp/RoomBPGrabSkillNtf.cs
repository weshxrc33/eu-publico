// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBPGrabSkillNtf // TypeDefIndex: 2188
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public uint skill_id; // 0x18
	[ProtoMember(3)]
	public ulong requester_id; // 0x20
	[ProtoMember(4)]
	public ulong receiver_id; // 0x28

	// Methods

	// RVA: 0x220DA54 Offset: 0x220DA54 VA: 0x220DA54
	public void .ctor() { }
}
