// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BlueTears26BSettingDesc // TypeDefIndex: 11092
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint cosume_num; // 0x14
	[ProtoMember(3)]
	public uint multiple_consume_count; // 0x18
	[ProtoMember(4)]
	public uint high_fish_num; // 0x1C
	[ProtoMember(5)]
	public uint mid_fish_num; // 0x20
	[ProtoMember(6)]
	public uint low_fish_num; // 0x24
	[ProtoMember(7)]
	public uint collection_reward_num; // 0x28
	[ProtoMember(8)]
	public List<AwardDesc> awards; // 0x30

	// Methods

	// RVA: 0x41B0BF8 Offset: 0x41B0BF8 VA: 0x41B0BF8
	public void .ctor() { }
}
