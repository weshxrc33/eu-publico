// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomRemindReq // TypeDefIndex: 2160
{

	// Fields
	[ProtoMember(1)]
	public ERoom.RemindType remind_type; // 0x10
	[ProtoMember(2)]
	public ulong remindee_id; // 0x18

	// Methods

	// RVA: 0x220D59C Offset: 0x220D59C VA: 0x220D59C
	public void .ctor() { }
}
