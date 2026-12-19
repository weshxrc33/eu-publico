// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoomPresetSetting // TypeDefIndex: 7544
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x14
	[ProtoMember(3)]
	public byte[] settings; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string name; // 0x20
	[ProtoMember(5)]
	public List<RoomPresetTag> tags; // 0x28
	[ProtoMember(6)]
	public long create_time; // 0x30

	// Methods

	// RVA: 0x3A94614 Offset: 0x3A94614 VA: 0x3A94614
	public void .ctor() { }
}
