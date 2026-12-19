// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NColor25BChallengeRankDefaultDesc // TypeDefIndex: 10956
{

	// Fields
	[ProtoMember(1)]
	public uint challenge_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] score_times; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] percentage; // 0x20

	// Methods

	// RVA: 0x40AD304 Offset: 0x40AD304 VA: 0x40AD304
	public void .ctor() { }
}
