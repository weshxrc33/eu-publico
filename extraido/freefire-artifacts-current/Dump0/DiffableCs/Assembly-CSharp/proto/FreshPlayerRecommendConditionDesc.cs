// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FreshPlayerRecommendConditionDesc // TypeDefIndex: 10463
{

	// Fields
	[ProtoMember(1)]
	public uint cdt_relation; // 0x10
	[ProtoMember(2)]
	public uint friends_cnt_lower_limit; // 0x14
	[ProtoMember(3)]
	public uint friends_cnt_upper_limit; // 0x18
	[ProtoMember(4)]
	public uint recent_friends_online_cnt_lower_limit; // 0x1C
	[ProtoMember(5)]
	public uint recent_friends_online_cnt_upper_limit; // 0x20
	[ProtoMember(6)]
	public uint page_show_count; // 0x24

	// Methods

	// RVA: 0x3EC6B14 Offset: 0x3EC6B14 VA: 0x3EC6B14
	public void .ctor() { }
}
