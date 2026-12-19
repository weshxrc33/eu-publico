// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FreeWorkshopRoomCreateDesc // TypeDefIndex: 10685
{

	// Fields
	[ProtoMember(1)]
	public uint workshop_room_reload_count; // 0x10
	[ProtoMember(2)]
	public long start_time; // 0x18
	[ProtoMember(3)]
	public long end_time; // 0x20
	[ProtoMember(4)]
	public EActivity.CircleType circle_type; // 0x28
	[ProtoMember(5)]
	public uint creator_bonus_count; // 0x2C
	[ProtoMember(6)]
	public uint creator_bonus_count_limit; // 0x30
	[ProtoMember(7)]
	public bool free_forever; // 0x34

	// Methods

	// RVA: 0x3FBDB94 Offset: 0x3FBDB94 VA: 0x3FBDB94
	public void .ctor() { }
}
