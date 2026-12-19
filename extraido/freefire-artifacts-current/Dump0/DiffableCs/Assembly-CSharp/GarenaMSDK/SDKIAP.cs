// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public static class SDKIAP // TypeDefIndex: 39642
{

	// Fields
	public static string IAPItemIdentifierTemplate; // 0x0
	public static string VirtualCurrencyName; // 0x8
	[CompilerGenerated]
	private static bool <PaymentTestChannelEnabled>k__BackingField; // 0x10
	internal static Action<SDKIAP.IAPItem[], ErrorCode, string> OnLoadedIAPItems; // 0x18
	internal static Action<SDKIAP.LoadEventConfigsResult> OnLoadEventConfigs; // 0x20
	internal static Action<SDKIAP.LoadEventIAPResult> OnLoadedEventIAPItems; // 0x28
	internal static Action<SDKIAP_iOS.IAPPayRequestInfo> OnIAPPayFinish; // 0x30
	internal static Action<SDKIAP_iOS.IAPPayRequestInfo> OnIAPPayFail; // 0x38
	internal static Action<SDKIAP_iOS.IAPPayRequestInfo> OnDistributeGoodsFinish; // 0x40
	internal static Action<SDKIAP_iOS.IAPPayRequestInfo> OnDistributeGoodsFailure; // 0x48
	internal static Action<SDKIAP_iOS.IAPPayRequestInfo> OnNetworkError; // 0x50
	internal static Action<SDKIAP_iOS.RebatePurchaseRet> OnPurchasedRebateOption; // 0x58
	internal static Action<SDKIAP.RebateOption[], ErrorCode, string> OnLoadedRebateOptions; // 0x60
	internal static Action<SDKIAP.RebateRedeemResult[], ErrorCode, string> OnRedeemedRebateOptions; // 0x68
	public static SDKIAP.LogCallback OnLog; // 0x70
	public static SDKIAP.LogCallback OnLogError; // 0x78
	public static bool ShouldLogVerbose; // 0x80
	private static readonly Dictionary<string, Dictionary<bool, string>> PaymentShopUrls; // 0x88
	public static string ConfigPaymentShopUrl; // 0x90
	public static string OverridePaymentShopUrl; // 0x98
	public static uint OverrideProduction; // 0xA0

	// Properties
	public static bool PaymentTestChannelEnabled { get; set; }

	// Methods

	// RVA: 0x7340EE4 Offset: 0x7340EE4 VA: 0x7340EE4
	public static bool IsOK(ErrorCode errorCode) { }

	// RVA: 0x7340F40 Offset: 0x7340F40 VA: 0x7340F40
	public static string FormatIAPItemIdentifier(string itemID) { }

	[CompilerGenerated]
	// RVA: 0x7340FE0 Offset: 0x7340FE0 VA: 0x7340FE0
	public static bool get_PaymentTestChannelEnabled() { }

	[CompilerGenerated]
	// RVA: 0x734105C Offset: 0x734105C VA: 0x734105C
	private static void set_PaymentTestChannelEnabled(bool value) { }

	// RVA: 0x73410E8 Offset: 0x73410E8 VA: 0x73410E8
	internal static void RestoreIAP(int serverId = 0, int roleId = 0) { }

	// RVA: 0x7341240 Offset: 0x7341240 VA: 0x7341240
	internal static void Log(string log) { }

	// RVA: 0x7341320 Offset: 0x7341320 VA: 0x7341320
	internal static void LogError(string log) { }

	// RVA: 0x7341408 Offset: 0x7341408 VA: 0x7341408
	public static bool CanLoadIAPItemsOnDemand() { }

	// RVA: 0x734144C Offset: 0x734144C VA: 0x734144C
	public static bool CanGetRebateOptionsOnDemand() { }

	// RVA: 0x7341490 Offset: 0x7341490 VA: 0x7341490
	internal static void GetRebateOptions(int serverId, int roleId) { }

	// RVA: 0x7341758 Offset: 0x7341758 VA: 0x7341758
	internal static void GetRebateOptionsByRebateIds(int serverId, int roleId, long[] rebateIds) { }

	// RVA: 0x7341D74 Offset: 0x7341D74 VA: 0x7341D74
	public static bool ClearIAPItems() { }

	[IDTag(0)]
	// RVA: 0x7341DBC Offset: 0x7341DBC VA: 0x7341DBC
	internal static bool LoadIAPItems(int serverId, int roleId, bool localized, bool allItems = true, long rebateId = 0) { }

	[IDTag(1)]
	// RVA: 0x73421B4 Offset: 0x73421B4 VA: 0x73421B4
	internal static bool LoadIAPItems(int serverId, int roleId, bool localized, int[] itemIds, long[] rebateIds) { }

	// RVA: 0x7342978 Offset: 0x7342978 VA: 0x7342978
	public static void SetLocale(string locale) { }

	// RVA: 0x7342A34 Offset: 0x7342A34 VA: 0x7342A34
	public static void SetProductPrefix(string productPrefix) { }

	// RVA: 0x7342AF0 Offset: 0x7342AF0 VA: 0x7342AF0
	public static void SetEligibilityRegion(string region) { }

	// RVA: 0x7342BA4 Offset: 0x7342BA4 VA: 0x7342BA4
	public static void SetEligibilityIpCountry(string ipCountry) { }

	// RVA: 0x7342C58 Offset: 0x7342C58 VA: 0x7342C58
	public static void SetTopupLimit(int limit) { }

	// RVA: 0x7342D0C Offset: 0x7342D0C VA: 0x7342D0C
	public static void SetPaymentTestChannel(bool enabled) { }

	// RVA: 0x7342FA4 Offset: 0x7342FA4 VA: 0x7342FA4
	public static bool IsPaymentTestChannelEnabled() { }

	// RVA: 0x7343098 Offset: 0x7343098 VA: 0x7343098
	private static int ExtractItemIdFromProductIdentifier(string productIdentifier) { }

	// RVA: 0x7343170 Offset: 0x7343170 VA: 0x7343170
	public static bool IsSupportIAP() { }

	// RVA: 0x7343314 Offset: 0x7343314 VA: 0x7343314
	internal static bool IAP(string productIdentifier, long rebateId = 0, int quantity = 1, int serverId = 0, int roleId = 0, bool isOfferPersonalized = false) { }

	// RVA: 0x73439C4 Offset: 0x73439C4 VA: 0x73439C4
	internal static bool RedeemRebate(int rebateId = 0, int serverId = 0, int roleId = 0) { }

	// RVA: 0x7343C2C Offset: 0x7343C2C VA: 0x7343C2C
	public static bool ShouldScanIAPInventory() { }

	// RVA: 0x7343C74 Offset: 0x7343C74 VA: 0x7343C74
	public static bool CanObtainPendingTransactions() { }

	// RVA: 0x7343CBC Offset: 0x7343CBC VA: 0x7343CBC
	internal static string ScanIAPInventory(int serverId = 0, int roleId = 0, bool collectPendingPurchases = false) { }

	// RVA: 0x7343D68 Offset: 0x7343D68 VA: 0x7343D68
	internal static void ObtainPendingTransactions() { }

	// RVA: 0x7343EBC Offset: 0x7343EBC VA: 0x7343EBC
	public static bool IsSupportEventIAP() { }

	// RVA: 0x7343F00 Offset: 0x7343F00 VA: 0x7343F00
	internal static bool LoadEventConfigs(string region, bool activeOnly) { }

	// RVA: 0x734411C Offset: 0x734411C VA: 0x734411C
	internal static bool LoadEventIAPItems(string region, int serverId, int roleId, bool localized) { }

	// RVA: 0x73444E8 Offset: 0x73444E8 VA: 0x73444E8
	internal static bool EventIAP(string region, long eventId, string productIdentifier, int quantity = 1, int serverId = 0, int roleId = 0, bool isOfferPersonalized = false) { }

	// RVA: 0x73449D4 Offset: 0x73449D4 VA: 0x73449D4
	private static string UrlGet(string url, string key, string value) { }

	// RVA: 0x7344B74 Offset: 0x7344B74 VA: 0x7344B74
	private static string PaymentShopClientType() { }

	// RVA: 0x7344BEC Offset: 0x7344BEC VA: 0x7344BEC
	internal static string GetOriginalPaymentShopUrl(bool production, string region) { }

	[IDTag(0)]
	// RVA: 0x7345028 Offset: 0x7345028 VA: 0x7345028
	internal static string GetPaymentShopUrl(bool production, string region, string app_id, string access_token, int serverID, int roleID, bool embedded) { }

	[IDTag(1)]
	// RVA: 0x7345688 Offset: 0x7345688 VA: 0x7345688
	internal static string GetPaymentShopUrl(bool production, string region, string language, string app_id, string access_token, int serverID, int roleID, bool embedded) { }

	// RVA: 0x7345D40 Offset: 0x7345D40 VA: 0x7345D40
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ConsumeResult // TypeDefIndex: 39621
{

	// Fields
	public int value__; // 0x0
	public const SDKIAP.ConsumeResult SUCCEED = 0;
	public const SDKIAP.ConsumeResult FAILED = 1;
	public const SDKIAP.ConsumeResult SKIPPED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SkippedReason // TypeDefIndex: 39622
{

	// Fields
	public int value__; // 0x0
	public const SDKIAP.SkippedReason DEFAULT = -1;
	public const SDKIAP.SkippedReason DUPLICATE = 1;
	public const SDKIAP.SkippedReason PENDING_INTERVAL = 2;
	public const SDKIAP.SkippedReason NOT_LOGIN = 3;
	public const SDKIAP.SkippedReason GENERATE_ACCOUNT_ID_FAILED = 4;
	public const SDKIAP.SkippedReason PURCHASE_ACCOUNT_ID_NOT_FOUND = 5;
	public const SDKIAP.SkippedReason OBFUSCATED_ACCOUNT_ID_NOT_FOUND = 6;
	public const SDKIAP.SkippedReason OBFUSCATED_PROFILE_ID_NOT_FOUND = 7;
	public const SDKIAP.SkippedReason NO_LATEST_USER_INFO_FOUND = 8;
	public const SDKIAP.SkippedReason LATEST_USER_INFO_NOT_MATCH = 9;
	public const SDKIAP.SkippedReason OBFUSCATED_ACCOUNT_ID_NOT_MATCH = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class IAPItem // TypeDefIndex: 39623
{

	// Fields
	public string ItemIdentifier; // 0x10
	public bool Promotion; // 0x18
	public int VirtualCurrencyAmount; // 0x1C
	public int PromotionAmount; // 0x20
	public string ActualCurrencyName; // 0x28
	public double ActualCurrencyAmount; // 0x30
	public string PriceString; // 0x38
	public int RebateId; // 0x40
	public SDKIAP.Subscription Subscription; // 0x48

	// Methods

	// RVA: 0x7346720 Offset: 0x7346720 VA: 0x7346720
	public static SDKIAP.IAPItem _(SDKIAP_iOS.PaymentOptionItem paymentOptionItem) { }

	// RVA: 0x73468D8 Offset: 0x73468D8 VA: 0x73468D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Subscription // TypeDefIndex: 39624
{

	// Fields
	public SDKIAP.SubscriptionPeriod Period; // 0x10
	public SDKIAP.SubscriptionStatus Status; // 0x14
	public int LastPaymentTime; // 0x18
	public long GracePeriodExpiryTime; // 0x20
	public long OnHoldSince; // 0x28

	// Methods

	// RVA: 0x7346944 Offset: 0x7346944 VA: 0x7346944
	public static SDKIAP.Subscription _(SDKIAP_iOS.Subscription subscription) { }

	// RVA: 0x7346A10 Offset: 0x7346A10 VA: 0x7346A10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public enum SubscriptionStatus // TypeDefIndex: 39625
{

	// Fields
	public int value__; // 0x0
	public const SDKIAP.SubscriptionStatus None = -1;
	public const SDKIAP.SubscriptionStatus Active = 0;
	public const SDKIAP.SubscriptionStatus Expired = 1;
	public const SDKIAP.SubscriptionStatus Cancelled = 2;
	public const SDKIAP.SubscriptionStatus Revoked = 3;
	public const SDKIAP.SubscriptionStatus Transferred = 4;
	public const SDKIAP.SubscriptionStatus Scheduled = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public enum SubscriptionPeriod // TypeDefIndex: 39626
{

	// Fields
	public int value__; // 0x0
	public const SDKIAP.SubscriptionPeriod None = 0;
	public const SDKIAP.SubscriptionPeriod Week_1 = 1;
	public const SDKIAP.SubscriptionPeriod Month_1 = 2;
	public const SDKIAP.SubscriptionPeriod Month_3 = 3;
	public const SDKIAP.SubscriptionPeriod Month_6 = 4;
	public const SDKIAP.SubscriptionPeriod Year_1 = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RebateOption // TypeDefIndex: 39627
{

	// Fields
	public long RebateId; // 0x10
	public int RebateAmount; // 0x18
	public int RemainingDays; // 0x1C
	public int TotalDays; // 0x20
	public bool CanPurchase; // 0x24
	public bool CanRedeem; // 0x25
	public bool Owned; // 0x26
	public string Name; // 0x28
	public string Description; // 0x30

	// Methods

	// RVA: 0x7346A18 Offset: 0x7346A18 VA: 0x7346A18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RebateRedeemResult // TypeDefIndex: 39628
{

	// Fields
	public long RebateId; // 0x10
	public int RebateAmount; // 0x18
	public int RemainingDays; // 0x1C

	// Methods

	// RVA: 0x7346A8C Offset: 0x7346A8C VA: 0x7346A8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public abstract class TransactionBase // TypeDefIndex: 39629
{

	// Fields
	public string ItemIdentifier; // 0x10
	public int VirtualCurrencyAmount; // 0x18
	public bool IsPromotion; // 0x1C

	// Methods

	// RVA: 0x7346A94 Offset: 0x7346A94 VA: 0x7346A94
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ScanIAPInventoryResult : SDKIAP.TransactionBase // TypeDefIndex: 39630
{

	// Fields
	public int ConsumeResult; // 0x20
	public string Error; // 0x28

	// Properties
	public bool Success { get; }

	// Methods

	// RVA: 0x7346A9C Offset: 0x7346A9C VA: 0x7346A9C
	public bool get_Success() { }

	// RVA: 0x7346B04 Offset: 0x7346B04 VA: 0x7346B04
	public SDKIAP.SkippedReason GetSkippedReason() { }

	// RVA: 0x7346B8C Offset: 0x7346B8C VA: 0x7346B8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ScanIAPInventoryResultWithPending // TypeDefIndex: 39631
{

	// Fields
	public SDKIAP.ScanIAPInventoryResult[] Results; // 0x10
	public SDKIAP.ScanIAPInventoryResult[] PendingResults; // 0x18

	// Methods

	// RVA: 0x7346B94 Offset: 0x7346B94 VA: 0x7346B94
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PendingTransaction // TypeDefIndex: 39632
{

	// Fields
	public string Id; // 0x10
	public string[] ProductIds; // 0x18
	public int ServerId; // 0x20
	public int RoleId; // 0x24

	// Methods

	// RVA: 0x7346B9C Offset: 0x7346B9C VA: 0x7346B9C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ObtainPendingTransactionsResult // TypeDefIndex: 39633
{

	// Fields
	public int Result; // 0x10
	public string ErrorMessage; // 0x18
	public SDKIAP.PendingTransaction[] Transactions; // 0x20

	// Methods

	// RVA: 0x7346BA4 Offset: 0x7346BA4 VA: 0x7346BA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class EventConfig // TypeDefIndex: 39634
{

	// Fields
	public double Price; // 0x10
	public long ItemId; // 0x18
	public long RebateId; // 0x20
	public string ExtraInfo; // 0x28

	// Methods

	// RVA: 0x7346BAC Offset: 0x7346BAC VA: 0x7346BAC
	public static SDKIAP.EventConfig _(SDKIAP_iOS.EventConfig eventConfig) { }

	// RVA: 0x7346C8C Offset: 0x7346C8C VA: 0x7346C8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Event // TypeDefIndex: 39635
{

	// Fields
	public long EventId; // 0x10
	public string Type; // 0x18
	public long StartTime; // 0x20
	public long EndTime; // 0x28
	public string Region; // 0x30
	public SDKIAP.EventConfig[] Configs; // 0x38

	// Methods

	// RVA: 0x7346C94 Offset: 0x7346C94 VA: 0x7346C94
	public static SDKIAP.Event _(SDKIAP_iOS.Event e) { }

	// RVA: 0x7346E18 Offset: 0x7346E18 VA: 0x7346E18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class LoadEventConfigsResult // TypeDefIndex: 39636
{

	// Fields
	public int Flag; // 0x10
	public string Exception; // 0x18
	public SDKIAP.Event[] Events; // 0x20

	// Methods

	// RVA: 0x7346E20 Offset: 0x7346E20 VA: 0x7346E20
	public static SDKIAP.LoadEventConfigsResult _(SDKIAP_iOS.LoadEventConfigsRet result) { }

	// RVA: 0x7346FA4 Offset: 0x7346FA4 VA: 0x7346FA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class EventDatum // TypeDefIndex: 39638
{

	// Fields
	public const int STATUS_ELIGIBLE = 0;
	public const int STATUS_PENDING = 1;
	public const int STATUS_ILLEGIBLE = 2;
	public long EventId; // 0x10
	public string Type; // 0x18
	public long StartTime; // 0x20
	public long EndTime; // 0x28
	public long AvailableTimes; // 0x30
	public long TotalTimes; // 0x38
	public int Status; // 0x40
	public int[] ItemIds; // 0x48

	// Methods

	// RVA: 0x7346FAC Offset: 0x7346FAC VA: 0x7346FAC
	public static SDKIAP.EventDatum _(SDKIAP_iOS.EventSummary e) { }

	// RVA: 0x73471B8 Offset: 0x73471B8 VA: 0x73471B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39637
{

	// Fields
	public static readonly SDKIAP.EventDatum.<>c <>9; // 0x0
	public static Converter<uint, int> <>9__11_0; // 0x8

	// Methods

	// RVA: 0x73471C0 Offset: 0x73471C0 VA: 0x73471C0
	private static void .cctor() { }

	// RVA: 0x7347224 Offset: 0x7347224 VA: 0x7347224
	public void .ctor() { }

	// RVA: 0x734722C Offset: 0x734722C VA: 0x734722C
	internal int <_>b__11_0(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class LoadEventIAPResult // TypeDefIndex: 39639
{

	// Fields
	public int Flag; // 0x10
	public string Exception; // 0x18
	public SDKIAP.IAPItem[] Items; // 0x20
	public SDKIAP.EventDatum[] Data; // 0x28

	// Methods

	// RVA: 0x7347234 Offset: 0x7347234 VA: 0x7347234
	public static SDKIAP.LoadEventIAPResult _(SDKIAP_iOS.EventPaymentOptionsRet result) { }

	// RVA: 0x7347450 Offset: 0x7347450 VA: 0x7347450
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class LogCallback : MulticastDelegate // TypeDefIndex: 39640
{

	// Methods

	// RVA: 0x734750C Offset: 0x734750C VA: 0x734750C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x73475C0 Offset: 0x73475C0 VA: 0x73475C0 Slot: 13
	public virtual void Invoke(string log);

	// RVA: 0x73475D4 Offset: 0x73475D4 VA: 0x73475D4 Slot: 14
	public virtual IAsyncResult BeginInvoke(string log, AsyncCallback callback, object object);

	// RVA: 0x7347624 Offset: 0x7347624 VA: 0x7347624 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39641
{

	// Fields
	public static readonly SDKIAP.<>c <>9; // 0x0
	public static Converter<long, int> <>9__47_0; // 0x8
	public static Converter<long, int> <>9__50_0; // 0x10

	// Methods

	// RVA: 0x7347630 Offset: 0x7347630 VA: 0x7347630
	private static void .cctor() { }

	// RVA: 0x7347694 Offset: 0x7347694 VA: 0x7347694
	public void .ctor() { }

	// RVA: 0x734769C Offset: 0x734769C VA: 0x734769C
	internal int <GetRebateOptionsByRebateIds>b__47_0(long id) { }

	// RVA: 0x73476A4 Offset: 0x73476A4 VA: 0x73476A4
	internal int <LoadIAPItems>b__50_0(long rebateId) { }
}
