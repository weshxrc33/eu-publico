// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MentorSettingDesc // TypeDefIndex: 10747
{

	// Fields
	[ProtoMember(1)]
	public uint br_max_rank; // 0x10
	[ProtoMember(2)]
	public uint cs_max_rank; // 0x14
	[ProtoMember(3)]
	public uint br_max_rank_sort_id; // 0x18
	[ProtoMember(4)]
	public uint cs_max_rank_sort_id; // 0x1C
	[ProtoMember(5)]
	public List<string> open_recommend_list_filter_regions; // 0x20

	// Methods

	// RVA: 0x3FC06DC Offset: 0x3FC06DC VA: 0x3FC06DC
	public void .ctor() { }
}
