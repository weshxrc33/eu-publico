// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLuckyWheel : UIBaseModel // TypeDefIndex: 26496
{

	// Fields
	public const int LUCKYWHEEL_ALL_COUNT = 8;
	public const string LUCKYWHEELFIRSTENTERKET = "LuckyWheelFirstEnterKey_{0}_{1}";
	public static uint PropID_LuckyWheel_DrawDiscount; // 0x0
	public static uint PropID_LuckyWheel_GetInfo; // 0x4
	public static uint PropID_LuckyWheel_GetDesc; // 0x8
	public static uint PropID_LuckyWheel_BuyItem; // 0xC
	public static uint PropID_LuckyWheel_RefreshRewardPool; // 0x10
	public bool NoNeedConfirmRefreshRewardPool; // 0x1C
	[CompilerGenerated]
	private uint <TotalWeight>k__BackingField; // 0x20
	public UIModelLuckyWheel.LuckyWheelShareInfo ShareInfo; // 0x28
	[CompilerGenerated]
	private uint <CurrentLuckyWheelID>k__BackingField; // 0x30
	private CSLuckyWheelInfo m_CSLuckyWheelInfo; // 0x38
	private CSLuckyWheelDesc m_CSLuckyWheelDesc; // 0x40
	[CompilerGenerated]
	private bool <HasResolvedLuckyWheelDesc>k__BackingField; // 0x48
	private bool m_CurrFullyOwned; // 0x49
	private Dictionary<uint, CSLuckyWheelShopItemDesc> m_ItemIDToShopItemDescDict; // 0x50
	private Dictionary<uint, bool> m_ShopItemIDToPurchasedStatusDict; // 0x58
	private bool m_HasGotItemStatus; // 0x60
	private bool m_IsItemStatusRequestPending; // 0x61
	private bool m_IsLobbyEntranceShowed; // 0x62
	private bool m_IsLobbySpecialEntranceShowed; // 0x63

	// Properties
	public uint TotalWeight { get; set; }
	public uint CurrentLuckyWheelID { get; set; }
	public bool HasResolvedLuckyWheelDesc { get; set; }
	public bool IsCurrFullyOwned { get; }
	public bool IsLobbyEntranceShowed { get; set; }
	public bool IsLobbySpecialEntranceShowed { get; set; }
	public bool IsEntranceShowed { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4A42420 Offset: 0x4A42420 VA: 0x4A42420
	public uint get_TotalWeight() { }

	[CompilerGenerated]
	// RVA: 0x4A42428 Offset: 0x4A42428 VA: 0x4A42428
	private void set_TotalWeight(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4A42430 Offset: 0x4A42430 VA: 0x4A42430
	public uint get_CurrentLuckyWheelID() { }

	[CompilerGenerated]
	// RVA: 0x4A42438 Offset: 0x4A42438 VA: 0x4A42438
	private void set_CurrentLuckyWheelID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4A42440 Offset: 0x4A42440 VA: 0x4A42440
	public bool get_HasResolvedLuckyWheelDesc() { }

	[CompilerGenerated]
	// RVA: 0x4A42448 Offset: 0x4A42448 VA: 0x4A42448
	private void set_HasResolvedLuckyWheelDesc(bool value) { }

	// RVA: 0x4A42450 Offset: 0x4A42450 VA: 0x4A42450
	public bool get_IsCurrFullyOwned() { }

	// RVA: 0x4A424B0 Offset: 0x4A424B0 VA: 0x4A424B0
	public bool get_IsLobbyEntranceShowed() { }

	// RVA: 0x4A42510 Offset: 0x4A42510 VA: 0x4A42510
	public void set_IsLobbyEntranceShowed(bool value) { }

	// RVA: 0x4A42578 Offset: 0x4A42578 VA: 0x4A42578
	public bool get_IsLobbySpecialEntranceShowed() { }

	// RVA: 0x4A425D8 Offset: 0x4A425D8 VA: 0x4A425D8
	public void set_IsLobbySpecialEntranceShowed(bool value) { }

	// RVA: 0x4A42640 Offset: 0x4A42640 VA: 0x4A42640
	public bool get_IsEntranceShowed() { }

	// RVA: 0x4A426C0 Offset: 0x4A426C0 VA: 0x4A426C0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4A42720 Offset: 0x4A42720 VA: 0x4A42720 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4A42790 Offset: 0x4A42790 VA: 0x4A42790 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4A428B8 Offset: 0x4A428B8 VA: 0x4A428B8
	public long GetStartTime() { }

	// RVA: 0x4A42930 Offset: 0x4A42930 VA: 0x4A42930
	public long GetEndTime() { }

	// RVA: 0x4A429A8 Offset: 0x4A429A8 VA: 0x4A429A8
	public bool HasLuckyWheelActivity() { }

	// RVA: 0x4A42A68 Offset: 0x4A42A68 VA: 0x4A42A68
	public UIModelLuckyWheel.DiscountType GetCurrentDiscountType() { }

	// RVA: 0x4A42D78 Offset: 0x4A42D78 VA: 0x4A42D78
	private int SortDiscountDesc(CSLuckyWheelDiscountDesc a, CSLuckyWheelDiscountDesc b) { }

	// RVA: 0x4A42E04 Offset: 0x4A42E04 VA: 0x4A42E04
	private int SortDiscountDescByRule(CSLuckyWheelDiscountDesc a, CSLuckyWheelDiscountDesc b) { }

	// RVA: 0x4A42F3C Offset: 0x4A42F3C VA: 0x4A42F3C
	private int SortRewardPoolDesc(CSLuckyWheelShopItemDesc a, CSLuckyWheelShopItemDesc b) { }

	// RVA: 0x4A42FC8 Offset: 0x4A42FC8 VA: 0x4A42FC8
	private int ComparRewardItem(CSLuckyWheelShopItemDesc a, CSLuckyWheelShopItemDesc b) { }

	// RVA: 0x4A43414 Offset: 0x4A43414 VA: 0x4A43414
	public uint GetCurrentDiscountValue() { }

	// RVA: 0x4A436DC Offset: 0x4A436DC VA: 0x4A436DC
	public List<CSLuckyWheelShopItemDesc> GetCurrentRewardPoolList() { }

	// RVA: 0x4A43B34 Offset: 0x4A43B34 VA: 0x4A43B34
	public uint GetCurrentRefreshRemainCount() { }

	// RVA: 0x4A43BAC Offset: 0x4A43BAC VA: 0x4A43BAC
	public uint GetCurrentRefreshPrice() { }

	// RVA: 0x4A43C34 Offset: 0x4A43C34 VA: 0x4A43C34
	public bool HasFreeRefreshTime() { }

	// RVA: 0x4A43CB4 Offset: 0x4A43CB4 VA: 0x4A43CB4
	public uint GetTotalFreeRefreshCount() { }

	// RVA: 0x4A43D2C Offset: 0x4A43D2C VA: 0x4A43D2C
	public List<CSLuckyWheelShopItemDesc> GetLuckyWhellRewardItems() { }

	// RVA: 0x4A43E7C Offset: 0x4A43E7C VA: 0x4A43E7C
	public UIModelLuckyWheel.WheelItemState GetWheelItemStateByID(uint id) { }

	// RVA: 0x4A43FF0 Offset: 0x4A43FF0 VA: 0x4A43FF0
	public List<CSLuckyWheelDiscountDesc> GetWheelItemDescList() { }

	// RVA: 0x4A44068 Offset: 0x4A44068 VA: 0x4A44068
	public List<CSLuckyWheelDiscountDesc> GetSortedWheelItemDescList() { }

	// RVA: 0x4A441BC Offset: 0x4A441BC VA: 0x4A441BC
	public CSLuckyWheelShopItemDesc GetRewardPoolItemByID(uint id) { }

	// RVA: 0x4A44300 Offset: 0x4A44300 VA: 0x4A44300
	public void RequestLuckyWheelDesc(LoadingType loadingType = 0, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A445EC Offset: 0x4A445EC VA: 0x4A445EC
	public void RequestLuckyWheelInfo(uint httpOption = 0, HttpManager.Priority priority = 0) { }

	// RVA: 0x4A44800 Offset: 0x4A44800 VA: 0x4A44800
	public void RequestLuckyWheelItemStatus(uint httpOption = 0, HttpManager.Priority priority = 0) { }

	// RVA: 0x4A44AEC Offset: 0x4A44AEC VA: 0x4A44AEC
	public void RequestLuckyWheelDrawDiscount(HttpManager.Priority priority = 0) { }

	// RVA: 0x4A44CE0 Offset: 0x4A44CE0 VA: 0x4A44CE0
	public void RequestLuckyWheelBuyItem(uint id) { }

	// RVA: 0x4A45190 Offset: 0x4A45190 VA: 0x4A45190
	public void RequestRefreshRewardPool(HttpManager.Priority priority = 0) { }

	// RVA: 0x4A432C4 Offset: 0x4A432C4 VA: 0x4A432C4
	public bool CheckHasBuyedItemByID(uint id) { }

	// RVA: 0x4A4538C Offset: 0x4A4538C VA: 0x4A4538C
	private void TryApplyCurrFullyOwnedOnLoginOpen() { }

	// RVA: 0x4A456FC Offset: 0x4A456FC VA: 0x4A456FC
	public int GetUsedDiscountCount() { }

	// RVA: 0x4A458A0 Offset: 0x4A458A0 VA: 0x4A458A0
	public bool IsLastDiscount() { }

	// RVA: 0x4A45A58 Offset: 0x4A45A58 VA: 0x4A45A58
	public bool IsLastDraw() { }

	// RVA: 0x4A45C10 Offset: 0x4A45C10 VA: 0x4A45C10
	public bool IsProperbilityOpen() { }

	// RVA: 0x4A45C7C Offset: 0x4A45C7C VA: 0x4A45C7C
	public bool HasFinishedLuckyWheel() { }

	// RVA: 0x4A45E74 Offset: 0x4A45E74 VA: 0x4A45E74
	public bool HasOwnedAllLuckyWheelItems() { }

	// RVA: 0x4A455D4 Offset: 0x4A455D4 VA: 0x4A455D4
	private void ApplyCurrFullyOwnedBonus(bool currFullyOwned) { }

	// RVA: 0x4A460D0 Offset: 0x4A460D0 VA: 0x4A460D0
	public uint GetCurrentDiscountID() { }

	// RVA: 0x4A463A0 Offset: 0x4A463A0 VA: 0x4A463A0
	public bool CheckCanRefresh() { }

	// RVA: 0x4A467A8 Offset: 0x4A467A8 VA: 0x4A467A8
	public bool CheckIsItemInLuckyWheel(uint itemId) { }

	// RVA: 0x4A4686C Offset: 0x4A4686C VA: 0x4A4686C
	public bool CheckIsItemTimeEqual(uint itemId, uint deltaTime) { }

	// RVA: 0x4A4695C Offset: 0x4A4695C VA: 0x4A4695C
	public bool CheckIsItemPurchasable(uint itemId) { }

	// RVA: 0x4A46AAC Offset: 0x4A46AAC VA: 0x4A46AAC
	public void .ctor() { }

	// RVA: 0x4A46B8C Offset: 0x4A46B8C VA: 0x4A46B8C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4A46BE8 Offset: 0x4A46BE8 VA: 0x4A46BE8
	private void <RequestLuckyWheelInfo>b__68_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A46E68 Offset: 0x4A46E68 VA: 0x4A46E68
	private void <RequestLuckyWheelItemStatus>b__69_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A470E0 Offset: 0x4A470E0 VA: 0x4A470E0
	private void <RequestLuckyWheelDrawDiscount>b__70_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A47204 Offset: 0x4A47204 VA: 0x4A47204
	private void <RequestRefreshRewardPool>b__72_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4A47344 Offset: 0x4A47344 VA: 0x4A47344
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4A4734C Offset: 0x4A4734C VA: 0x4A4734C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum WheelItemState // TypeDefIndex: 26479
{

	// Fields
	public int value__; // 0x0
	public const UIModelLuckyWheel.WheelItemState None = 0;
	public const UIModelLuckyWheel.WheelItemState Drawed = 1;
	public const UIModelLuckyWheel.WheelItemState DrawedAndUsed = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RefreshCoinType // TypeDefIndex: 26480
{

	// Fields
	public int value__; // 0x0
	public const UIModelLuckyWheel.RefreshCoinType Diamond = 1;
	public const UIModelLuckyWheel.RefreshCoinType Gold = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DiscountType // TypeDefIndex: 26481
{

	// Fields
	public int value__; // 0x0
	public const UIModelLuckyWheel.DiscountType None = 0;
	public const UIModelLuckyWheel.DiscountType Discount = 1;
	public const UIModelLuckyWheel.DiscountType Price = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LuckyWheelCDNBgType // TypeDefIndex: 26482
{

	// Fields
	public int value__; // 0x0
	public const UIModelLuckyWheel.LuckyWheelCDNBgType bg01 = 1;
	public const UIModelLuckyWheel.LuckyWheelCDNBgType bg02 = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LuckyWheelShareInfo // TypeDefIndex: 26483
{

	// Fields
	public bool NeedShowShareUI; // 0x10
	public uint Price; // 0x14
	public uint OriginalPrice; // 0x18

	// Methods

	// RVA: 0x4A47354 Offset: 0x4A47354 VA: 0x4A47354
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26484
{

	// Fields
	public static readonly UIModelLuckyWheel.<>c <>9; // 0x0
	public static Converter<ExchangedAward, CommonRewardItemInfo> <>9__71_2; // 0x8

	// Methods

	// RVA: 0x4A4735C Offset: 0x4A4735C VA: 0x4A4735C
	private static void .cctor() { }

	// RVA: 0x4A473C0 Offset: 0x4A473C0 VA: 0x4A473C0
	public void .ctor() { }

	// RVA: 0x4A473C8 Offset: 0x4A473C8 VA: 0x4A473C8
	internal CommonRewardItemInfo <RequestLuckyWheelBuyItem>b__71_2(ExchangedAward item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 26485
{

	// Fields
	public CSLuckyWheelDiscountInfo item; // 0x10

	// Methods

	// RVA: 0x4A42D30 Offset: 0x4A42D30 VA: 0x4A42D30
	public void .ctor() { }

	// RVA: 0x4A473D4 Offset: 0x4A473D4 VA: 0x4A473D4
	internal bool <GetCurrentDiscountType>b__0(CSLuckyWheelDiscountDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 26486
{

	// Fields
	public CSLuckyWheelDiscountInfo item; // 0x10

	// Methods

	// RVA: 0x4A436D4 Offset: 0x4A436D4 VA: 0x4A436D4
	public void .ctor() { }

	// RVA: 0x4A47404 Offset: 0x4A47404 VA: 0x4A47404
	internal bool <GetCurrentDiscountValue>b__0(CSLuckyWheelDiscountDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass57_0 // TypeDefIndex: 26487
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4A43B2C Offset: 0x4A43B2C VA: 0x4A43B2C
	public void .ctor() { }

	// RVA: 0x4A47434 Offset: 0x4A47434 VA: 0x4A47434
	internal bool <GetCurrentRewardPoolList>b__0(CSLuckyWheelShopItemDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass63_0 // TypeDefIndex: 26488
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4A43FE8 Offset: 0x4A43FE8 VA: 0x4A43FE8
	public void .ctor() { }

	// RVA: 0x4A47458 Offset: 0x4A47458 VA: 0x4A47458
	internal bool <GetWheelItemStateByID>b__0(CSLuckyWheelDiscountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 26489
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4A442F8 Offset: 0x4A442F8 VA: 0x4A442F8
	public void .ctor() { }

	// RVA: 0x4A4747C Offset: 0x4A4747C VA: 0x4A4747C
	internal bool <GetRewardPoolItemByID>b__0(CSLuckyWheelShopItemDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 26490
{

	// Fields
	public UIModelLuckyWheel <>4__this; // 0x10
	public HttpManager.Priority priority; // 0x18

	// Methods

	// RVA: 0x4A445E4 Offset: 0x4A445E4 VA: 0x4A445E4
	public void .ctor() { }

	// RVA: 0x4A474A0 Offset: 0x4A474A0 VA: 0x4A474A0
	internal void <RequestLuckyWheelDesc>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 26491
{

	// Fields
	public UIModelLuckyWheel <>4__this; // 0x10
	public uint id; // 0x18
	public bool needShare; // 0x1C
	public CSLuckyWheelDiscountDesc discount; // 0x20

	// Methods

	// RVA: 0x4A45180 Offset: 0x4A45180 VA: 0x4A45180
	public void .ctor() { }

	// RVA: 0x4A47964 Offset: 0x4A47964 VA: 0x4A47964
	internal void <RequestLuckyWheelBuyItem>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_1 // TypeDefIndex: 26492
{

	// Fields
	public CSLuckyWheelDiscountInfo item; // 0x10

	// Methods

	// RVA: 0x4A45188 Offset: 0x4A45188 VA: 0x4A45188
	public void .ctor() { }

	// RVA: 0x4A47F2C Offset: 0x4A47F2C VA: 0x4A47F2C
	internal bool <RequestLuckyWheelBuyItem>b__1(CSLuckyWheelDiscountDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass73_0 // TypeDefIndex: 26493
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4A45384 Offset: 0x4A45384 VA: 0x4A45384
	public void .ctor() { }

	// RVA: 0x4A47F5C Offset: 0x4A47F5C VA: 0x4A47F5C
	internal bool <CheckHasBuyedItemByID>b__0(CSLuckyWheelShopItemInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass74_0 // TypeDefIndex: 26494
{

	// Fields
	public uint shopItemId; // 0x10

	// Methods

	// RVA: 0x4A455CC Offset: 0x4A455CC VA: 0x4A455CC
	public void .ctor() { }

	// RVA: 0x4A47F80 Offset: 0x4A47F80 VA: 0x4A47F80
	internal bool <TryApplyCurrFullyOwnedOnLoginOpen>b__0(CSLuckyWheelShopItemDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 26495
{

	// Fields
	public CSLuckyWheelDiscountInfo item; // 0x10

	// Methods

	// RVA: 0x4A46398 Offset: 0x4A46398 VA: 0x4A46398
	public void .ctor() { }

	// RVA: 0x4A47FA4 Offset: 0x4A47FA4 VA: 0x4A47FA4
	internal bool <GetCurrentDiscountID>b__0(CSLuckyWheelDiscountDesc x) { }
}
