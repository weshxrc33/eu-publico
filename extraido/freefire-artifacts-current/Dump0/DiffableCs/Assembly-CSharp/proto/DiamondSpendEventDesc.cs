// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DiamondSpendEventDesc // TypeDefIndex: 10246
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x18
	[ProtoMember(3)]
	public uint price_tier; // 0x1C
	[ProtoMember(4)]
	public uint tier_diamond_min; // 0x20
	[ProtoMember(5)]
	public float price; // 0x24
	[ProtoMember(6)]
	public uint start_time_stamp; // 0x28
	[ProtoMember(7)]
	public uint end_time_stamp; // 0x2C
	[ProtoMember(8)]
	public uint item_id; // 0x30
	[ProtoMember(9)]
	public uint rebate_id; // 0x34
	[ProtoMember(10)]
	public uint diamond_num; // 0x38

	// Methods

	// RVA: 0x3DBD374 Offset: 0x3DBD374 VA: 0x3DBD374
	public void .ctor() { }
}
