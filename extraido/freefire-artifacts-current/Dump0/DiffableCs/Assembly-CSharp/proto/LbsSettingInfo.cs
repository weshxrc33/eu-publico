// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LbsSettingInfo // TypeDefIndex: 11101
{

	// Fields
	[ProtoMember(1)]
	public bool coor_upload_switch_open; // 0x10
	[ProtoMember(2)]
	public bool query_switch_open; // 0x11
	[ProtoMember(3)]
	public uint geo_hash_precision; // 0x14
	[ProtoMember(4)]
	public uint area_coor_cnt_limit; // 0x18
	[ProtoMember(5)]
	public bool query_nearby_area; // 0x1C
	[ProtoMember(6)]
	public uint level_limit; // 0x20
	[ProtoMember(7)]
	public double query_radius; // 0x28
	[ProtoMember(8)]
	public long query_result_cache_time; // 0x30
	[ProtoMember(9)]
	public bool coor_compare_switch_open; // 0x38

	// Methods

	// RVA: 0x41B0E68 Offset: 0x41B0E68 VA: 0x41B0E68
	public void .ctor() { }
}
