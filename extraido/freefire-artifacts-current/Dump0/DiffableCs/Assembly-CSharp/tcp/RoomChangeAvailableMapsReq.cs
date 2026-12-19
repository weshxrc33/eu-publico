// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomChangeAvailableMapsReq // TypeDefIndex: 2139
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] available_maps; // 0x18
	[ProtoMember(3)]
	public ERoom.Type room_type; // 0x20
	[ProtoMember(4)]
	public List<MapVersionInfo> map_versions; // 0x28

	// Methods

	// RVA: 0x220D1D8 Offset: 0x220D1D8 VA: 0x220D1D8
	public void .ctor() { }
}
