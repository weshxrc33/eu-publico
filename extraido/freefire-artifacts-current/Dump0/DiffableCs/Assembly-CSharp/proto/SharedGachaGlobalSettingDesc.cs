// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SharedGachaGlobalSettingDesc // TypeDefIndex: 11107
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string recommend_pool_type; // 0x18
	[ProtoMember(3)]
	public uint recommend_amount; // 0x20
	[ProtoMember(4)]
	public uint recommend_sharding_count; // 0x24
	[ProtoMember(5)]
	public uint recommend_sharding_capacity; // 0x28
	[ProtoMember(6)]
	public uint recommend_pool_refresh; // 0x2C
	[ProtoMember(7)]
	public uint recommend_max_failed_count; // 0x30
	[ProtoMember(8)]
	public uint min_pool_count_per_sharding; // 0x34
	[ProtoMember(9)]
	public uint pool_create_wait_time; // 0x38
	[ProtoMember(10, IsPacked = true)]
	public List<ESharedGacha.RareType> history_tiers; // 0x40
	[ProtoMember(11)]
	public uint notify_account_count_max; // 0x48
	[ProtoMember(12)]
	public uint notify_account_count_interval; // 0x4C
	[ProtoMember(13)]
	public double account_change_recommend_prob; // 0x50
	[ProtoMember(14)]
	public double drawn_item_recommend_prob; // 0x58
	[ProtoMember(15)]
	public uint online_total_seconds; // 0x60
	[ProtoMember(16)]
	public uint online_total_min_interval; // 0x64
	[ProtoMember(17)]
	public uint recommend_hysteresis; // 0x68
	[ProtoMember(18)]
	public uint expired_account_retention_seconds; // 0x6C

	// Methods

	// RVA: 0x41B1070 Offset: 0x41B1070 VA: 0x41B1070
	public void .ctor() { }
}
