// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBPSkillOperateReq // TypeDefIndex: 2185
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public ERoom.BPOperateType operate; // 0x18
	[ProtoMember(3)]
	public uint skill_id; // 0x1C

	// Methods

	// RVA: 0x220DA3C Offset: 0x220DA3C VA: 0x220DA3C
	public void .ctor() { }
}
