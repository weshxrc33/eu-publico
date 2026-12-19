// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class APIGetRoomPlayerPresetByRoomIDReq // TypeDefIndex: 9405
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string region; // 0x18
	[ProtoMember(3)]
	public uint room_type; // 0x20

	// Methods

	// RVA: 0x3DAAD90 Offset: 0x3DAAD90 VA: 0x3DAAD90
	public void .ctor() { }
}
