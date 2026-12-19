// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Create25BAccountInfo // TypeDefIndex: 9593
{

	// Fields
	[ProtoMember(1)]
	public uint total_build_count; // 0x10
	[ProtoMember(2)]
	public List<Create25BVoteInfo> vote_infos; // 0x18
	[ProtoMember(3)]
	public List<Create25BBuildInfo> build_infos; // 0x20
	[ProtoMember(4)]
	public bool is_claimed; // 0x28

	// Methods

	// RVA: 0x3DAF22C Offset: 0x3DAF22C VA: 0x3DAF22C
	public void .ctor() { }
}
