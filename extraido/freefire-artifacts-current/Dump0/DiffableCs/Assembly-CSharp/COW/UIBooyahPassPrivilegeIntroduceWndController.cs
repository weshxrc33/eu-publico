// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBooyahPassPrivilegeIntroduceWndController : UIPopupWindowController // TypeDefIndex: 19887
{

	// Fields
	private UIBooyahPassPrivilegeIntroduceWndView m_View; // 0xF0
	private List<UIBooyahPassPrivilegeIntroduceItemController> m_ItemList; // 0xF8
	private UIModelBooyahPass m_ModelBooyahPass; // 0x100
	private CommonRewardWindowStyleBaseController m_StyleBaseCtrl; // 0x108
	private const string WINDOW_TITLE = "PrivilegeIntroduceWnd";

	// Methods

	// RVA: 0x2DEFE38 Offset: 0x2DEFE38 VA: 0x2DEFE38
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DEFEE4 Offset: 0x2DEFEE4 VA: 0x2DEFEE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DF0284 Offset: 0x2DF0284 VA: 0x2DF0284
	private void RefereshBgView() { }

	// RVA: 0x2DF0494 Offset: 0x2DF0494 VA: 0x2DF0494 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2DF04F8 Offset: 0x2DF04F8 VA: 0x2DF04F8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2DF055C Offset: 0x2DF055C VA: 0x2DF055C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2DF05C0 Offset: 0x2DF05C0 VA: 0x2DF05C0
	private void RefreshBottomBtnView() { }

	// RVA: 0x2DF0680 Offset: 0x2DF0680 VA: 0x2DF0680
	private void OnUnlockBtnClick() { }

	// RVA: 0x2DF0810 Offset: 0x2DF0810 VA: 0x2DF0810
	private void RefreshItemHighLight(EPrivilegeIndex index) { }

	// RVA: 0x2DF0224 Offset: 0x2DF0224 VA: 0x2DF0224
	private void RefreshView() { }

	// RVA: 0x2DF0958 Offset: 0x2DF0958 VA: 0x2DF0958
	private void RefreshCdnByIndex(EPrivilegeIndex index) { }

	// RVA: 0x2DEF5C8 Offset: 0x2DEF5C8 VA: 0x2DEF5C8
	public void ShowPrivilegeInfoByIndex(EPrivilegeIndex index) { }

	// RVA: 0x2DECE5C Offset: 0x2DECE5C VA: 0x2DECE5C
	public void SetViewData(EPrivilegeIndex tabIndex) { }

	// RVA: 0x2DF0E64 Offset: 0x2DF0E64 VA: 0x2DF0E64
	public void .ctor() { }

	// RVA: 0x2DF0EF0 Offset: 0x2DF0EF0 VA: 0x2DF0EF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2DF0EF8 Offset: 0x2DF0EF8 VA: 0x2DF0EF8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2DF0F00 Offset: 0x2DF0F00 VA: 0x2DF0F00
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2DF0F08 Offset: 0x2DF0F08 VA: 0x2DF0F08
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
