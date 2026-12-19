// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VeteranRankBuffTimeDesc : IMessage // TypeDefIndex: 10811
{

	// Fields
	[ProtoMember(1)]
	public uint match_mode; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x14
	[ProtoMember(3)]
	public uint protect_times; // 0x18
	[ProtoMember(4)]
	public uint rank_sort_id; // 0x1C

	// Methods

	// RVA: 0x3FC5114 Offset: 0x3FC5114 VA: 0x3FC5114
	public void .ctor() { }

	// RVA: 0x3FC511C Offset: 0x3FC511C VA: 0x3FC511C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
