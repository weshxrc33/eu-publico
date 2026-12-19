// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetActivityRewardsReq // TypeDefIndex: 7914
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] activity_ids; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x18
	[ProtoMember(3)]
	public GetExchangeRewardsInfo exchange_rewards_info; // 0x20
	[ProtoMember(4)]
	public ulong group_id; // 0x28
	[ProtoMember(5)]
	public List<ActivityMultiCdtValueInfo> multi_cdt_value_rewards; // 0x30

	// Methods

	// RVA: 0x3BA008C Offset: 0x3BA008C VA: 0x3BA008C
	public void .ctor() { }
}
