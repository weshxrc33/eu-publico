// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EDrawClanLuckyBagResultType // TypeDefIndex: 7176
{

	// Methods

	// RVA: 0x3A8DB64 Offset: 0x3A8DB64 VA: 0x3A8DB64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ResultType // TypeDefIndex: 7175
{

	// Fields
	public int value__; // 0x0
	public const EDrawClanLuckyBagResultType.ResultType ResultType_NONE = 0;
	public const EDrawClanLuckyBagResultType.ResultType ResultType_SUCCESS = 1;
	public const EDrawClanLuckyBagResultType.ResultType ResultType_TOO_EARLY = 2;
	public const EDrawClanLuckyBagResultType.ResultType ResultType_MAX_NUM_PER_DAY = 3;
	public const EDrawClanLuckyBagResultType.ResultType ResultType_EXPIRED = 4;
	public const EDrawClanLuckyBagResultType.ResultType ResultType_ALL_TAKEN = 5;
	public const EDrawClanLuckyBagResultType.ResultType ResultType_ALREADY_DRAWN = 6;
	public const EDrawClanLuckyBagResultType.ResultType ResultType_BAG_NOT_FOUND = 7;
}
