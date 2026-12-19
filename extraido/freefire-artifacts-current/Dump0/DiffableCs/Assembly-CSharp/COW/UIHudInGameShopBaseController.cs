// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudInGameShopBaseController : UIBaseController // TypeDefIndex: 21514
{

	// Fields
	protected UIHudInGameShopView m_View; // 0xB0
	protected int m_TokenCount; // 0xB8
	protected UITimeLabelHelper m_TimeHelper; // 0xC0
	private UIHudCSShopWeaponDetailController m_WeaponDetail; // 0xC8
	protected Dictionary<int, int> m_ShopTableIndexDic; // 0xD0
	private List<ResourceID> m_Rids; // 0xD8
	private int m_DetailTouchFrame; // 0xE0

	// Properties
	public bool PurchaseCountDownFinish { get; }

	// Methods

	// RVA: 0x35E7054 Offset: 0x35E7054 VA: 0x35E7054 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35F2234 Offset: 0x35F2234 VA: 0x35F2234 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x35F2B10 Offset: 0x35F2B10 VA: 0x35F2B10 Slot: 56
	protected virtual void RecordDefaultSkinInfo() { }

	// RVA: 0x35F2B64 Offset: 0x35F2B64 VA: 0x35F2B64
	private bool OnEscapeClick() { }

	// RVA: 0x35E7E90 Offset: 0x35E7E90 VA: 0x35E7E90 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x35F2BF8 Offset: 0x35F2BF8 VA: 0x35F2BF8 Slot: 57
	protected virtual void RefreshCoinBtnStyle() { }

	// RVA: 0x35EA5DC Offset: 0x35EA5DC VA: 0x35EA5DC Slot: 58
	protected virtual void OnInitSpecialUIElement() { }

	// RVA: 0x35E7A40 Offset: 0x35E7A40 VA: 0x35E7A40 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35E9154 Offset: 0x35E9154 VA: 0x35E9154
	public static void ShowBuyResult(JPFEEMCJEEO buyResult) { }

	// RVA: 0x35E8680 Offset: 0x35E8680 VA: 0x35E8680
	protected void SetToTop() { }

	// RVA: 0x35EA474 Offset: 0x35EA474 VA: 0x35EA474 Slot: 59
	protected virtual void OnTokenChanged(int data) { }

	// RVA: 0x35E7520 Offset: 0x35E7520 VA: 0x35E7520
	public void SetTokenType(UIHudInGameShopItemViewExt.CoinIconType coinType) { }

	// RVA: 0x35F2CBC Offset: 0x35F2CBC VA: 0x35F2CBC
	private void OnLongPress(UihudCsshopWeaponItemLongPressContext ctx) { }

	[IDTag(1)]
	// RVA: 0x35F2EAC Offset: 0x35F2EAC VA: 0x35F2EAC Slot: 60
	protected virtual void OnItemSelected(object[] data) { }

	[IDTag(0)]
	// RVA: 0x35EA7EC Offset: 0x35EA7EC VA: 0x35EA7EC Slot: 61
	protected virtual void OnItemSelected(UiHudIngameShopItemSelectedContext ctx) { }

	// RVA: 0x35EA68C Offset: 0x35EA68C VA: 0x35EA68C Slot: 62
	protected virtual void OnPurchaseBtnClick() { }

	// RVA: 0x35F2F10 Offset: 0x35F2F10 VA: 0x35F2F10 Slot: 63
	protected virtual void OnBuySameBtnClick() { }

	// RVA: 0x35EA734 Offset: 0x35EA734 VA: 0x35EA734 Slot: 64
	protected virtual void OnCloseBtnClick() { }

	// RVA: 0x35E71E4 Offset: 0x35E71E4 VA: 0x35E71E4
	protected void InitBRShopTableIndex() { }

	// RVA: 0x35F2F64 Offset: 0x35F2F64 VA: 0x35F2F64
	protected int GetBRShopIndex(int category) { }

	// RVA: 0x35F3030 Offset: 0x35F3030 VA: 0x35F3030
	protected int OnBRShopTableSort(Transform item1, Transform item2) { }

	// RVA: 0x35F3204 Offset: 0x35F3204 VA: 0x35F3204
	public void SetCountdownTime(float secs, float showRedSec = -1, EUITimeUpdateStyle style = 0) { }

	// RVA: 0x35F346C Offset: 0x35F346C VA: 0x35F346C Slot: 65
	protected virtual void OverrideCountDownColor() { }

	// RVA: 0x35F34C0 Offset: 0x35F34C0 VA: 0x35F34C0
	private void Update() { }

	// RVA: 0x35EC04C Offset: 0x35EC04C VA: 0x35EC04C
	protected void TryCache1pWeaponOnBuy(uint itemId) { }

	// RVA: 0x35F3664 Offset: 0x35F3664 VA: 0x35F3664 Slot: 66
	protected virtual void OnPurchaseTimeOut() { }

	// RVA: 0x35F36C0 Offset: 0x35F36C0 VA: 0x35F36C0
	public bool get_PurchaseCountDownFinish() { }

	// RVA: 0x35F3728 Offset: 0x35F3728 VA: 0x35F3728
	public void ManullyStopTimerTick() { }

	// RVA: 0x35F3790 Offset: 0x35F3790 VA: 0x35F3790 Slot: 37
	protected override void SetControllerCursorEvent(Action OnShow, Action OnHideOrDestory) { }

	// RVA: 0x35EA294 Offset: 0x35EA294 VA: 0x35EA294
	public void .ctor() { }

	// RVA: 0x35F3988 Offset: 0x35F3988 VA: 0x35F3988
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35F3990 Offset: 0x35F3990 VA: 0x35F3990
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x35F3998 Offset: 0x35F3998 VA: 0x35F3998
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x35F39A0 Offset: 0x35F39A0 VA: 0x35F39A0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21513
{

	// Fields
	public static readonly UIHudInGameShopBaseController.<>c <>9; // 0x0
	public static Action <>9__36_0; // 0x8
	public static Action <>9__36_1; // 0x10

	// Methods

	// RVA: 0x3610C88 Offset: 0x3610C88 VA: 0x3610C88
	private static void .cctor() { }

	// RVA: 0x3610CEC Offset: 0x3610CEC VA: 0x3610CEC
	public void .ctor() { }

	// RVA: 0x3610CF4 Offset: 0x3610CF4 VA: 0x3610CF4
	internal void <SetControllerCursorEvent>b__36_0() { }

	// RVA: 0x3610D4C Offset: 0x3610D4C VA: 0x3610D4C
	internal void <SetControllerCursorEvent>b__36_1() { }
}
