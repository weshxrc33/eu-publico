// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoomSettingDesc // TypeDefIndex: 11015
{

	// Fields
	[ProtoMember(1)]
	public uint max_recruit_room_num; // 0x10
	[ProtoMember(2)]
	public uint all_mode_room_num; // 0x14
	[ProtoMember(3)]
	public uint owner_inactivity_timeout; // 0x18
	[ProtoMember(4)]
	public uint cs_ban_timeout; // 0x1C
	[ProtoMember(5)]
	public uint cs_pick_timeout; // 0x20
	[ProtoMember(6)]
	public uint cs_pre_pick_timeout; // 0x24
	[ProtoMember(7)]
	public uint cs_exchange_timeout; // 0x28
	[ProtoMember(8)]
	public uint cs_final_timeout; // 0x2C
	[ProtoMember(9)]
	public uint cs_ban_show_timeout; // 0x30

	// Methods

	// RVA: 0x40AFEA4 Offset: 0x40AFEA4 VA: 0x40AFEA4
	public void .ctor() { }
}
