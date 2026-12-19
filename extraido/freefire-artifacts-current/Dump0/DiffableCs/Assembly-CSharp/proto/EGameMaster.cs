// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EGameMaster // TypeDefIndex: 7471
{

	// Methods

	// RVA: 0x3A93468 Offset: 0x3A93468 VA: 0x3A93468
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ExchangeItemSource // TypeDefIndex: 7469
{

	// Fields
	public int value__; // 0x0
	public const EGameMaster.ExchangeItemSource ExchangeItemSource_DIRECT_ALL_PLAYER = 0;
	public const EGameMaster.ExchangeItemSource ExchangeItemSource_DIRECT_RANDOM_PLAYER = 1;
	public const EGameMaster.ExchangeItemSource ExchangeItemSource_DIRECT_TARGET_PLAYER = 2;
	public const EGameMaster.ExchangeItemSource ExchangeItemSource_PRE_HUNTER = 3;
	public const EGameMaster.ExchangeItemSource ExchangeItemSource_PRE_PUBLIC_ENEMY = 4;
	public const EGameMaster.ExchangeItemSource ExchangeItemSource_POST_HUNTER = 5;
	public const EGameMaster.ExchangeItemSource ExchangeItemSource_POST_PUBLIC_ENEMY = 6;
	public const EGameMaster.ExchangeItemSource ExchangeItemSource_SCAN_LOOP = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RewardRecordState // TypeDefIndex: 7470
{

	// Fields
	public int value__; // 0x0
	public const EGameMaster.RewardRecordState RewardRecordState_PENDING = 0;
	public const EGameMaster.RewardRecordState RewardRecordState_CAN_POST = 1;
	public const EGameMaster.RewardRecordState RewardRecordState_DONE = 2;
}
