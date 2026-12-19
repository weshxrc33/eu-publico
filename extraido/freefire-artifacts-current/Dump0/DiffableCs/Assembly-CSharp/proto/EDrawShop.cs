// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EDrawShop // TypeDefIndex: 7434
{

	// Methods

	// RVA: 0x3A92F38 Offset: 0x3A92F38 VA: 0x3A92F38
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RareType // TypeDefIndex: 7429
{

	// Fields
	public int value__; // 0x0
	public const EDrawShop.RareType RareType_NORMAL = 0;
	public const EDrawShop.RareType RareType_RARE = 1;
	public const EDrawShop.RareType RareType_SUPER_RARE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DiscountType // TypeDefIndex: 7430
{

	// Fields
	public int value__; // 0x0
	public const EDrawShop.DiscountType DiscountType_NONE = 0;
	public const EDrawShop.DiscountType DiscountType_NORMAL_DISCOUNT = 1;
	public const EDrawShop.DiscountType DiscountType_LIMIT_DISCOUNT = 2;
	public const EDrawShop.DiscountType DiscountType_DAILY_DISCOUNT = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PurChaseType // TypeDefIndex: 7431
{

	// Fields
	public int value__; // 0x0
	public const EDrawShop.PurChaseType PurChaseType_NONE = 0;
	public const EDrawShop.PurChaseType PurChaseType_FREE = 1;
	public const EDrawShop.PurChaseType PurChaseType_ITEM = 2;
	public const EDrawShop.PurChaseType PurChaseType_CURRENCY = 3;
	public const EDrawShop.PurChaseType PurchaseType_MIXED = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LimitedPoolOperationType // TypeDefIndex: 7432
{

	// Fields
	public int value__; // 0x0
	public const EDrawShop.LimitedPoolOperationType LimitedPoolOperationType_NONE = 0;
	public const EDrawShop.LimitedPoolOperationType LimitedPoolOperationType_FIRST_DRAW = 1;
	public const EDrawShop.LimitedPoolOperationType LimitedPoolOperationType_NORMAL_PURCHASE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AdminResetType // TypeDefIndex: 7433
{

	// Fields
	public int value__; // 0x0
	public const EDrawShop.AdminResetType ResetType_NONE = 0;
	public const EDrawShop.AdminResetType ResetType_LIMITED_POOL = 1;
	public const EDrawShop.AdminResetType ResetType_UNLIMITED_WHEEL = 2;
	public const EDrawShop.AdminResetType ResetType_UNLIMITED_TOWER = 3;
}
