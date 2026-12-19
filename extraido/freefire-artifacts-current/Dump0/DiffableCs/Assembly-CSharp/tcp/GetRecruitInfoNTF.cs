// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GetRecruitInfoNTF // TypeDefIndex: 2178
{

	// Fields
	[ProtoMember(1)]
	public ERoom.ErrCode err_code; // 0x10
	[ProtoMember(2)]
	public RecruitRoomInfo room_info; // 0x18

	// Methods

	// RVA: 0x220DA04 Offset: 0x220DA04 VA: 0x220DA04
	public void .ctor() { }
}
