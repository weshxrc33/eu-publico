// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBPGrabSkillResultNtf // TypeDefIndex: 2191
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public ulong requester_id; // 0x18
	[ProtoMember(3)]
	public ulong receiver_id; // 0x20
	[ProtoMember(4)]
	public List<RoomBPPlayerPickedSkill> picked_skills; // 0x28
	[ProtoMember(5)]
	public List<RoomBPOrderInfo> pick_order; // 0x30

	// Methods

	// RVA: 0x220DA6C Offset: 0x220DA6C VA: 0x220DA6C
	public void .ctor() { }
}
