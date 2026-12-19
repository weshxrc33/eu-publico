// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ERankingCertification // TypeDefIndex: 7464
{

	// Methods

	// RVA: 0x3A93320 Offset: 0x3A93320 VA: 0x3A93320
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Level // TypeDefIndex: 7462
{

	// Fields
	public int value__; // 0x0
	public const ERankingCertification.Level Level_NONE = 0;
	public const ERankingCertification.Level Level_SILVER = 1;
	public const ERankingCertification.Level Level_GOLD = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RatingSkipReason // TypeDefIndex: 7463
{

	// Fields
	public int value__; // 0x0
	public const ERankingCertification.RatingSkipReason RatingSkipReason_NONE = 0;
	public const ERankingCertification.RatingSkipReason RatingSkipReason_TEAMMATE_NEGATIVE_BEHAVIOR = 1;
	public const ERankingCertification.RatingSkipReason RatingSkipReason_HACKER = 2;
}
