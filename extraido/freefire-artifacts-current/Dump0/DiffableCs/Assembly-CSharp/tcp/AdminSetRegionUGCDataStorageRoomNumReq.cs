// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AdminSetRegionUGCDataStorageRoomNumReq // TypeDefIndex: 2202
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint number; // 0x18
	[ProtoMember(3)]
	public RoomUGCDataStoragePressureConfig pressure_config; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string operator; // 0x28

	// Methods

	// RVA: 0x220DDC4 Offset: 0x220DDC4 VA: 0x220DDC4
	public void .ctor() { }
}
