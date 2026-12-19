// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WL26SysSettingDesc // TypeDefIndex: 11152
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint dice_consumption; // 0x14
	[ProtoMember(3)]
	public uint aurora_trigger_num; // 0x18
	[ProtoMember(4)]
	public uint friend_trigger_num; // 0x1C
	[ProtoMember(5)]
	public uint reward_trigger_num; // 0x20
	[ProtoMember(6)]
	public uint all_in_limit; // 0x24
	[ProtoMember(7)]
	public uint recursion_depth_limit; // 0x28
	[ProtoMember(8)]
	public uint received_dice_queue_limit; // 0x2C
	[ProtoMember(9)]
	public long new_year_timestamp; // 0x30
	[ProtoMember(10)]
	public uint golden_dice_per_lap; // 0x38

	// Methods

	// RVA: 0x41B3824 Offset: 0x41B3824 VA: 0x41B3824
	public void .ctor() { }
}
