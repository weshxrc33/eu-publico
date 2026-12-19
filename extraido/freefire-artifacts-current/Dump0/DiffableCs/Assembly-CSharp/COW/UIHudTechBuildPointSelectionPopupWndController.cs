// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTechBuildPointSelectionPopupWndController : UIPopupWindowController // TypeDefIndex: 19286
{

	// Fields
	private uint m_BrowsingTechBuildPointObjectID; // 0xF0
	private Action m_ClickMaskTriggerHandler; // 0xF8
	private UIClickMask m_ClickMask; // 0x100
	private UIHudTechBuildPointSelectionPopupWndView m_View; // 0x108
	private readonly List<UIHudTechBuildPointSelectionItemController> m_SelectionItemControllers; // 0x110

	// Methods

	// RVA: 0x2B297C0 Offset: 0x2B297C0 VA: 0x2B297C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B29920 Offset: 0x2B29920 VA: 0x2B29920 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B29CE0 Offset: 0x2B29CE0 VA: 0x2B29CE0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2B29E0C Offset: 0x2B29E0C VA: 0x2B29E0C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B29C10 Offset: 0x2B29C10 VA: 0x2B29C10
	private void RegisterEvents() { }

	// RVA: 0x2B29EDC Offset: 0x2B29EDC VA: 0x2B29EDC
	private void OnPlayerFundsChanged(int data) { }

	// RVA: 0x2B2A194 Offset: 0x2B2A194 VA: 0x2B2A194
	private void OnCloseBtnClick() { }

	// RVA: 0x2B2A57C Offset: 0x2B2A57C VA: 0x2B2A57C
	private void OnClickMaskTriggered() { }

	// RVA: 0x2B29B0C Offset: 0x2B29B0C VA: 0x2B29B0C
	private void AddEventDelegates() { }

	// RVA: 0x2B2A728 Offset: 0x2B2A728 VA: 0x2B2A728
	private void SetupClickMask() { }

	// RVA: 0x2B29D90 Offset: 0x2B29D90 VA: 0x2B29D90
	private void TryDestroyClickMask() { }

	// RVA: 0x2B2A214 Offset: 0x2B2A214 VA: 0x2B2A214
	private void RequestStopUsingWithCurrentBrowsing() { }

	// RVA: 0x2B2A838 Offset: 0x2B2A838 VA: 0x2B2A838
	private void PopulateSelections(UIHudTechBuildPointSelectionItemViewData[] viewDataArr) { }

	// RVA: 0x2B2AB00 Offset: 0x2B2AB00 VA: 0x2B2AB00
	private void RefreshLayout() { }

	// RVA: 0x2B2AB6C Offset: 0x2B2AB6C VA: 0x2B2AB6C
	public void SetViewData(uint pointObjectID, UIHudTechBuildPointSelectionItemViewData[] viewDataArr) { }

	// RVA: 0x2B290C0 Offset: 0x2B290C0 VA: 0x2B290C0
	public uint GetCurrentBrowsingTechBuildPoint() { }

	// RVA: 0x2B2ABF8 Offset: 0x2B2ABF8 VA: 0x2B2ABF8
	public void .ctor() { }

	// RVA: 0x2B2AC88 Offset: 0x2B2AC88 VA: 0x2B2AC88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B2AC90 Offset: 0x2B2AC90 VA: 0x2B2AC90
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2B2AC98 Offset: 0x2B2AC98 VA: 0x2B2AC98
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
