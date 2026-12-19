// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPony25BRedDotInfoRes // TypeDefIndex: 9643
{

	// Fields
	[ProtoMember(1)]
	public bool has_claimable_red_dot; // 0x10
	[ProtoMember(2)]
	public uint cur_progress; // 0x14
	[ProtoMember(3)]
	public List<Pony25BPOIBaseDesc> poi_bases; // 0x18
	[ProtoMember(4)]
	public List<Pony25BPOIExploreDesc> poi_explores; // 0x20

	// Methods

	// RVA: 0x3DB035C Offset: 0x3DB035C VA: 0x3DB035C
	public void .ctor() { }
}
