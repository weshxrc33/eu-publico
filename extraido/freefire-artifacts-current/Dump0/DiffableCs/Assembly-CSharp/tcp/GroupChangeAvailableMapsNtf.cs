// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupChangeAvailableMapsNtf // TypeDefIndex: 1837
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] available_maps; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] unavailable_game_modes; // 0x20
	[ProtoMember(4)]
	public List<MapVersionInfo> map_versions; // 0x28

	// Methods

	// RVA: 0x22086E8 Offset: 0x22086E8 VA: 0x22086E8
	public void .ctor() { }
}
