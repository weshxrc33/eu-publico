// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBuyRelayMartGoodsReq // TypeDefIndex: 9865
{

	// Fields
	[ProtoMember(1)]
	public uint relay_mart_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] goods_list; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string discount_code; // 0x20
	[ProtoMember(4)]
	public bool use_backup_code; // 0x28
	[ProtoMember(5)]
	public uint discount_code_from; // 0x2C

	// Methods

	// RVA: 0x3DB4CE8 Offset: 0x3DB4CE8 VA: 0x3DB4CE8
	public void .ctor() { }
}
