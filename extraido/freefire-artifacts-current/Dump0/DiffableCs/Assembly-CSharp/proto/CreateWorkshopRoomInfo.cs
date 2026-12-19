// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreateWorkshopRoomInfo // TypeDefIndex: 8851
{

	// Fields
	[ProtoMember(1)]
	public uint general_times; // 0x10
	[ProtoMember(2)]
	public FreeWorkshopRoomCreateDesc free_create_room_desc; // 0x18
	[ProtoMember(3)]
	public bool refresh; // 0x20

	// Methods

	// RVA: 0x3CA2C6C Offset: 0x3CA2C6C VA: 0x3CA2C6C
	public void .ctor() { }
}
