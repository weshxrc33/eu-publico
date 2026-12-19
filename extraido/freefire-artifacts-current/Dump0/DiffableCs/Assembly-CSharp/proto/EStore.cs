// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EStore // TypeDefIndex: 6817
{

	// Methods

	// RVA: 0x3A87860 Offset: 0x3A87860 VA: 0x3A87860
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GiftRankType // TypeDefIndex: 6802
{

	// Fields
	public int value__; // 0x0
	public const EStore.GiftRankType GiftRankType_NONE = 0;
	public const EStore.GiftRankType GiftRankType_RECEIVER = 1;
	public const EStore.GiftRankType GiftRankType_GIVER = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum IapType // TypeDefIndex: 6803
{

	// Fields
	public int value__; // 0x0
	public const EStore.IapType IapType_NORMAL = 0;
	public const EStore.IapType IapType_VETERAN = 1;
	public const EStore.IapType IapType_NEWBIE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum IapConsumeType // TypeDefIndex: 6804
{

	// Fields
	public int value__; // 0x0
	public const EStore.IapConsumeType IapConsumeType_CASH = 0;
	public const EStore.IapConsumeType IapConsumeType_DIAMOND = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum IapSpecialDropType // TypeDefIndex: 6805
{

	// Fields
	public int value__; // 0x0
	public const EStore.IapSpecialDropType IapSpecialDropType_NONE = 0;
	public const EStore.IapSpecialDropType IapSpecialDropType_HEAD_SHOT_KILLS = 1;
	public const EStore.IapSpecialDropType IapSpecialDropType_KILLS = 2;
	public const EStore.IapSpecialDropType IapSpecialDropType_HP_PKG_USED_CNT = 3;
	public const EStore.IapSpecialDropType IapSpecialDropType_DAMAGE = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum IapStoreType // TypeDefIndex: 6806
{

	// Fields
	public int value__; // 0x0
	public const EStore.IapStoreType IapStoreType_NONE = 0;
	public const EStore.IapStoreType IapStoreType_AFTER_FIGHT = 1;
	public const EStore.IapStoreType IapStoreType_WEB_ACTIVITY = 2;
	public const EStore.IapStoreType IapStoreType_OPTIONAL_BUNDLE = 3;
	public const EStore.IapStoreType IapStoreType_VIPCARD = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum IapDropSituation // TypeDefIndex: 6807
{

	// Fields
	public int value__; // 0x0
	public const EStore.IapDropSituation IapDropSituation_NONE = 0;
	public const EStore.IapDropSituation IapDropSituation_AFTER_FIGHT = 1;
	public const EStore.IapDropSituation IapDropSituation_RECHARGE = 2;
	public const EStore.IapDropSituation IapDropSituation_EXCHANGE_ITEM = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RebateCardBillStatus // TypeDefIndex: 6808
{

	// Fields
	public int value__; // 0x0
	public const EStore.RebateCardBillStatus RebateCardBillStatus_NONE = 0;
	public const EStore.RebateCardBillStatus RebateCardBillStatus_HITTING = 1;
	public const EStore.RebateCardBillStatus RebateCardBillStatus_DONE = 2;
	public const EStore.RebateCardBillStatus RebateCardBillStatus_TIMEOUT = 3;
	public const EStore.RebateCardBillStatus RebateCardBillStatus_PENDING = 4;
	public const EStore.RebateCardBillStatus RebateCardBillStatus_INVALID = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum NewbieTopupOfferStatus // TypeDefIndex: 6809
{

	// Fields
	public int value__; // 0x0
	public const EStore.NewbieTopupOfferStatus NewbieTopupOfferStatus_UNKNOWN = 0;
	public const EStore.NewbieTopupOfferStatus NewbieTopupOfferStatus_AVAILABLE = 1;
	public const EStore.NewbieTopupOfferStatus NewbieTopupOfferStatus_PENDING = 2;
	public const EStore.NewbieTopupOfferStatus NewbieTopupOfferStatus_PURCHASED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PbwConsumeType // TypeDefIndex: 6810
{

	// Fields
	public int value__; // 0x0
	public const EStore.PbwConsumeType PbwConsumeType_CASH = 0;
	public const EStore.PbwConsumeType PbwConsumeType_DIAMOND = 1;
	public const EStore.PbwConsumeType PbwConsumeType_FREE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PayLevelRewardHintType // TypeDefIndex: 6811
{

	// Fields
	public int value__; // 0x0
	public const EStore.PayLevelRewardHintType PayLevelRewardHintType_NONE = 0;
	public const EStore.PayLevelRewardHintType PayLevelRewardHintType_NOPAY = 1;
	public const EStore.PayLevelRewardHintType PayLevelRewardHintType_PAY = 2;
	public const EStore.PayLevelRewardHintType PayLevelRewardHintType_ALL = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PayLevelInfoState // TypeDefIndex: 6812
{

	// Fields
	public int value__; // 0x0
	public const EStore.PayLevelInfoState PayLevelInfoState_RECEIVED = 0;
	public const EStore.PayLevelInfoState PayLevelInfoState_FINISHED = 1;
	public const EStore.PayLevelInfoState PayLevelInfoState_AWARDED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PurchaseItemChannel // TypeDefIndex: 6813
{

	// Fields
	public int value__; // 0x0
	public const EStore.PurchaseItemChannel PurchaseItemChannel_OTHER = 0;
	public const EStore.PurchaseItemChannel PurchaseItemChannel_GOOGLE_PLAY_POINT = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum HyperBookType // TypeDefIndex: 6814
{

	// Fields
	public int value__; // 0x0
	public const EStore.HyperBookType HyperBookType_FREE = 0;
	public const EStore.HyperBookType HyperBookType_PAID = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DeliverItemStatus // TypeDefIndex: 6815
{

	// Fields
	public int value__; // 0x0
	public const EStore.DeliverItemStatus DeliverItemStatus_NONE = 0;
	public const EStore.DeliverItemStatus DeliverItemStatus_MAIL_SENT = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PbwActivityType // TypeDefIndex: 6816
{

	// Fields
	public int value__; // 0x0
	public const EStore.PbwActivityType PbwActivityType_NONE = 0;
	public const EStore.PbwActivityType PbwActivityType_GENERAL = 1;
	public const EStore.PbwActivityType PbwActivityType_FRESH = 2;
	public const EStore.PbwActivityType PbwActivityType_LUPV1 = 3;
	public const EStore.PbwActivityType PbwActivityType_LUPV2 = 4;
}
