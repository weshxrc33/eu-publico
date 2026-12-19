// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIGachaBuyBtnController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20547
{

	// Fields
	private const string JackpotOwnedConfirmButtonTextKey = "T_55_ZT_GACHA_CONFIRM_SPIN";
	protected UIGachaBuyBtnBaseView m_View; // 0xB0
	protected UIModelGacha m_ModelGacha; // 0xB8
	protected UIModelInventory m_ModelInventory; // 0xC0
	protected UIModelPrime m_ModelPrime; // 0xC8
	protected const string DIAMOND_CURRENCY_ICON = "UI_Icon_bigdiamond";
	protected const string HACKER_STORE_DIAMOND_CURRENCY_ICON = "FF_UI_HackerStore_Diamond";
	protected uint m_CurrentGachaID; // 0xD0
	protected bool m_OnEnterPurchase; // 0xD4
	private Vector3 m_OriginalOneBtnPos; // 0xD8
	private Vector3 m_OriginalTenBtnPos; // 0xE4
	private Vector3 m_OriginalOneDiscountTagPos; // 0xF0
	private Vector3 m_OriginalTenDiscountTagPos; // 0xFC
	private GameObject m_OneBuyBtnVFX; // 0x108
	private GameObject m_TenBuyBtnVFX; // 0x110
	private bool m_IsBtnVFXSuppressed; // 0x118
	private readonly List<UIGachaBuyBtnPopMenuItemController> m_PopItems; // 0x120
	private bool m_PopOpen; // 0x128
	private UINetworkTexture m_PopMenuBackgroundCDN; // 0x130
	private int m_PopMenuBackgroundRequestVersion; // 0x138
	[CompilerGenerated]
	private bool <IgnoreChangeSkin>k__BackingField; // 0x13C

	// Properties
	public bool IgnoreChangeSkin { get; set; }
	protected bool CanChangeSkin { get; }
	protected virtual bool UseLotteryTenBuyBg { get; }
	protected virtual bool UseSharedPopMenu { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x31029DC Offset: 0x31029DC VA: 0x31029DC
	public bool get_IgnoreChangeSkin() { }

	[CompilerGenerated]
	// RVA: 0x31029E4 Offset: 0x31029E4 VA: 0x31029E4
	public void set_IgnoreChangeSkin(bool value) { }

	// RVA: 0x31029EC Offset: 0x31029EC VA: 0x31029EC
	protected bool get_CanChangeSkin() { }

	//  Slot: 58
	protected abstract void InitBuyBtnBaseView();

	// RVA: 0x3102A74 Offset: 0x3102A74 VA: 0x3102A74 Slot: 59
	protected virtual bool get_UseLotteryTenBuyBg() { }

	// RVA: 0x3102AC8 Offset: 0x3102AC8 VA: 0x3102AC8 Slot: 60
	protected virtual string GetLotteryTenBuyBgSpriteName(bool multiDraw) { }

	// RVA: 0x3102B88 Offset: 0x3102B88 VA: 0x3102B88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x310357C Offset: 0x310357C VA: 0x310357C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3103608 Offset: 0x3103608 VA: 0x3103608 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x310389C Offset: 0x310389C VA: 0x310389C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3103AAC Offset: 0x3103AAC VA: 0x3103AAC
	private void OnDisable() { }

	// RVA: 0x3103420 Offset: 0x3103420 VA: 0x3103420
	private void CacheOriginalUIInfo() { }

	// RVA: 0x3103F58 Offset: 0x3103F58 VA: 0x3103F58
	public void OnSingleBuy(bool isRepurchase) { }

	// RVA: 0x31043EC Offset: 0x31043EC VA: 0x31043EC
	private void DoSingleBuy(bool isRepurchase) { }

	// RVA: 0x310475C Offset: 0x310475C VA: 0x310475C
	public void OnMultiBuy(bool isRepurchase) { }

	// RVA: 0x31048C4 Offset: 0x31048C4 VA: 0x31048C4
	private void DoMultiBuy(bool isRepurchase) { }

	// RVA: 0x3104C34 Offset: 0x3104C34 VA: 0x3104C34 Slot: 61
	protected virtual bool TryShowGuestFreeDrawBind(UIModelGacha.GachaDrawType type) { }

	// RVA: 0x3104DAC Offset: 0x3104DAC VA: 0x3104DAC Slot: 62
	protected virtual bool CheckPurchaseCurrencyEnough(uint chestID, UIModelGacha.GachaDrawType type, UIGachaBuyBtnController.BuyBtnState buyBtnState) { }

	// RVA: 0x3104E3C Offset: 0x3104E3C VA: 0x3104E3C Slot: 63
	protected virtual uint GetPurchaseNeedGemsNumber(uint chestID, UIModelGacha.GachaDrawType type, UIGachaBuyBtnController.BuyBtnState buyBtnState) { }

	// RVA: 0x31040C0 Offset: 0x31040C0 VA: 0x31040C0
	private bool ShouldConfirmJackpotOwned(bool isRepurchase) { }

	// RVA: 0x3104154 Offset: 0x3104154 VA: 0x3104154
	private void ShowJackpotOwnedConfirmWnd(Action onConfirm) { }

	// RVA: 0x3104ECC Offset: 0x3104ECC VA: 0x3104ECC
	protected void OnOneBuyClick() { }

	// RVA: 0x3105138 Offset: 0x3105138 VA: 0x3105138
	protected void OnTenBuyClick() { }

	// RVA: 0x31053A4 Offset: 0x31053A4 VA: 0x31053A4
	protected void OnSwitchClick() { }

	// RVA: 0x3105A70 Offset: 0x3105A70 VA: 0x3105A70 Slot: 64
	protected virtual UIGachaBuyBtnController.BuyBtnState CalOneBuyBtnState(uint chestID) { }

	// RVA: 0x3105ADC Offset: 0x3105ADC VA: 0x3105ADC Slot: 65
	protected virtual UIGachaBuyBtnController.BuyBtnState CalTenBuyBtnState(uint chestID) { }

	// RVA: 0x3105B48 Offset: 0x3105B48 VA: 0x3105B48 Slot: 66
	protected virtual bool get_UseSharedPopMenu() { }

	// RVA: 0x3105BA0 Offset: 0x3105BA0 VA: 0x3105BA0 Slot: 67
	protected virtual void OnPopMenuBtnClick() { }

	// RVA: 0x3103D5C Offset: 0x3103D5C VA: 0x3103D5C
	protected void RefreshPopMenuArrow(bool isOpen) { }

	// RVA: 0x3105E28 Offset: 0x3105E28 VA: 0x3105E28
	protected void RefreshPopMenuBtn() { }

	// RVA: 0x3106144 Offset: 0x3106144 VA: 0x3106144
	private void SetPopMenuBtnBg() { }

	// RVA: 0x3105C34 Offset: 0x3105C34 VA: 0x3105C34
	private void OpenPopMenu() { }

	// RVA: 0x310394C Offset: 0x310394C VA: 0x310394C
	private void ClosePopMenu() { }

	// RVA: 0x310667C Offset: 0x310667C VA: 0x310667C Slot: 68
	protected virtual void ClearPopItems() { }

	// RVA: 0x3106808 Offset: 0x3106808 VA: 0x3106808
	private void OnPopListClickMaskClick() { }

	// RVA: 0x3106878 Offset: 0x3106878 VA: 0x3106878 Slot: 69
	protected virtual void BuildPopItems() { }

	// RVA: 0x31070DC Offset: 0x31070DC VA: 0x31070DC Slot: 70
	protected virtual UIGachaBuyBtnPopMenuItemController CreatePopMenuItem() { }

	// RVA: 0x31071B8 Offset: 0x31071B8 VA: 0x31071B8 Slot: 71
	protected virtual void RefreshPopMenuGridBG(int itemCount) { }

	// RVA: 0x310645C Offset: 0x310645C VA: 0x310645C
	private void RefreshPopMenuPanelBackground() { }

	// RVA: 0x3103C94 Offset: 0x3103C94 VA: 0x3103C94
	private void ResetPopMenuPanelBackground() { }

	// RVA: 0x3103234 Offset: 0x3103234 VA: 0x3103234
	internal static UINetworkTexture FindPopMenuBackgroundCDN(GameObject background) { }

	// RVA: 0x3107A88 Offset: 0x3107A88 VA: 0x3107A88
	internal static void ResetPopMenuBackground(UIWidget background, UINetworkTexture cdn) { }

	// RVA: 0x31074B0 Offset: 0x31074B0 VA: 0x31074B0
	internal static void SyncPopMenuBackground(UIWidget background, UINetworkTexture cdn) { }

	// RVA: 0x310780C Offset: 0x310780C VA: 0x310780C
	internal static void LoadPopMenuBackground(UIWidget background, UINetworkTexture cdn, AdvertDesc skin, Func<bool> isCurrentRequest) { }

	// RVA: 0x3107C18 Offset: 0x3107C18 VA: 0x3107C18
	protected void OnPopItemClick(int level) { }

	// RVA: 0x3107DD4 Offset: 0x3107DD4 VA: 0x3107DD4
	private uint GetMultiDrawCountAt(int level) { }

	// RVA: 0x310660C Offset: 0x310660C VA: 0x310660C
	private uint GetCurrentChestSubID() { }

	// RVA: 0x3107EE4 Offset: 0x3107EE4 VA: 0x3107EE4 Slot: 72
	protected virtual void LogPopMenuOpen(uint chestID, uint chestSubID) { }

	// RVA: 0x310809C Offset: 0x310809C VA: 0x310809C Slot: 73
	protected virtual void LogPopMenuItemClick(uint chestID, uint chestSubID, int level, uint drawCount) { }

	// RVA: 0x31082A0 Offset: 0x31082A0 VA: 0x31082A0
	private void RefreshOneBuyBtn(UIGachaBuyBtnController.BuyBtnState oneState, uint chestID) { }

	// RVA: 0x310949C Offset: 0x310949C VA: 0x310949C
	protected void SetOneBuyBtnBg() { }

	// RVA: 0x310969C Offset: 0x310969C VA: 0x310969C
	private void SetOneBuyDiscountTagBg() { }

	// RVA: 0x3109874 Offset: 0x3109874 VA: 0x3109874
	protected void SetOneBuyBtnPos() { }

	// RVA: 0x31099B0 Offset: 0x31099B0 VA: 0x31099B0
	private void SetOneDiscountTagPos() { }

	// RVA: 0x3109FA4 Offset: 0x3109FA4 VA: 0x3109FA4
	private void ResetOneDiscountTagAnim() { }

	// RVA: 0x3109AEC Offset: 0x3109AEC VA: 0x3109AEC
	private void SetOneDiscountTagAnim() { }

	// RVA: 0x3109C7C Offset: 0x3109C7C VA: 0x3109C7C
	private void SetOneBuyBtnVFX() { }

	// RVA: 0x3105510 Offset: 0x3105510 VA: 0x3105510
	private void RefreshTenBuyBtn(UIGachaBuyBtnController.BuyBtnState tenState, uint chestID) { }

	// RVA: 0x310A250 Offset: 0x310A250 VA: 0x310A250
	private void SetTenBuyBtnBg() { }

	// RVA: 0x310A534 Offset: 0x310A534 VA: 0x310A534
	private void SetTenBuyDiscountTagBg() { }

	// RVA: 0x310A70C Offset: 0x310A70C VA: 0x310A70C
	private void SetTenBuyBtnPos() { }

	// RVA: 0x310A848 Offset: 0x310A848 VA: 0x310A848
	private void SetTenDiscountTagPos() { }

	// RVA: 0x310AD30 Offset: 0x310AD30 VA: 0x310AD30
	private void ResetTenDiscountTagAnim() { }

	// RVA: 0x310A984 Offset: 0x310A984 VA: 0x310A984
	private void SetTenDiscountTagAnim() { }

	// RVA: 0x310AB14 Offset: 0x310AB14 VA: 0x310AB14
	private void SetTenBuyBtnVFX() { }

	// RVA: 0x310AE94 Offset: 0x310AE94 VA: 0x310AE94
	private void RefreshSwitchBtn(uint chestID) { }

	// RVA: 0x310AFB0 Offset: 0x310AFB0 VA: 0x310AFB0
	private void SetSwitchBtnBg() { }

	// RVA: 0x31088F8 Offset: 0x31088F8 VA: 0x31088F8
	private void ResetBuyBtnStats(UIModelGacha.GachaDrawType type) { }

	// RVA: 0x310B188 Offset: 0x310B188 VA: 0x310B188
	private void DestroyOneBtnVFX() { }

	// RVA: 0x310B288 Offset: 0x310B288 VA: 0x310B288
	private void DestroyTenBtnVFX() { }

	// RVA: 0x3108F3C Offset: 0x3108F3C VA: 0x3108F3C
	private void ShowBuyViaLimitFreeUI() { }

	// RVA: 0x310A108 Offset: 0x310A108 VA: 0x310A108
	private void ShowBuyViaMixedUI(GachaDesc desc) { }

	// RVA: 0x3108FB4 Offset: 0x3108FB4 VA: 0x3108FB4
	private void ShowBuyViaCouponUI(GachaDesc desc, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x310926C Offset: 0x310926C VA: 0x310926C
	private void ShowBuyViaCurrencyUI(GachaDesc desc, UIModelGacha.GachaDrawType type, uint chestID) { }

	// RVA: 0x310B388 Offset: 0x310B388 VA: 0x310B388 Slot: 74
	protected virtual void ShowNormalPurchaseUI(GachaDesc desc, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x310B7F8 Offset: 0x310B7F8 VA: 0x310B7F8 Slot: 75
	protected virtual Color GetLimitLabelColor(uint chestID) { }

	// RVA: 0x310B884 Offset: 0x310B884 VA: 0x310B884 Slot: 76
	protected virtual void ShowLimitPurchaseUI(GachaDesc desc, UIModelGacha.GachaDrawType type, uint chestID) { }

	// RVA: 0x310C7B0 Offset: 0x310C7B0 VA: 0x310C7B0 Slot: 77
	protected virtual void ShowDiscountPurchaseUI(GachaDesc desc, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x310D060 Offset: 0x310D060 VA: 0x310D060 Slot: 78
	protected virtual void ShowNormalMixedUI(GachaDesc desc) { }

	// RVA: 0x310D2C8 Offset: 0x310D2C8 VA: 0x310D2C8 Slot: 79
	protected virtual void ShowDiscountMixedUI(GachaDesc desc) { }

	// RVA: 0x31084A8 Offset: 0x31084A8 VA: 0x31084A8
	private void UpdateFreeCDLabel(UIGachaBuyBtnController.BuyBtnState oneState, uint chestID) { }

	// RVA: 0x310D6BC Offset: 0x310D6BC VA: 0x310D6BC Slot: 80
	protected virtual void SetOneLimitPercentLabel(uint chestID) { }

	// RVA: 0x310D75C Offset: 0x310D75C VA: 0x310D75C
	public void SetBuyBtnExitPurchaseState() { }

	// RVA: 0x310D7B4 Offset: 0x310D7B4 VA: 0x310D7B4
	public void SetBtnVFXSuppressed(bool suppressed) { }

	// RVA: 0x3109E98 Offset: 0x3109E98 VA: 0x3109E98
	private void ApplyBtnVFXSuppression() { }

	// RVA: 0x310D854 Offset: 0x310D854 VA: 0x310D854
	private static void SetVFXNodeHidden(Transform node) { }

	// RVA: 0x310D930 Offset: 0x310D930 VA: 0x310D930
	public bool GetBuyBtnPurchaseState() { }

	// RVA: 0x31036FC Offset: 0x31036FC VA: 0x31036FC
	public void RefreshBtnState(uint chestID) { }

	// RVA: 0x310D990 Offset: 0x310D990 VA: 0x310D990 Slot: 81
	protected virtual void OnRefreshBuyBtn() { }

	// RVA: 0x310D9E4 Offset: 0x310D9E4 VA: 0x310D9E4 Slot: 82
	protected virtual void RefreshPrimeGemsCurrencyIcon() { }

	// RVA: 0x310DB74 Offset: 0x310DB74 VA: 0x310DB74
	protected bool HasUsablePrimeGems() { }

	// RVA: 0x310DDEC Offset: 0x310DDEC VA: 0x310DDEC
	protected int GetUsablePrimeGems() { }

	// RVA: 0x310DE58 Offset: 0x310DE58 VA: 0x310DE58
	protected bool IsPrimeGemsEnough(uint gemPrice) { }

	// RVA: 0x310DF00 Offset: 0x310DF00 VA: 0x310DF00 Slot: 83
	protected virtual uint GetGemPrice(UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x310DF70 Offset: 0x310DF70 VA: 0x310DF70 Slot: 84
	protected virtual uint GetNormalMixedGemPrice() { }

	// RVA: 0x310E018 Offset: 0x310E018 VA: 0x310E018 Slot: 85
	protected virtual uint GetDiscountMixedGemPrice() { }

	// RVA: 0x310E0C8 Offset: 0x310E0C8 VA: 0x310E0C8
	protected bool WillConsumePrimeGems(uint chestID, UIGachaBuyBtnController.BuyBtnState state) { }

	// RVA: 0x310DC20 Offset: 0x310DC20 VA: 0x310DC20
	protected void RefreshPrimeGemsIcon(UISprite icon, uint gemPrice) { }

	// RVA: 0x310E1A4 Offset: 0x310E1A4 VA: 0x310E1A4 Slot: 86
	public virtual void PurchaseSingle(uint chestID, UIModelGacha.GachaDrawType type, bool isRepurchase = false) { }

	// RVA: 0x310E404 Offset: 0x310E404 VA: 0x310E404 Slot: 87
	public virtual void PurchaseMulti(uint chestID, UIModelGacha.GachaDrawType type, bool isRepurchase = false) { }

	// RVA: 0x3104CCC Offset: 0x3104CCC VA: 0x3104CCC
	protected UIGachaBuyBtnController.BuyBtnState GetBuyBtnStateByType(UIModelGacha.GachaDrawType type, uint chestID) { }

	// RVA: 0x310E6F4 Offset: 0x310E6F4 VA: 0x310E6F4
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x310E7AC Offset: 0x310E7AC VA: 0x310E7AC
	private void <SetPopMenuBtnBg>b__56_0() { }

	[CompilerGenerated]
	// RVA: 0x310E868 Offset: 0x310E868 VA: 0x310E868
	private void <SetOneBuyBtnBg>b__76_0() { }

	[CompilerGenerated]
	// RVA: 0x310E8A0 Offset: 0x310E8A0 VA: 0x310E8A0
	private void <SetOneBuyDiscountTagBg>b__77_0() { }

	[CompilerGenerated]
	// RVA: 0x310E8D8 Offset: 0x310E8D8 VA: 0x310E8D8
	private void <SetTenBuyBtnBg>b__84_0() { }

	[CompilerGenerated]
	// RVA: 0x310E910 Offset: 0x310E910 VA: 0x310E910
	private void <SetTenBuyDiscountTagBg>b__85_0() { }

	[CompilerGenerated]
	// RVA: 0x310E948 Offset: 0x310E948 VA: 0x310E948
	private void <SetSwitchBtnBg>b__92_0() { }

	// RVA: 0x310E980 Offset: 0x310E980 VA: 0x310E980
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x310E988 Offset: 0x310E988 VA: 0x310E988
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BuyBtnState // TypeDefIndex: 20540
{

	// Fields
	public int value__; // 0x0
	public const UIGachaBuyBtnController.BuyBtnState STATE_NONE = 0;
	public const UIGachaBuyBtnController.BuyBtnState STATE_BUY_VIA_LIMITFREE = 1;
	public const UIGachaBuyBtnController.BuyBtnState STATE_BUY_VIA_COUPON = 2;
	public const UIGachaBuyBtnController.BuyBtnState STATE_BUY_VIA_CURRENCY = 3;
	public const UIGachaBuyBtnController.BuyBtnState STATE_BUY_VIA_MIXED = 4;
	public const UIGachaBuyBtnController.BuyBtnState STATE_BUY_VIA_CURRENCY_FREE = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20541
{

	// Fields
	public static readonly UIGachaBuyBtnController.<>c <>9; // 0x0
	public static Comparison<KeyValuePair<int, uint>> <>9__61_0; // 0x8
	public static Action <>9__106_0; // 0x10

	// Methods

	// RVA: 0x313B88C Offset: 0x313B88C VA: 0x313B88C
	private static void .cctor() { }

	// RVA: 0x313B8F0 Offset: 0x313B8F0 VA: 0x313B8F0
	public void .ctor() { }

	// RVA: 0x313B8F8 Offset: 0x313B8F8 VA: 0x313B8F8
	internal int <BuildPopItems>b__61_0(KeyValuePair<int, uint> a, KeyValuePair<int, uint> b) { }

	// RVA: 0x313B960 Offset: 0x313B960 VA: 0x313B960
	internal void <UpdateFreeCDLabel>b__106_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_0 // TypeDefIndex: 20542
{

	// Fields
	public UIGachaBuyBtnController <>4__this; // 0x10
	public uint chestID; // 0x18

	// Methods

	// RVA: 0x313B9F8 Offset: 0x313B9F8 VA: 0x313B9F8
	public void .ctor() { }

	// RVA: 0x313BA00 Offset: 0x313BA00 VA: 0x313BA00
	internal void <UpdateFreeCDLabel>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 20543
{

	// Fields
	public UIGachaBuyBtnController <>4__this; // 0x10
	public bool isRepurchase; // 0x18

	// Methods

	// RVA: 0x313BAC8 Offset: 0x313BAC8 VA: 0x313BAC8
	public void .ctor() { }

	// RVA: 0x313BAD0 Offset: 0x313BAD0 VA: 0x313BAD0
	internal void <OnSingleBuy>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 20544
{

	// Fields
	public UIGachaBuyBtnController <>4__this; // 0x10
	public bool isRepurchase; // 0x18

	// Methods

	// RVA: 0x313BAF4 Offset: 0x313BAF4 VA: 0x313BAF4
	public void .ctor() { }

	// RVA: 0x313BAFC Offset: 0x313BAFC VA: 0x313BAFC
	internal void <OnMultiBuy>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 20545
{

	// Fields
	public UIGachaBuyBtnController <>4__this; // 0x10
	public int requestVersion; // 0x18

	// Methods

	// RVA: 0x313BB20 Offset: 0x313BB20 VA: 0x313BB20
	public void .ctor() { }

	// RVA: 0x313BB28 Offset: 0x313BB28 VA: 0x313BB28
	internal bool <RefreshPopMenuPanelBackground>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 20546
{

	// Fields
	public Func<bool> isCurrentRequest; // 0x10
	public UIWidget background; // 0x18
	public UINetworkTexture cdn; // 0x20

	// Methods

	// RVA: 0x313BC0C Offset: 0x313BC0C VA: 0x313BC0C
	public void .ctor() { }

	// RVA: 0x313BC14 Offset: 0x313BC14 VA: 0x313BC14
	internal void <LoadPopMenuBackground>b__0() { }
}
