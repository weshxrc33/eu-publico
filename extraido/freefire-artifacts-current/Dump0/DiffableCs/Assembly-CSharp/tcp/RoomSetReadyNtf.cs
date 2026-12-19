// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomSetReadyNtf // TypeDefIndex: 2132
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public List<RoomPlayerInfo> players; // 0x18

	// Methods

	// RVA: 0x220CBF0 Offset: 0x220CBF0 VA: 0x220CBF0
	public void .ctor() { }
}
