// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNB2ReSysCombatResultRes // TypeDefIndex: 10139
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] defeat_rate; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public long[] defeat_time; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public List<CSGetNB2ReSysCombatResultRes.RatingType> type; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] defeat_challenge_time; // 0x28

	// Methods

	// RVA: 0x3DBAFC0 Offset: 0x3DBAFC0 VA: 0x3DBAFC0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RatingType // TypeDefIndex: 10138
{

	// Fields
	public int value__; // 0x0
	public const CSGetNB2ReSysCombatResultRes.RatingType NONE = 0;
	public const CSGetNB2ReSysCombatResultRes.RatingType SSScore = 1;
	public const CSGetNB2ReSysCombatResultRes.RatingType SScore = 2;
	public const CSGetNB2ReSysCombatResultRes.RatingType AScore = 3;
	public const CSGetNB2ReSysCombatResultRes.RatingType BScore = 4;
}
