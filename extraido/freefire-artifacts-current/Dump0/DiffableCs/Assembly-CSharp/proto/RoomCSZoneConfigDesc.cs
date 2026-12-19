// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoomCSZoneConfigDesc // TypeDefIndex: 10298
{

	// Fields
	[ProtoMember(1)]
	public uint map_id; // 0x10
	[ProtoMember(2)]
	public uint zone_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string zone_name; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string zone_icon; // 0x20

	// Methods

	// RVA: 0x3DC1308 Offset: 0x3DC1308 VA: 0x3DC1308
	public void .ctor() { }
}
