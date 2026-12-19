// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BlueTears26BAccountInfo // TypeDefIndex: 10017
{

	// Fields
	[ProtoMember(1)]
	public bool is_free; // 0x10
	[ProtoMember(2)]
	public bool is_get_collection_reward; // 0x11
	[ProtoMember(3)]
	public long daily_reward_time; // 0x18
	[ProtoMember(4)]
	public uint minimum_count; // 0x20
	[ProtoMember(5)]
	public List<BlueTears26BFish> fishes; // 0x28
	[ProtoMember(6)]
	public bool is_collect_all; // 0x30
	[ProtoMember(7)]
	public uint total_lottery_num; // 0x34

	// Methods

	// RVA: 0x3DB94E0 Offset: 0x3DB94E0 VA: 0x3DB94E0
	public void .ctor() { }
}
