// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomRecruitListNTF // TypeDefIndex: 2174
{

	// Fields
	[ProtoMember(1)]
	public List<RecruitRoomInfo> rooms; // 0x10
	[ProtoMember(2)]
	public ERoom.RecruitListType list_type; // 0x18

	// Methods

	// RVA: 0x220D8F4 Offset: 0x220D8F4 VA: 0x220D8F4
	public void .ctor() { }
}
