// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopProductInfo // TypeDefIndex: 7141
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string product_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string workshop_code; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string item_code; // 0x20
	[ProtoMember(4)]
	public EWorkshop.LimitedPurchaseType limited_purchase_type; // 0x28
	[ProtoMember(5)]
	public uint limited_purchase_times; // 0x2C
	[ProtoMember(6)]
	public uint account_purchase_times; // 0x30
	[ProtoMember(7)]
	public EWorkshop.ProductStatus product_status; // 0x34
	[ProtoMember(8)]
	[DefaultValue("")]
	public string name; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string description; // 0x40
	[ProtoMember(10)]
	[DefaultValue("")]
	public string icon; // 0x48
	[ProtoMember(11)]
	public uint price; // 0x50
	[ProtoMember(12)]
	public long shelf_time; // 0x58
	[ProtoMember(13)]
	public long under_time; // 0x60
	[ProtoMember(14)]
	public long updated_at; // 0x68
	[ProtoMember(15)]
	public WorkshopProductLocalization localization; // 0x70
	[ProtoMember(16)]
	public List<WorkshopProductRegionConfig> region_config; // 0x78

	// Methods

	// RVA: 0x3A8D774 Offset: 0x3A8D774 VA: 0x3A8D774
	public void .ctor() { }
}
