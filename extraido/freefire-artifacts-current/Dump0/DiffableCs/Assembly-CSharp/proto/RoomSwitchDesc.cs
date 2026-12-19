// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoomSwitchDesc // TypeDefIndex: 10295
{

	// Fields
	[ProtoMember(1)]
	public ERoom.SwitchFunc id; // 0x10
	[ProtoMember(2)]
	public bool is_open; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string content; // 0x18

	// Methods

	// RVA: 0x3DC11A8 Offset: 0x3DC11A8 VA: 0x3DC11A8
	public void .ctor() { }
}
