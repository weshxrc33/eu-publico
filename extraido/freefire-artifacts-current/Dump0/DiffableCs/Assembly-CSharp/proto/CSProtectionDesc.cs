// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSProtectionDesc : IMessage // TypeDefIndex: 10857
{

	// Fields
	[ProtoMember(1)]
	public uint rank; // 0x10
	[ProtoMember(2)]
	public uint base_score; // 0x14
	[ProtoMember(3)]
	public uint extra_score; // 0x18
	[ProtoMember(4)]
	public uint multi_map_protect_points; // 0x1C
	[ProtoMember(5)]
	[DefaultValue("")]
	public string region; // 0x20
	[ProtoMember(6)]
	public float cs_protection_battle_point_rank_cal; // 0x28
	[ProtoMember(7)]
	public uint cs_protection_battle_point_max; // 0x2C
	[ProtoMember(8)]
	public uint rank_sort_id; // 0x30
	[ProtoMember(9)]
	public uint hacker_protection; // 0x34
	[ProtoMember(10)]
	public float assist; // 0x38

	// Methods

	// RVA: 0x40A8340 Offset: 0x40A8340 VA: 0x40A8340
	public void .ctor() { }

	// RVA: 0x40A83A4 Offset: 0x40A83A4 VA: 0x40A83A4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
