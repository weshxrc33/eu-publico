// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GSGMDistributeRewardReq // TypeDefIndex: 7477
{

	// Fields
	[ProtoMember(1)]
	public ulong gm_account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lock_region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string noti_region; // 0x20
	[ProtoMember(4)]
	public ulong match_id; // 0x28
	[ProtoMember(5)]
	public uint event_id; // 0x30
	[ProtoMember(6)]
	public uint gem_reward_id; // 0x34
	[ProtoMember(7)]
	public uint item_reward_id; // 0x38
	[ProtoMember(8)]
	public uint post_hunter_item_reward_cnt; // 0x3C
	[ProtoMember(9)]
	public EGameMaster.ExchangeItemSource source; // 0x40
	[ProtoMember(10)]
	public List<GSGMDistributeRewardReq.TargetRewardInfo> target_reward_infos; // 0x48

	// Methods

	// RVA: 0x3A93604 Offset: 0x3A93604 VA: 0x3A93604
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class TargetRewardInfo // TypeDefIndex: 7476
{

	// Fields
	[ProtoMember(1)]
	public ulong target_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lock_region; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string noti_region; // 0x20
	[ProtoMember(4)]
	public uint gems; // 0x28
	[ProtoMember(5)]
	public uint item_id; // 0x2C

	// Methods

	// RVA: 0x3A936CC Offset: 0x3A936CC VA: 0x3A936CC
	public void .ctor() { }
}
