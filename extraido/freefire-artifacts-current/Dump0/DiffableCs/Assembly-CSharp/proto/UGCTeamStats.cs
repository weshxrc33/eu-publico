// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class UGCTeamStats // TypeDefIndex: 8878
{

	// Fields
	[ProtoMember(1)]
	public ulong team_index; // 0x10
	[ProtoMember(2)]
	public int team_score; // 0x18
	[ProtoMember(3)]
	public uint team_rank; // 0x1C
	[ProtoMember(4)]
	public bool is_quit; // 0x20
	[ProtoMember(5)]
	public List<UGCPlayerStats> all_teammates; // 0x28

	// Methods

	// RVA: 0x3CA3628 Offset: 0x3CA3628 VA: 0x3CA3628
	public void .ctor() { }
}
