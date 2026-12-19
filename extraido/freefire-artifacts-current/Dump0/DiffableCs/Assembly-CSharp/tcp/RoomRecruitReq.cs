// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomRecruitReq // TypeDefIndex: 2172
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public ERoom.Type room_type; // 0x18
	[ProtoMember(3)]
	public bool send_world; // 0x1C
	[ProtoMember(4)]
	public bool send_guild; // 0x1D

	// Methods

	// RVA: 0x220D8E4 Offset: 0x220D8E4 VA: 0x220D8E4
	public void .ctor() { }
}
