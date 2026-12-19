// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopLimitedBuyBtnController : UIDrawShopBuyBtnBaseController // TypeDefIndex: 16515
{

	// Fields
	private DrawShopLimitedPoolSettingDesc m_SettingDesc; // 0x128
	private int m_NextTurn; // 0x130
	private const int MAX_TURN_COUNT = 8;
	private DrawShopPoolItemData m_SelectedItemData; // 0x138

	// Methods

	// RVA: 0x1DF7AF0 Offset: 0x1DF7AF0 VA: 0x1DF7AF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DF7B9C Offset: 0x1DF7B9C VA: 0x1DF7B9C Slot: 58
	protected override void InitViewSetting() { }

	// RVA: 0x1DF7C30 Offset: 0x1DF7C30 VA: 0x1DF7C30 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1DF7D60 Offset: 0x1DF7D60 VA: 0x1DF7D60 Slot: 71
	protected override void UpdateMultiBuyLabel() { }

	// RVA: 0x1DF7E24 Offset: 0x1DF7E24 VA: 0x1DF7E24 Slot: 62
	protected override UIModelDrawShop.EDrawShopBuyBtnState CalcBuyBtnState(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1DF7E94 Offset: 0x1DF7E94 VA: 0x1DF7E94
	private bool CheckDiscountAvailable() { }

	// RVA: 0x1DF7F84 Offset: 0x1DF7F84 VA: 0x1DF7F84
	public void RefreshBtnStateWithTurn(uint chestId, DrawShopLimitedPoolSettingDesc settingDesc, int nextTurn) { }

	// RVA: 0x1DF801C Offset: 0x1DF801C VA: 0x1DF801C Slot: 76
	protected override void ApplyMultiBtnSkin() { }

	// RVA: 0x1DF8290 Offset: 0x1DF8290 VA: 0x1DF8290
	public void SetSelectedItemData(DrawShopPoolItemData selectedItemData) { }

	// RVA: 0x1DF82F8 Offset: 0x1DF82F8 VA: 0x1DF82F8
	public void SetBuyButtonEnabled(bool enabled) { }

	// RVA: 0x1DF8660 Offset: 0x1DF8660 VA: 0x1DF8660 Slot: 61
	public override void OnMultiBuy(bool isRepurchase) { }

	// RVA: 0x1DF8B08 Offset: 0x1DF8B08 VA: 0x1DF8B08
	private void DoMultiBuy(bool isRepurchase) { }

	// RVA: 0x1DF9010 Offset: 0x1DF9010 VA: 0x1DF9010
	private bool WillConsumePrimeGems(uint currencyType, uint price) { }

	// RVA: 0x1DF90A8 Offset: 0x1DF90A8 VA: 0x1DF90A8
	private void ExecutePurchase(bool isRepurchase) { }

	// RVA: 0x1DF9110 Offset: 0x1DF9110 VA: 0x1DF9110
	protected void PurchaseLimitedPoolItem() { }

	// RVA: 0x1DF9190 Offset: 0x1DF9190 VA: 0x1DF9190 Slot: 72
	protected override void ShowMultiNormalBuyUI(UIModelDrawShop.DrawShopUniversalData universalData) { }

	// RVA: 0x1DF94CC Offset: 0x1DF94CC VA: 0x1DF94CC Slot: 74
	protected override void ShowMultiDiscountBuyUI(UIModelDrawShop.DrawShopUniversalData universalData) { }

	// RVA: 0x1DF9B74 Offset: 0x1DF9B74 VA: 0x1DF9B74
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1DF9B84 Offset: 0x1DF9B84 VA: 0x1DF9B84
	private void <ApplyMultiBtnSkin>b__11_0() { }

	// RVA: 0x1DF9BF0 Offset: 0x1DF9BF0 VA: 0x1DF9BF0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1DF9BF8 Offset: 0x1DF9BF8 VA: 0x1DF9BF8
	public void <>iFixBaseProxy_UpdateMultiBuyLabel() { }

	// RVA: 0x1DF9C00 Offset: 0x1DF9C00 VA: 0x1DF9C00
	public UIModelDrawShop.EDrawShopBuyBtnState <>iFixBaseProxy_CalcBuyBtnState(UIModelDrawShop.EDrawShopDrawType P0) { }

	// RVA: 0x1DF9C08 Offset: 0x1DF9C08 VA: 0x1DF9C08
	public void <>iFixBaseProxy_ApplyMultiBtnSkin() { }

	// RVA: 0x1DF9C10 Offset: 0x1DF9C10 VA: 0x1DF9C10
	public void <>iFixBaseProxy_OnMultiBuy(bool P0) { }

	// RVA: 0x1DF9C18 Offset: 0x1DF9C18 VA: 0x1DF9C18
	public void <>iFixBaseProxy_ShowMultiNormalBuyUI(UIModelDrawShop.DrawShopUniversalData P0) { }

	// RVA: 0x1DF9C20 Offset: 0x1DF9C20 VA: 0x1DF9C20
	public void <>iFixBaseProxy_ShowMultiDiscountBuyUI(UIModelDrawShop.DrawShopUniversalData P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 16513
{

	// Fields
	public UIDrawShopLimitedBuyBtnController <>4__this; // 0x10
	public bool isRepurchase; // 0x18

	// Methods

	// RVA: 0x1DF8918 Offset: 0x1DF8918 VA: 0x1DF8918
	public void .ctor() { }

	// RVA: 0x1DF9C28 Offset: 0x1DF9C28 VA: 0x1DF9C28
	internal void <OnMultiBuy>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 16514
{

	// Fields
	public UIDrawShopLimitedBuyBtnController <>4__this; // 0x10
	public bool isRepurchase; // 0x18

	// Methods

	// RVA: 0x1DF9008 Offset: 0x1DF9008 VA: 0x1DF9008
	public void .ctor() { }

	// RVA: 0x1DF9C48 Offset: 0x1DF9C48 VA: 0x1DF9C48
	internal void <DoMultiBuy>b__0() { }
}
