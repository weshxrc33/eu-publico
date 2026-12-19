// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopRecommendSeriesDesc // TypeDefIndex: 10697
{

	// Fields
	[ProtoMember(1)]
	public uint series_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string series_name; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string series_icon; // 0x28
	[ProtoMember(5)]
	public uint series_type; // 0x30
	[ProtoMember(7)]
	public long shelf_timestamp; // 0x38
	[ProtoMember(8)]
	public long under_timestamp; // 0x40
	[ProtoMember(9)]
	public uint source_map_cat_id; // 0x48
	[ProtoMember(10)]
	public ulong feature_id; // 0x50
	[ProtoMember(11)]
	public uint parameters_ugc_group_id; // 0x58
	[ProtoMember(12)]
	public bool is_mocha_abt; // 0x5C
	[ProtoMember(13)]
	public uint external_display_count; // 0x60
	[ProtoMember(14)]
	public List<string> include_map_codes; // 0x68
	[ProtoMember(15)]
	public uint source_map_pool_type; // 0x70
	[ProtoMember(16)]
	[DefaultValue("")]
	public string default_series_name; // 0x78
	[ProtoMember(17)]
	public uint display_num; // 0x80

	// Methods

	// RVA: 0x3FBDECC Offset: 0x3FBDECC VA: 0x3FBDECC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SeriesType // TypeDefIndex: 10696
{

	// Fields
	public int value__; // 0x0
	public const WorkshopRecommendSeriesDesc.SeriesType SeriesTypeModularRecomm = 0;
	public const WorkshopRecommendSeriesDesc.SeriesType SeriesTypePersonalRecomm = 1;
	public const WorkshopRecommendSeriesDesc.SeriesType SeriesTypeHistory = 2;
	public const WorkshopRecommendSeriesDesc.SeriesType SeriesTypeMostPopular = 3;
	public const WorkshopRecommendSeriesDesc.SeriesType SeriesTypeSubscribe = 4;
	public const WorkshopRecommendSeriesDesc.SeriesType SeriesTypeDiscover = 6;
}
