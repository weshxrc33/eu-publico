// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountRelayMartInfoRes // TypeDefIndex: 9855
{

	// Fields
	[ProtoMember(1)]
	public List<RelayMartDiscountCodeInfo> discount_code_infos; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] purchased_goods_ids; // 0x18
	[ProtoMember(3)]
	public List<string> backup_codes_used; // 0x20
	[ProtoMember(4)]
	public List<RelayMartSharedDiscountCode> received_discount_codes; // 0x28

	// Methods

	// RVA: 0x3DB4870 Offset: 0x3DB4870 VA: 0x3DB4870
	public void .ctor() { }
}
