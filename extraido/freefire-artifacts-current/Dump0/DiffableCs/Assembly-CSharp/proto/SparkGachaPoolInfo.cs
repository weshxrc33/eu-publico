// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SparkGachaPoolInfo // TypeDefIndex: 7408
{

	// Fields
	[ProtoMember(1)]
	public bool unlocked; // 0x10
	[ProtoMember(2)]
	public List<SparkGachaPoolRewardInfo> rewards; // 0x18
	[ProtoMember(3)]
	public uint draw_count; // 0x20
	[ProtoMember(4)]
	public uint remaining_reward_count; // 0x24
	[ProtoMember(5)]
	public bool can_draw; // 0x28

	// Methods

	// RVA: 0x3A92238 Offset: 0x3A92238 VA: 0x3A92238
	public void .ctor() { }
}
