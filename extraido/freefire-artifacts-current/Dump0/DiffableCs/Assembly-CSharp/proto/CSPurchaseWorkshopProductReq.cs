// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPurchaseWorkshopProductReq // TypeDefIndex: 8960
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string workshop_code; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string product_id; // 0x18
	[ProtoMember(3)]
	public uint purchase_cnt; // 0x20
	[ProtoMember(4)]
	public uint expected_price; // 0x24
	[ProtoMember(5)]
	public ulong match_id; // 0x28

	// Methods

	// RVA: 0x3CA602C Offset: 0x3CA602C VA: 0x3CA602C
	public void .ctor() { }
}
