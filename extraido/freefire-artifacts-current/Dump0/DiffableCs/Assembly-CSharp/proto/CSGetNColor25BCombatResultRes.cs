// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNColor25BCombatResultRes // TypeDefIndex: 9637
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] defeat_rate; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public long[] defeat_time; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public List<CSGetNColor25BCombatResultRes.RatingType> type; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] defeat_challenge_time; // 0x28

	// Methods

	// RVA: 0x3DB009C Offset: 0x3DB009C VA: 0x3DB009C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RatingType // TypeDefIndex: 9636
{

	// Fields
	public int value__; // 0x0
	public const CSGetNColor25BCombatResultRes.RatingType NONE = 0;
	public const CSGetNColor25BCombatResultRes.RatingType SSScore = 1;
	public const CSGetNColor25BCombatResultRes.RatingType SScore = 2;
	public const CSGetNColor25BCombatResultRes.RatingType AScore = 3;
	public const CSGetNColor25BCombatResultRes.RatingType BScore = 4;
}
