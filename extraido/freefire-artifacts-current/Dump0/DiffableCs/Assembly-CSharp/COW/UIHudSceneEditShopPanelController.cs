// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSceneEditShopPanelController : UIPopupWindowController // TypeDefIndex: 21986
{

	// Fields
	private UIHudSceneEditShopPanelView m_View; // 0xF0
	private UIHudSceneEditShopChosenPanelController m_ShopChosenCtrl; // 0xF8
	private UIHudSceneEditNumInputWindowController m_NumInputCtrl; // 0x100
	private List<UIHudSceneEditShopShelfController> m_CachedShelfCtrls; // 0x108
	private UIHudSceneEditShopShelfAddController m_ShelfAddCtrl; // 0x110
	private BGNDAHADKLB m_ShopEditor; // 0x118
	private string m_BindShopID; // 0x120
	private UIHudSceneEditShopItemController.EShopItemOp m_CurSelectedOp; // 0x128
	private Dictionary<string, bool> m_ShelfShowHidState; // 0x130
	private Action m_CloseCallBack; // 0x138
	private string m_PrevText; // 0x140

	// Methods

	// RVA: 0x38B32C8 Offset: 0x38B32C8 VA: 0x38B32C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x38B3374 Offset: 0x38B3374 VA: 0x38B3374 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38B3BB4 Offset: 0x38B3BB4 VA: 0x38B3BB4 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x38B3C14 Offset: 0x38B3C14 VA: 0x38B3C14
	private void OnCloseBtnClick() { }

	// RVA: 0x38B3C78 Offset: 0x38B3C78 VA: 0x38B3C78
	private void OnPriceBtnClick() { }

	// RVA: 0x38B3E60 Offset: 0x38B3E60 VA: 0x38B3E60
	private void OnTotalLimitBtnClick() { }

	// RVA: 0x38B405C Offset: 0x38B405C VA: 0x38B405C
	private void OnTotalLimitToggle(UIToggleButton selectButton) { }

	// RVA: 0x38B4310 Offset: 0x38B4310 VA: 0x38B4310
	public void SetShopData(BGNDAHADKLB editor, string data, Action callBack) { }

	// RVA: 0x38B4AFC Offset: 0x38B4AFC VA: 0x38B4AFC
	private void ShopItemChanged() { }

	// RVA: 0x38B45E0 Offset: 0x38B45E0 VA: 0x38B45E0
	private void RefreshUI() { }

	// RVA: 0x38B4D50 Offset: 0x38B4D50 VA: 0x38B4D50
	private void OnShelfShowHide(string shelfID, bool show) { }

	// RVA: 0x38B4E20 Offset: 0x38B4E20 VA: 0x38B4E20
	private void OnItemChosen(uint itemIndex, uint id1) { }

	// RVA: 0x38B5090 Offset: 0x38B5090 VA: 0x38B5090
	private void OnShopItemSelect(int op) { }

	// RVA: 0x38B572C Offset: 0x38B572C VA: 0x38B572C
	private void OnCreateNewShelfClick() { }

	// RVA: 0x38B5920 Offset: 0x38B5920 VA: 0x38B5920
	private void OnRenameBtnClick() { }

	// RVA: 0x38B5994 Offset: 0x38B5994 VA: 0x38B5994
	private void OnGetFocus() { }

	// RVA: 0x38B5A14 Offset: 0x38B5A14 VA: 0x38B5A14
	private void OnLostFocus() { }

	// RVA: 0x38B5C20 Offset: 0x38B5C20 VA: 0x38B5C20 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x38B5CB8 Offset: 0x38B5CB8 VA: 0x38B5CB8
	public void .ctor() { }

	// RVA: 0x38B5D98 Offset: 0x38B5D98 VA: 0x38B5D98
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38B5DA0 Offset: 0x38B5DA0 VA: 0x38B5DA0
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x38B5DA8 Offset: 0x38B5DA8 VA: 0x38B5DA8
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 21984
{

	// Fields
	public UIHudSceneEditShopPanelController <>4__this; // 0x10
	public ENLGBBAAOEC item; // 0x18
	public int price; // 0x20

	// Methods

	// RVA: 0x38B3E58 Offset: 0x38B3E58 VA: 0x38B3E58
	public void .ctor() { }

	// RVA: 0x38B5DB0 Offset: 0x38B5DB0 VA: 0x38B5DB0
	internal void <OnPriceBtnClick>b__0(int u) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 21985
{

	// Fields
	public UIHudSceneEditShopPanelController <>4__this; // 0x10
	public ENLGBBAAOEC item; // 0x18
	public int totalLimit; // 0x20

	// Methods

	// RVA: 0x38B4054 Offset: 0x38B4054 VA: 0x38B4054
	public void .ctor() { }

	// RVA: 0x38B5E6C Offset: 0x38B5E6C VA: 0x38B5E6C
	internal void <OnTotalLimitBtnClick>b__0(int u) { }
}
