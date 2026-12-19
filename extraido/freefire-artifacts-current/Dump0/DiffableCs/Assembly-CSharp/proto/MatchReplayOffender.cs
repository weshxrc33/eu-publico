// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchReplayOffender // TypeDefIndex: 9182
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public List<MatchReplayReporter> reporters; // 0x20
	[ProtoMember(4)]
	public MatchReplayStats match_stats; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] behavior_rule_ids; // 0x30

	// Methods

	// RVA: 0x3CAEB3C Offset: 0x3CAEB3C VA: 0x3CAEB3C
	public void .ctor() { }
}
