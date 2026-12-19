// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomChangeWorkshopMapVersionsReq // TypeDefIndex: 2213
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public ERoom.Type room_type; // 0x18
	[ProtoMember(3)]
	public List<WorkshopMapVersionInfo> workshop_map_versions; // 0x20

	// Methods

	// RVA: 0x220E170 Offset: 0x220E170 VA: 0x220E170
	public void .ctor() { }
}
