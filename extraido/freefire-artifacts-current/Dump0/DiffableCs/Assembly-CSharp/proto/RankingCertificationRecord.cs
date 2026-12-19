// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingCertificationRecord // TypeDefIndex: 7466
{

	// Fields
	[ProtoMember(1)]
	public uint rank_stage; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public float[] recent_ratings; // 0x18
	[ProtoMember(3)]
	public float current_rating; // 0x20
	[ProtoMember(4)]
	public float peak_rating; // 0x24
	[ProtoMember(5)]
	public ERankingCertification.Level certification_level; // 0x28
	[ProtoMember(6)]
	public bool is_rating_ready; // 0x2C

	// Methods

	// RVA: 0x3A933CC Offset: 0x3A933CC VA: 0x3A933CC
	public void .ctor() { }
}
