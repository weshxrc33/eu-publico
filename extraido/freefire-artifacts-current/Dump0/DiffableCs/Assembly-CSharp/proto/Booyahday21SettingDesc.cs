// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Booyahday21SettingDesc // TypeDefIndex: 10674
{

	// Fields
	[ProtoMember(1)]
	public uint exchange_token; // 0x10
	[ProtoMember(2)]
	public uint sugar_token; // 0x14
	[ProtoMember(3)]
	public uint loop_round_after_max; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> loop_reward_items; // 0x20
	[ProtoMember(5)]
	public List<BISVideoDesc> BIS_videos; // 0x28
	[ProtoMember(6)]
	public uint process_start_timestamp; // 0x30
	[ProtoMember(7)]
	public uint premium_store_start_timestamp; // 0x34

	// Methods

	// RVA: 0x3FBD660 Offset: 0x3FBD660 VA: 0x3FBD660
	public void .ctor() { }
}
