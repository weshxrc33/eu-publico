// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ESharedGacha // TypeDefIndex: 7448
{

	// Methods

	// RVA: 0x3A93144 Offset: 0x3A93144 VA: 0x3A93144
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RareType // TypeDefIndex: 7445
{

	// Fields
	public int value__; // 0x0
	public const ESharedGacha.RareType RareType_NONE = 0;
	public const ESharedGacha.RareType RareType_S = 1;
	public const ESharedGacha.RareType RareType_A = 2;
	public const ESharedGacha.RareType RareType_B = 3;
	public const ESharedGacha.RareType RareType_C = 4;
	public const ESharedGacha.RareType RareType_D = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DrawStatus // TypeDefIndex: 7446
{

	// Fields
	public int value__; // 0x0
	public const ESharedGacha.DrawStatus DrawStatus_SUCCESS = 0;
	public const ESharedGacha.DrawStatus DrawStatus_PARTIAL = 1;
	public const ESharedGacha.DrawStatus DrawStatus_POOL_EMPTY = 2;
	public const ESharedGacha.DrawStatus DrawStatus_PITY_FAILED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PurchaseType // TypeDefIndex: 7447
{

	// Fields
	public int value__; // 0x0
	public const ESharedGacha.PurchaseType PurchaseType_NONE = 0;
	public const ESharedGacha.PurchaseType PurchaseType_CD_FREE = 1;
	public const ESharedGacha.PurchaseType PurchaseType_DISCOUNT_FREE = 2;
	public const ESharedGacha.PurchaseType PurchaseType_ITEM = 3;
	public const ESharedGacha.PurchaseType PurchaseType_CURRENCY = 4;
	public const ESharedGacha.PurchaseType PurchaseType_MIXED = 5;
}
