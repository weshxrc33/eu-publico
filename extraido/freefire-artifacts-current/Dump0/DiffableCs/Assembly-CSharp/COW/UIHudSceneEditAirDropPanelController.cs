// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSceneEditAirDropPanelController : UIPopupWindowController // TypeDefIndex: 21974
{

	// Fields
	private UIHudSceneEditAirDropPanelView m_View; // 0xF0
	private UIHudSceneEditShopChosenPanelController m_ShopChosenCtrl; // 0xF8
	private UIHudSceneEditNumInputWindowController m_NumInputCtrl; // 0x100
	private UIHudSceneEditAirDropItemController.EShopItemOp m_CurSelectedOp; // 0x108
	private int m_selectedMapIndex; // 0x10C
	private int m_selectedItemId; // 0x110
	private string m_BindAirDropID; // 0x118
	private Action m_CloseCallBack; // 0x120
	private BGNDAHADKLB m_ShopEditor; // 0x128

	// Methods

	// RVA: 0x38A54B4 Offset: 0x38A54B4 VA: 0x38A54B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x38A5560 Offset: 0x38A5560 VA: 0x38A5560 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38A5BF0 Offset: 0x38A5BF0 VA: 0x38A5BF0 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x38A5C50 Offset: 0x38A5C50 VA: 0x38A5C50
	private void OnCloseBtnClick() { }

	// RVA: 0x38A5CB4 Offset: 0x38A5CB4 VA: 0x38A5CB4
	private void OnCountBtnClick() { }

	// RVA: 0x38A63C8 Offset: 0x38A63C8 VA: 0x38A63C8
	public void SetShopData(string airDropEntityId, Action callBack) { }

	// RVA: 0x38A65E8 Offset: 0x38A65E8 VA: 0x38A65E8
	private void ShopItemChanged() { }

	// RVA: 0x38A6498 Offset: 0x38A6498 VA: 0x38A6498
	private void RefreshUI(object[] data) { }

	// RVA: 0x38A5E68 Offset: 0x38A5E68 VA: 0x38A5E68
	private int GetAirDropItemNum(int itemId, int mapIdx) { }

	// RVA: 0x38A6D04 Offset: 0x38A6D04 VA: 0x38A6D04
	private bool SetAirDropItemNum(int itemId, int mapIdx, int value) { }

	// RVA: 0x38A71D4 Offset: 0x38A71D4 VA: 0x38A71D4
	private void OnItemChosen(uint id, uint itemId) { }

	// RVA: 0x38A7840 Offset: 0x38A7840 VA: 0x38A7840
	private void OnDropItemRemove(int itemId, int mapIdx) { }

	// RVA: 0x38A7A4C Offset: 0x38A7A4C VA: 0x38A7A4C
	private void OnShopItemSelect(UiSceneeditAirdropItemSelectContext ctx) { }

	// RVA: 0x38A6788 Offset: 0x38A6788 VA: 0x38A6788
	private bool TryGetDropItems(out List<KeyValuePair<int, int>> dropItems) { }

	// RVA: 0x38A6F00 Offset: 0x38A6F00 VA: 0x38A6F00
	private void SetDropItems(List<KeyValuePair<int, int>> dropItems) { }

	// RVA: 0x38A7744 Offset: 0x38A7744 VA: 0x38A7744
	private bool ContainsDropItem(List<KeyValuePair<int, int>> dropItems, int itemID) { }

	// RVA: 0x38A6C08 Offset: 0x38A6C08 VA: 0x38A6C08
	private int FindDropItemIndex(List<KeyValuePair<int, int>> dropItems, int itemID) { }

	// RVA: 0x38A7D74 Offset: 0x38A7D74 VA: 0x38A7D74
	private bool TryConvertToInt(object value, out int result) { }

	// RVA: 0x38A7F0C Offset: 0x38A7F0C VA: 0x38A7F0C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x38A7FA4 Offset: 0x38A7FA4 VA: 0x38A7FA4
	public void .ctor() { }

	// RVA: 0x38A7FAC Offset: 0x38A7FAC VA: 0x38A7FAC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38A7FB4 Offset: 0x38A7FB4 VA: 0x38A7FB4
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x38A7FBC Offset: 0x38A7FBC VA: 0x38A7FBC
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21972
{

	// Fields
	public static readonly UIHudSceneEditAirDropPanelController.<>c <>9; // 0x0
	public static Comparison<KeyValuePair<int, int>> <>9__22_0; // 0x8

	// Methods

	// RVA: 0x38A7FC4 Offset: 0x38A7FC4 VA: 0x38A7FC4
	private static void .cctor() { }

	// RVA: 0x38A8028 Offset: 0x38A8028 VA: 0x38A8028
	public void .ctor() { }

	// RVA: 0x38A8030 Offset: 0x38A8030 VA: 0x38A8030
	internal int <TryGetDropItems>b__22_0(KeyValuePair<int, int> a, KeyValuePair<int, int> b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 21973
{

	// Fields
	public int Num; // 0x10
	public UIHudSceneEditAirDropPanelController <>4__this; // 0x18

	// Methods

	// RVA: 0x38A5E60 Offset: 0x38A5E60 VA: 0x38A5E60
	public void .ctor() { }

	// RVA: 0x38A8094 Offset: 0x38A8094 VA: 0x38A8094
	internal void <OnCountBtnClick>b__0(int u) { }
}
