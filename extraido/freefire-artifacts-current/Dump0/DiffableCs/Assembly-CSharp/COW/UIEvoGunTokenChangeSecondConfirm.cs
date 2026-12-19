// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIEvoGunTokenChangeSecondConfirm : UIPopupWindowController, IEasyList // TypeDefIndex: 16674
{

	// Fields
	private UIEvoGunTokenChangeSecondConfirmView m_View; // 0xF0
	private List<uint> m_ListSkinID; // 0xF8
	private Action<List<uint>, bool> m_ConfirmButtonClickAction; // 0x100
	private Action<bool> m_CloseAction; // 0x108
	private bool m_IsConfirmed; // 0x110

	// Methods

	// RVA: 0x1EAB7DC Offset: 0x1EAB7DC VA: 0x1EAB7DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EAB888 Offset: 0x1EAB888 VA: 0x1EAB888 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EABAE8 Offset: 0x1EABAE8 VA: 0x1EABAE8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1EABB84 Offset: 0x1EABB84 VA: 0x1EABB84
	public void SetCloseCallback(Action<bool> closeAction) { }

	// RVA: 0x1EABBF4 Offset: 0x1EABBF4 VA: 0x1EABBF4
	public void SetData(List<BaseItemInfo> willChangedItem, List<uint> listSkinID, uint generalTokenId, Action<List<uint>, bool> confirmAction, uint generalTokenCount = 0) { }

	// RVA: 0x1EAC234 Offset: 0x1EAC234 VA: 0x1EAC234
	private void OnComfirmBtnClick() { }

	// RVA: 0x1EAC094 Offset: 0x1EAC094 VA: 0x1EAC094
	private uint CalculateItemCountFromBaseItemInfo(List<BaseItemInfo> listBaseItemInfo) { }

	// RVA: 0x1EAC2C4 Offset: 0x1EAC2C4 VA: 0x1EAC2C4 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1EAC3D8 Offset: 0x1EAC3D8 VA: 0x1EAC3D8 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1EAC448 Offset: 0x1EAC448 VA: 0x1EAC448
	public void .ctor() { }

	// RVA: 0x1EAC450 Offset: 0x1EAC450 VA: 0x1EAC450
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EAC458 Offset: 0x1EAC458 VA: 0x1EAC458
	public void <>iFixBaseProxy_OnUIClose() { }
}
