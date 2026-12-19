// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBPSkillOperateNtf // TypeDefIndex: 2186
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	public ERoom.BPOperateType operate; // 0x20
	[ProtoMember(4)]
	public uint skill_id; // 0x24

	// Methods

	// RVA: 0x220DA44 Offset: 0x220DA44 VA: 0x220DA44
	public void .ctor() { }
}
