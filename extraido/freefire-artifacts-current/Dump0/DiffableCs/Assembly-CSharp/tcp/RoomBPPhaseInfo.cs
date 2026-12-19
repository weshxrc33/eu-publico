// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBPPhaseInfo // TypeDefIndex: 2201
{

	// Fields
	[ProtoMember(1)]
	public ERoom.BPPhase phase; // 0x10
	[ProtoMember(2)]
	public uint current_round; // 0x14
	[ProtoMember(3)]
	public ulong end_time; // 0x18
	[ProtoMember(4)]
	public List<RoomBPBannedSkillInfo> banned_skills; // 0x20
	[ProtoMember(5)]
	public List<RoomBPPlayerPickedSkill> picked_skills; // 0x28
	[ProtoMember(6)]
	public List<RoomBPOrderInfo> ban_order; // 0x30
	[ProtoMember(7)]
	public List<RoomBPOrderInfo> pick_order; // 0x38
	[ProtoMember(8)]
	public List<RoomBPPlayerPreSelectInfo> pre_selects; // 0x40

	// Methods

	// RVA: 0x220DC18 Offset: 0x220DC18 VA: 0x220DC18
	public void .ctor() { }
}
