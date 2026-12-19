// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public static class SDKIAP_iOS // TypeDefIndex: 39666
{

	// Fields
	public static string Locale; // 0x0
	public static string ProductPrefix; // 0x8
	public static string EligibilityRegion; // 0x10
	public static string EligibilityIpCountry; // 0x18
	public static int TopupLimit; // 0x20
	private static readonly SDKIAP_iOS.StorefrontCallback _StorefrontCallback; // 0x28
	private static readonly LongSeqPool<Action<SDKIAP_iOS.Storefront>> _StorefrontCallbacks; // 0x30

	// Methods

	// RVA: 0x73411D4 Offset: 0x73411D4 VA: 0x73411D4
	public static void RestoreFailureDistributeGoods(int serverId, int roleId) { }

	// RVA: 0x73432C8 Offset: 0x73432C8 VA: 0x73432C8
	public static bool IsSupportIAP() { }

	// RVA: 0x73478A0 Offset: 0x73478A0 VA: 0x73478A0
	public static void GetCurrentStorefront(Action<SDKIAP_iOS.Storefront> callback) { }

	[MonoPInvokeCallback]
	// RVA: 0x7347704 Offset: 0x7347704 VA: 0x7347704
	private static void OnStorefrontCallback(long callId, IntPtr jsonPointer) { }

	// RVA: 0x7342E58 Offset: 0x7342E58 VA: 0x7342E58
	public static void SetPaymentTestChannel(bool enabled) { }

	[IDTag(0)]
	// RVA: 0x7341558 Offset: 0x7341558 VA: 0x7341558
	public static void GetRebateOptions(int serverId, int roleId) { }

	[IDTag(1)]
	// RVA: 0x734190C Offset: 0x734190C VA: 0x734190C
	public static void GetRebateOptions(int serverId, int roleId, int[] rebateIds) { }

	// RVA: 0x7347A70 Offset: 0x7347A70 VA: 0x7347A70
	internal static void OnRebateOptionsNotify(string getRebateOptionsRet) { }

	// RVA: 0x7343A88 Offset: 0x7343A88 VA: 0x7343A88
	public static void Redeem(int rebateId, int serverId, int roleId) { }

	// RVA: 0x7347D3C Offset: 0x7347D3C VA: 0x7347D3C
	internal static void OnRedeemNotify(string redeemRet) { }

	// RVA: 0x7348004 Offset: 0x7348004 VA: 0x7348004
	internal static void OnRebatePurchaseNotify(string rebatePurchaseRet) { }

	[IDTag(0)]
	// RVA: 0x7341EF0 Offset: 0x7341EF0 VA: 0x7341EF0
	public static void LoadPaymentOptions(int serverId, int roleId, string locale, string productPrefix) { }

	[IDTag(1)]
	// RVA: 0x73423F0 Offset: 0x73423F0 VA: 0x73423F0
	public static void LoadPaymentOptions(int serverId, int roleId, string locale, string productPrefix, int[] itemIds, int[] rebateIds) { }

	// RVA: 0x73482D4 Offset: 0x73482D4 VA: 0x73482D4
	public static void OnLoadPaymentOptionsInfoNotify(string paymentOptionsInfo) { }

	// RVA: 0x7348650 Offset: 0x7348650 VA: 0x7348650
	public static void ApplyLocalizedPaymentItemInfo(SDKIAP_iOS.PaymentOptionItem item, Dictionary<string, SDKIAP_iOS.PaymentItem> localizedDictionary) { }

	// RVA: 0x7348910 Offset: 0x7348910 VA: 0x7348910
	public static void OnIAPPayFinish(string iapRequestInfo) { }

	// RVA: 0x7348AD8 Offset: 0x7348AD8 VA: 0x7348AD8
	public static void OnIAPPayFail(string iapRequestInfo) { }

	// RVA: 0x73491CC Offset: 0x73491CC VA: 0x73491CC
	public static void OnDistributeGoodsFinish(string iapRequestInfo) { }

	// RVA: 0x7349394 Offset: 0x7349394 VA: 0x7349394
	public static void OnDistributeGoodsFailure(string iapRequestInfo) { }

	// RVA: 0x734955C Offset: 0x734955C VA: 0x734955C
	public static void OnNetworkError(string iapRequestInfo) { }

	// RVA: 0x7343538 Offset: 0x7343538 VA: 0x7343538
	public static void Pay(string productId, int serverId, int roleId, int quantity, int itemId) { }

	// RVA: 0x7343FB8 Offset: 0x7343FB8 VA: 0x7343FB8
	public static void LoadEventConfigs(string region, bool activeOnly) { }

	// RVA: 0x73497F8 Offset: 0x73497F8 VA: 0x73497F8
	internal static void OnLoadEventConfigs(string eventsRet) { }

	// RVA: 0x7344224 Offset: 0x7344224 VA: 0x7344224
	public static void LoadEventPaymentOptions(string region, int serverId, int roleId, string productPrefix) { }

	// RVA: 0x7349A34 Offset: 0x7349A34 VA: 0x7349A34
	internal static void OnLoadEventPaymentOptionsNotify(string eventPaymentOptionsRet) { }

	// RVA: 0x73445FC Offset: 0x73445FC VA: 0x73445FC
	public static void EventPay(string region, string productId, int serverId, int roleId, int quantity) { }

	// RVA: 0x7349C88 Offset: 0x7349C88 VA: 0x7349C88
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Storefront // TypeDefIndex: 39643
{

	// Fields
	public string countryCode; // 0x10
	public string id; // 0x18
	public SDKIAP_iOS.StorefrontCurrency currency; // 0x20

	// Methods

	// RVA: 0x7349EE0 Offset: 0x7349EE0 VA: 0x7349EE0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class StorefrontCurrency // TypeDefIndex: 39644
{

	// Fields
	public string identifier; // 0x10
	public bool isISOCurrency; // 0x18

	// Methods

	// RVA: 0x7349EE8 Offset: 0x7349EE8 VA: 0x7349EE8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class IAPPayRequestInfo // TypeDefIndex: 39646
{

	// Fields
	public int flag; // 0x10
	public string productID; // 0x18
	public string transactionID; // 0x20
	public int pointAmount; // 0x28
	public int roleID; // 0x2C
	public int serverID; // 0x30
	public int quantity; // 0x34
	public string varItem; // 0x38
	public Dictionary<string, string> info; // 0x40

	// Methods

	// RVA: 0x73491C4 Offset: 0x73491C4 VA: 0x73491C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class InfoKeys // TypeDefIndex: 39645
{

	// Fields
	public const string ELIGIBILITY_REASON = "eligibility_reason";
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Subscription // TypeDefIndex: 39647
{

	// Fields
	public uint last_payment_time; // 0x10
	public uint period; // 0x14
	public int status; // 0x18

	// Methods

	// RVA: 0x7349EF0 Offset: 0x7349EF0 VA: 0x7349EF0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PaymentOptionItem // TypeDefIndex: 39648
{

	// Fields
	public int item_id; // 0x10
	public bool promo; // 0x14
	public int app_point_amount; // 0x18
	public int promo_amount; // 0x1C
	public float currency_amount; // 0x20
	public string price; // 0x28
	public string currency; // 0x30
	public int rebate_card_id; // 0x38
	public SDKIAP_iOS.Subscription subscription; // 0x40

	// Methods

	// RVA: 0x7349EF8 Offset: 0x7349EF8 VA: 0x7349EF8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PaymentOptionsInfo // TypeDefIndex: 39649
{

	// Fields
	public int flag; // 0x10
	public SDKIAP_iOS.PaymentOptionItem[] items; // 0x18

	// Methods

	// RVA: 0x7349F00 Offset: 0x7349F00 VA: 0x7349F00
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PaymentItem // TypeDefIndex: 39650
{

	// Fields
	public string product_id; // 0x10
	public float currency_amount; // 0x18
	public string currency_symbol; // 0x20
	public string currency_code; // 0x28

	// Methods

	// RVA: 0x7349F08 Offset: 0x7349F08 VA: 0x7349F08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PaymentItemInfo // TypeDefIndex: 39651
{

	// Fields
	public int error; // 0x10
	public SDKIAP_iOS.PaymentItem[] items; // 0x18

	// Methods

	// RVA: 0x7349F10 Offset: 0x7349F10 VA: 0x7349F10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RebateOptionItem // TypeDefIndex: 39652
{

	// Fields
	public string name; // 0x10
	public string description; // 0x18
	public int rebateId; // 0x20
	public int rebateAmount; // 0x24
	public int remainingDays; // 0x28
	public int rebateDays; // 0x2C
	public bool validToPurchase; // 0x30
	public bool validToRedeem; // 0x31
	public bool owned; // 0x32

	// Methods

	// RVA: 0x7349F18 Offset: 0x7349F18 VA: 0x7349F18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RebateOptionsRet // TypeDefIndex: 39653
{

	// Fields
	public int flag; // 0x10
	public SDKIAP_iOS.RebateOptionItem[] items; // 0x18

	// Methods

	// RVA: 0x7349F20 Offset: 0x7349F20 VA: 0x7349F20
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RedeemItem // TypeDefIndex: 39654
{

	// Fields
	public int rebateId; // 0x10
	public int appPoints; // 0x14
	public int remainingDays; // 0x18

	// Methods

	// RVA: 0x7349F28 Offset: 0x7349F28 VA: 0x7349F28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RedeemRet // TypeDefIndex: 39655
{

	// Fields
	public int flag; // 0x10
	public SDKIAP_iOS.RedeemItem[] redeemItems; // 0x18

	// Methods

	// RVA: 0x7349F30 Offset: 0x7349F30 VA: 0x7349F30
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RebatePurchaseRet // TypeDefIndex: 39656
{

	// Fields
	public int flag; // 0x10
	public int rebateId; // 0x14
	public int remainingDays; // 0x18

	// Methods

	// RVA: 0x7349F38 Offset: 0x7349F38 VA: 0x7349F38
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class EventConfig // TypeDefIndex: 39657
{

	// Fields
	public float price; // 0x10
	public uint item_id; // 0x14
	public uint rebate_id; // 0x18
	public string extra_info; // 0x20

	// Methods

	// RVA: 0x7349F40 Offset: 0x7349F40 VA: 0x7349F40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Event // TypeDefIndex: 39658
{

	// Fields
	public uint event_id; // 0x10
	public string type; // 0x18
	public uint start_time; // 0x20
	public uint end_time; // 0x24
	public string region; // 0x28
	public SDKIAP_iOS.EventConfig[] event_configs; // 0x30

	// Methods

	// RVA: 0x7349F48 Offset: 0x7349F48 VA: 0x7349F48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class LoadEventConfigsRet // TypeDefIndex: 39659
{

	// Fields
	public int flag; // 0x10
	public SDKIAP_iOS.Event[] events; // 0x18

	// Methods

	// RVA: 0x7349F50 Offset: 0x7349F50 VA: 0x7349F50
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class EventSummary // TypeDefIndex: 39660
{

	// Fields
	public uint event_id; // 0x10
	public uint start_time; // 0x14
	public uint end_time; // 0x18
	public uint[] item_ids; // 0x20
	public uint available_times; // 0x28
	public uint total_times; // 0x2C
	public uint status; // 0x30
	public string type; // 0x38

	// Methods

	// RVA: 0x7349F58 Offset: 0x7349F58 VA: 0x7349F58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class EventPaymentOptionsRet // TypeDefIndex: 39661
{

	// Fields
	public int flag; // 0x10
	public SDKIAP_iOS.EventSummary[] event_summaries; // 0x18
	public SDKIAP_iOS.PaymentOptionItem[] items; // 0x20

	// Methods

	// RVA: 0x7349F60 Offset: 0x7349F60 VA: 0x7349F60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class StorefrontCallback : MulticastDelegate // TypeDefIndex: 39662
{

	// Methods

	// RVA: 0x7349E3C Offset: 0x7349E3C VA: 0x7349E3C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7349FE8 Offset: 0x7349FE8 VA: 0x7349FE8 Slot: 13
	public virtual void Invoke(long callId, IntPtr json);

	// RVA: 0x7349FFC Offset: 0x7349FFC VA: 0x7349FFC Slot: 14
	public virtual IAsyncResult BeginInvoke(long callId, IntPtr json, AsyncCallback callback, object object);

	// RVA: 0x734A0DC Offset: 0x734A0DC VA: 0x734A0DC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class _ // TypeDefIndex: 39663
{

	// Methods

	// RVA: 0x7347880 Offset: 0x7347880 VA: 0x7347880
	public static extern void GarenaMSDK_IAPRestoreFailureDistributeGoods(int serverId, int roleId) { }

	// RVA: 0x7347884 Offset: 0x7347884 VA: 0x7347884
	public static extern bool GarenaMSDK_IsSupportIAP() { }

	// RVA: 0x7347988 Offset: 0x7347988 VA: 0x7347988
	public static extern void GarenaMSDK_IAPGetCurrentStorefront(long callId, SDKIAP_iOS.StorefrontCallback callback) { }

	// RVA: 0x73479BC Offset: 0x73479BC VA: 0x73479BC
	public static extern void GarenaMSDK_SetPaymentTestChannel(bool enabled) { }

	// RVA: 0x734A0E8 Offset: 0x734A0E8 VA: 0x734A0E8
	public static extern void GarenaMSDK_GetLocalizedPrice(string[] items, int count) { }

	// RVA: 0x73479C0 Offset: 0x73479C0 VA: 0x73479C0
	public static extern void GarenaMSDK_GetRebateOptions(int serverId, int roleId, string locale) { }

	// RVA: 0x7347A08 Offset: 0x7347A08 VA: 0x7347A08
	public static extern void GarenaMSDK_GetRebateOptionsForRebateIds(int serverId, int roleId, string locale, int[] rebateIds, int rebateIdsCount) { }

	// RVA: 0x7347D38 Offset: 0x7347D38 VA: 0x7347D38
	public static extern void GarenaMSDK_Redeem(int rebateId, int serverId, int roleId) { }

	// RVA: 0x73481CC Offset: 0x73481CC VA: 0x73481CC
	public static extern void GarenaMSDK_LoadPaymentOptions(int serverId, int roleId, string locale, string productPrefix) { }

	// RVA: 0x7348230 Offset: 0x7348230 VA: 0x7348230
	public static extern void GarenaMSDK_LoadPaymentOptionsOnDemand(int serverId, int roleId, string locale, string productPrefix, int[] itemIds, int itemIdsCount, int[] rebateIds, int rebateIdsCount) { }

	// RVA: 0x7349724 Offset: 0x7349724 VA: 0x7349724
	public static extern void GarenaMSDK_Pay(string productId, int serverId, int roleId, int quantity, int topupLimit, string region, int itemId, string ipRegion) { }

	// RVA: 0x73497C8 Offset: 0x73497C8 VA: 0x73497C8
	public static extern void GarenaMSDK_LoadEventConfigs(string region, bool activeOnly) { }

	// RVA: 0x73499D4 Offset: 0x73499D4 VA: 0x73499D4
	public static extern void GarenaMSDK_LoadEventPaymentOptions(string region, int serverId, int roleId, string productPrefix) { }

	// RVA: 0x7349C10 Offset: 0x7349C10 VA: 0x7349C10
	public static extern void GarenaMSDK_EventPay(string region, string productId, int serverId, int roleId, int quantity, int topupLimit) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39664
{

	// Fields
	public static readonly SDKIAP_iOS.<>c <>9; // 0x0
	public static Converter<int, string> <>9__33_0; // 0x8
	public static Converter<SDKIAP_iOS.RebateOptionItem, SDKIAP.RebateOption> <>9__34_0; // 0x10
	public static Converter<SDKIAP_iOS.RedeemItem, SDKIAP.RebateRedeemResult> <>9__36_0; // 0x18
	public static Converter<int, string> <>9__39_0; // 0x20
	public static Converter<int, string> <>9__39_1; // 0x28

	// Methods

	// RVA: 0x734A198 Offset: 0x734A198 VA: 0x734A198
	private static void .cctor() { }

	// RVA: 0x734A1FC Offset: 0x734A1FC VA: 0x734A1FC
	public void .ctor() { }

	// RVA: 0x734A204 Offset: 0x734A204 VA: 0x734A204
	internal string <GetRebateOptions>b__33_0(int id) { }

	// RVA: 0x734A22C Offset: 0x734A22C VA: 0x734A22C
	internal SDKIAP.RebateOption <OnRebateOptionsNotify>b__34_0(SDKIAP_iOS.RebateOptionItem input) { }

	// RVA: 0x734A348 Offset: 0x734A348 VA: 0x734A348
	internal SDKIAP.RebateRedeemResult <OnRedeemNotify>b__36_0(SDKIAP_iOS.RedeemItem input) { }

	// RVA: 0x734A3D0 Offset: 0x734A3D0 VA: 0x734A3D0
	internal string <LoadPaymentOptions>b__39_0(int id) { }

	// RVA: 0x734A3F8 Offset: 0x734A3F8 VA: 0x734A3F8
	internal string <LoadPaymentOptions>b__39_1(int id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 39665
{

	// Fields
	public string json; // 0x10
	public long callId; // 0x18

	// Methods

	// RVA: 0x73479B4 Offset: 0x73479B4 VA: 0x73479B4
	public void .ctor() { }

	// RVA: 0x734A420 Offset: 0x734A420 VA: 0x734A420
	internal void <OnStorefrontCallback>b__0() { }
}
