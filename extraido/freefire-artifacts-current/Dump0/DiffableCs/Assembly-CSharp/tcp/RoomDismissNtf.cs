// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomDismissNtf // TypeDefIndex: 2119
{

	// Fields
	[ProtoMember(1)]
	public ulong leaver_id; // 0x10
	[ProtoMember(2)]
	public ulong room_id; // 0x18
	[ProtoMember(3)]
	public ERoom.DismissReason reason; // 0x20

	// Methods

	// RVA: 0x220C9B8 Offset: 0x220C9B8 VA: 0x220C9B8
	public void .ctor() { }
}
