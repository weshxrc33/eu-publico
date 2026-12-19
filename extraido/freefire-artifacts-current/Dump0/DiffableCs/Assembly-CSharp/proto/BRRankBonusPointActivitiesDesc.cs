// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BRRankBonusPointActivitiesDesc : IMessage // TypeDefIndex: 11033
{

	// Fields
	[ProtoMember(1)]
	public long start_time; // 0x10
	[ProtoMember(2)]
	public long end_time; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string region; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] score_types; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] rank_sort_ids; // 0x30
	[ProtoMember(6)]
	public int ratio; // 0x38

	// Methods

	// RVA: 0x40B04AC Offset: 0x40B04AC VA: 0x40B04AC
	public void .ctor() { }

	// RVA: 0x40B0510 Offset: 0x40B0510 VA: 0x40B0510 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
