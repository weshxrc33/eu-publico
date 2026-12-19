// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AdminGetRegionUGCDataStorageRoomNumRes // TypeDefIndex: 2205
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint ugc_data_storage_room_num; // 0x18
	[ProtoMember(3)]
	public uint max_ingame_room_num; // 0x1C
	[ProtoMember(4)]
	public bool is_override; // 0x20
	[ProtoMember(5)]
	public RoomUGCDataStoragePressureConfig pressure_config; // 0x28
	[ProtoMember(6)]
	public ulong estimated_pressure; // 0x30
	[ProtoMember(7)]
	public ulong node_pressure; // 0x38
	[ProtoMember(8)]
	public bool is_pressure_override; // 0x40

	// Methods

	// RVA: 0x220DEA4 Offset: 0x220DEA4 VA: 0x220DEA4
	public void .ctor() { }
}
