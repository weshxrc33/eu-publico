// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomChangeAvailableMapsNtf // TypeDefIndex: 2140
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] available_maps; // 0x18
	[ProtoMember(3)]
	public ulong room_id; // 0x20
	[ProtoMember(4)]
	public List<MapVersionInfo> map_versions; // 0x28

	// Methods

	// RVA: 0x220D264 Offset: 0x220D264 VA: 0x220D264
	public void .ctor() { }
}
