// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopCategoryPageDesc // TypeDefIndex: 10695
{

	// Fields
	[ProtoMember(1)]
	public uint page_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string page_key; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] tags; // 0x20
	[ProtoMember(4)]
	public uint maps_count; // 0x28
	[ProtoMember(5)]
	public uint cate_type; // 0x2C
	[ProtoMember(6)]
	public uint secondary_sorted_order; // 0x30
	[ProtoMember(7)]
	public ulong feature_id; // 0x38
	[ProtoMember(8)]
	public uint parameters_ugc_group_id; // 0x40
	[ProtoMember(9)]
	public uint secondary_maps_count; // 0x44

	// Methods

	// RVA: 0x3FBDE68 Offset: 0x3FBDE68 VA: 0x3FBDE68
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CateType // TypeDefIndex: 10694
{

	// Fields
	public int value__; // 0x0
	public const WorkshopCategoryPageDesc.CateType CateTypeTags = 0;
	public const WorkshopCategoryPageDesc.CateType CateTypeMostPopular = 1;
	public const WorkshopCategoryPageDesc.CateType CateTypeSubscribe = 2;
	public const WorkshopCategoryPageDesc.CateType CateTypeOfficialCreator = 3;
}
