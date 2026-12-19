// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ELottery // TypeDefIndex: 6796
{

	// Methods

	// RVA: 0x3A87630 Offset: 0x3A87630 VA: 0x3A87630
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LotteryType // TypeDefIndex: 6783
{

	// Fields
	public int value__; // 0x0
	public const ELottery.LotteryType LotteryType_NONE = 0;
	public const ELottery.LotteryType LotteryType_ONE = 1;
	public const ELottery.LotteryType LotteryType_SOME = 2;
	public const ELottery.LotteryType LotteryType_DROPUP_BUFF = 3;
	public const ELottery.LotteryType LotteryType_RERANDOM = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PoolType // TypeDefIndex: 6784
{

	// Fields
	public int value__; // 0x0
	public const ELottery.PoolType PoolType_ALL = 0;
	public const ELottery.PoolType PoolType_FR = 1;
	public const ELottery.PoolType PoolType_R = 2;
	public const ELottery.PoolType PoolType_SR = 3;
	public const ELottery.PoolType PoolType_NO_R = 4;
	public const ELottery.PoolType PoolType_NO_SR = 5;
	public const ELottery.PoolType PoolType_NO_R_SR = 6;
	public const ELottery.PoolType PoolType_NO_FR = 7;
	public const ELottery.PoolType PoolType_NO_FR_R = 8;
	public const ELottery.PoolType PoolType_NO_FR_SR = 9;
	public const ELottery.PoolType PoolType_NO_FR_R_SR = 10;
	public const ELottery.PoolType PoolType_MUST_DROP = 11;
	public const ELottery.PoolType PoolType_VETERAN = 12;
	public const ELottery.PoolType PoolType_LUCKY_SPIN = 13;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CoinType // TypeDefIndex: 6785
{

	// Fields
	public int value__; // 0x0
	public const ELottery.CoinType CoinType_NONE = 0;
	public const ELottery.CoinType CoinType_COINS = 1;
	public const ELottery.CoinType CoinType_GEMS = 2;
	public const ELottery.CoinType CoinType_ONLYTOKEN = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum WeightType // TypeDefIndex: 6786
{

	// Fields
	public int value__; // 0x0
	public const ELottery.WeightType WeightType_NONE = 0;
	public const ELottery.WeightType WeightType_FIRST_REWARD = 1;
	public const ELottery.WeightType WeightType_BASE = 2;
	public const ELottery.WeightType WeightType_SECOND_LEVEL = 3;
	public const ELottery.WeightType WeightType_THIRD_LEVEL = 4;
	public const ELottery.WeightType WeightType_VETERAN = 5;
	public const ELottery.WeightType WeightType_FOURTH_LEVEL = 6;
	public const ELottery.WeightType WeightType_FIFTH_LEVEL = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ConsumeType // TypeDefIndex: 6787
{

	// Fields
	public int value__; // 0x0
	public const ELottery.ConsumeType ConsumeType_NONE = 0;
	public const ELottery.ConsumeType ConsumeType_FREE = 1;
	public const ELottery.ConsumeType ConsumeType_EXCHANGE_ITEM = 2;
	public const ELottery.ConsumeType ConsumeType_MONEY = 3;
	public const ELottery.ConsumeType ConsumeType_MIXED = 4;
	public const ELottery.ConsumeType ConsumeType_DISCOUNT_FREE = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ExtraRewardState // TypeDefIndex: 6788
{

	// Fields
	public int value__; // 0x0
	public const ELottery.ExtraRewardState ExtraRewardState_NONE = 0;
	public const ELottery.ExtraRewardState ExtraRewardState_RECEIVED = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Type // TypeDefIndex: 6789
{

	// Fields
	public int value__; // 0x0
	public const ELottery.Type Type_NORMAL = 0;
	public const ELottery.Type Type_TURNTABLE = 1;
	public const ELottery.Type Type_LIMIT_POOL = 4;
	public const ELottery.Type Type_TOKEN_GACHA = 5;
	public const ELottery.Type Type_COMPLETION = 7;
	public const ELottery.Type Type_HACKERSTORE = 8;
	public const ELottery.Type Type_UNLIMIT_POOL = 9;
	public const ELottery.Type Type_DOUBLE_WHEEL = 10;
	public const ELottery.Type Type_SHARED_GACHA = 11;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RareType // TypeDefIndex: 6790
{

	// Fields
	public int value__; // 0x0
	public const ELottery.RareType RareType_NORMAL = 0;
	public const ELottery.RareType RareType_RARE = 1;
	public const ELottery.RareType RareType_SUPER_RARE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LimitPurchaseType // TypeDefIndex: 6791
{

	// Fields
	public int value__; // 0x0
	public const ELottery.LimitPurchaseType LimitPurchaseType_NONE = 0;
	public const ELottery.LimitPurchaseType LimitPurchaseType_DAILY = 1;
	public const ELottery.LimitPurchaseType LimitPurchaseType_SUBID = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ExtraRewardCdtType // TypeDefIndex: 6792
{

	// Fields
	public int value__; // 0x0
	public const ELottery.ExtraRewardCdtType ExtraRewardCdtType_NONE = 0;
	public const ELottery.ExtraRewardCdtType ExtraRewardCdtType_LOTTERY_COUNT = 1;
	public const ELottery.ExtraRewardCdtType ExtraRewardCdtType_PROGRESS = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BuffUpDisplayLevel // TypeDefIndex: 6793
{

	// Fields
	public int value__; // 0x0
	public const ELottery.BuffUpDisplayLevel BuffUpDisplayLevel_LOW = 0;
	public const ELottery.BuffUpDisplayLevel BuffUpDisplayLevel_MEDIUM = 1;
	public const ELottery.BuffUpDisplayLevel BuffUpDisplayLevel_HIGH = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LuckySpinType // TypeDefIndex: 6794
{

	// Fields
	public int value__; // 0x0
	public const ELottery.LuckySpinType LuckySpinType_NONE = 0;
	public const ELottery.LuckySpinType LuckySpinType_LOTTERY = 1;
	public const ELottery.LuckySpinType LuckySpinType_LIMITED_CHEST = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ExchangeItemGroupType // TypeDefIndex: 6795
{

	// Fields
	public int value__; // 0x0
	public const ELottery.ExchangeItemGroupType EXCHANGE_ITEM_GROUP_1 = 0;
	public const ELottery.ExchangeItemGroupType EXCHANGE_ITEM_GROUP_2 = 1;
}
