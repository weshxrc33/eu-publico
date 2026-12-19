// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchStatsHippoHeartbeat // TypeDefIndex: 7591
{

	// Fields
	[ProtoMember(1)]
	public ulong match_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] account_ids; // 0x18

	// Methods

	// RVA: 0x3A95ADC Offset: 0x3A95ADC VA: 0x3A95ADC
	public void .ctor() { }
}
