// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupSpectateRoomReq // TypeDefIndex: 1825
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string code; // 0x18
	[ProtoMember(3)]
	public ulong group_id; // 0x20
	[ProtoMember(4)]
	public bool is_solo; // 0x28
	[ProtoMember(5)]
	public EGroup.RoomType room_type; // 0x2C

	// Methods

	// RVA: 0x2204744 Offset: 0x2204744 VA: 0x2204744
	public void .ctor() { }
}
