// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudTakeTurnsShopGrandBaseController : UIBaseController // TypeDefIndex: 16687
{

	// Fields
	protected UIHudTakeTurnsShopView m_View; // 0xB0
	protected int m_TokenCount; // 0xB8
	private UITimeLabelHelper m_TimeHelper; // 0xC0

	// Properties
	public bool PurchaseCountDownFinish { get; }

	// Methods

	// RVA: 0x1EE5170 Offset: 0x1EE5170 VA: 0x1EE5170 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EE2B40 Offset: 0x1EE2B40 VA: 0x1EE2B40 Slot: 56
	protected virtual void RecordDefaultSkinInfo() { }

	// RVA: 0x1EE5860 Offset: 0x1EE5860 VA: 0x1EE5860
	private bool OnEscapeClick() { }

	// RVA: 0x1EE58FC Offset: 0x1EE58FC VA: 0x1EE58FC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1EE5A00 Offset: 0x1EE5A00 VA: 0x1EE5A00 Slot: 57
	protected virtual void OnInitSpecialUIElement() { }

	// RVA: 0x1EE5A5C Offset: 0x1EE5A5C VA: 0x1EE5A5C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1EE5CA4 Offset: 0x1EE5CA4 VA: 0x1EE5CA4 Slot: 58
	protected virtual void OnTokenChanged(int data) { }

	// RVA: 0x1EE5D48 Offset: 0x1EE5D48 VA: 0x1EE5D48
	public void SetTokenType(UIHudTakeTurnsShopItemViewExt.CoinIconType coinType) { }

	// RVA: 0x1EE5DD4 Offset: 0x1EE5DD4 VA: 0x1EE5DD4 Slot: 59
	protected virtual void OnItemSelected(object[] data) { }

	// RVA: 0x1EE5E38 Offset: 0x1EE5E38 VA: 0x1EE5E38 Slot: 60
	protected virtual void OnPurchaseBtnClick() { }

	// RVA: 0x1EE5E94 Offset: 0x1EE5E94 VA: 0x1EE5E94 Slot: 61
	protected virtual void OnBuySameBtnClick() { }

	// RVA: 0x1EE5EF0 Offset: 0x1EE5EF0 VA: 0x1EE5EF0 Slot: 62
	protected virtual void OnCloseBtnClick() { }

	// RVA: 0x1EE5F4C Offset: 0x1EE5F4C VA: 0x1EE5F4C
	public void SetCountdownTime(float secs) { }

	// RVA: 0x1EE6170 Offset: 0x1EE6170 VA: 0x1EE6170
	private void Update() { }

	// RVA: 0x1EE6230 Offset: 0x1EE6230 VA: 0x1EE6230 Slot: 63
	protected virtual void OnPurchaseTimeOut() { }

	// RVA: 0x1EE628C Offset: 0x1EE628C VA: 0x1EE628C
	public bool get_PurchaseCountDownFinish() { }

	// RVA: 0x1EE62F4 Offset: 0x1EE62F4 VA: 0x1EE62F4
	public void ManullyStopTimerTick() { }

	// RVA: 0x1EE635C Offset: 0x1EE635C VA: 0x1EE635C Slot: 37
	protected override void SetControllerCursorEvent(Action OnShow, Action OnHideOrDestory) { }

	// RVA: 0x1EE6554 Offset: 0x1EE6554 VA: 0x1EE6554
	public void .ctor() { }

	// RVA: 0x1EE65DC Offset: 0x1EE65DC VA: 0x1EE65DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EE65E4 Offset: 0x1EE65E4 VA: 0x1EE65E4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1EE65EC Offset: 0x1EE65EC VA: 0x1EE65EC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16686
{

	// Fields
	public static readonly UIHudTakeTurnsShopGrandBaseController.<>c <>9; // 0x0
	public static Action <>9__21_0; // 0x8
	public static Action <>9__21_1; // 0x10

	// Methods

	// RVA: 0x1EE65F4 Offset: 0x1EE65F4 VA: 0x1EE65F4
	private static void .cctor() { }

	// RVA: 0x1EE6658 Offset: 0x1EE6658 VA: 0x1EE6658
	public void .ctor() { }

	// RVA: 0x1EE6660 Offset: 0x1EE6660 VA: 0x1EE6660
	internal void <SetControllerCursorEvent>b__21_0() { }

	// RVA: 0x1EE66B8 Offset: 0x1EE66B8 VA: 0x1EE66B8
	internal void <SetControllerCursorEvent>b__21_1() { }
}
