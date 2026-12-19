// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomChangeWorkshopMapVersionsNtf // TypeDefIndex: 2214
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ulong room_id; // 0x18
	[ProtoMember(3)]
	public List<WorkshopMapVersionInfo> workshop_map_versions; // 0x20

	// Methods

	// RVA: 0x220E1FC Offset: 0x220E1FC VA: 0x220E1FC
	public void .ctor() { }
}
