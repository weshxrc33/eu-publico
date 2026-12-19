// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPocketReviveSelectPopupWndController : UIPopupWindowController // TypeDefIndex: 21824
{

	// Fields
	private Action m_ClickMaskTriggerHandler; // 0xF0
	private UIClickMask m_ClickMask; // 0xF8
	private UIHudPocketReviveSelectPopupWndView m_View; // 0x100
	private UIHudPocketReviveSelectPopupWndViewData m_ViewData; // 0x108
	private readonly List<UIHudPocketReviveSelectCandidateItemController> m_CandidateItemControllers; // 0x110

	// Properties
	private bool IsSingleSelection { get; }
	private uint LevelObjectID { get; }
	private int MaxReviveTargets { get; }

	// Methods

	// RVA: 0x37EC4E4 Offset: 0x37EC4E4 VA: 0x37EC4E4
	private bool get_IsSingleSelection() { }

	// RVA: 0x37EC54C Offset: 0x37EC54C VA: 0x37EC54C
	private uint get_LevelObjectID() { }

	// RVA: 0x37EC5B4 Offset: 0x37EC5B4 VA: 0x37EC5B4
	private int get_MaxReviveTargets() { }

	// RVA: 0x37EC614 Offset: 0x37EC614 VA: 0x37EC614
	public static ResourceID GetResourceID() { }

	// RVA: 0x37EC6C8 Offset: 0x37EC6C8 VA: 0x37EC6C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37ECAB0 Offset: 0x37ECAB0 VA: 0x37ECAB0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x37ECBDC Offset: 0x37ECBDC VA: 0x37ECBDC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x37EC958 Offset: 0x37EC958 VA: 0x37EC958
	private void AddEventDelegates() { }

	// RVA: 0x37ECCAC Offset: 0x37ECCAC VA: 0x37ECCAC
	private void OnCancelBtnClick() { }

	// RVA: 0x37ECD20 Offset: 0x37ECD20 VA: 0x37ECD20
	private void OnConfirmBtnClick() { }

	// RVA: 0x37ED3F0 Offset: 0x37ED3F0 VA: 0x37ED3F0
	private void OnClickMaskTriggered() { }

	// RVA: 0x37ED590 Offset: 0x37ED590 VA: 0x37ED590
	public void SetViewData(UIHudPocketReviveSelectPopupWndViewData viewData) { }

	// RVA: 0x37EBDF0 Offset: 0x37EBDF0 VA: 0x37EBDF0
	public void UpdateCandidatesState(UIHudPocketReviveSelectCandidateItemController itemCtrl, bool selected) { }

	// RVA: 0x37EC8B4 Offset: 0x37EC8B4 VA: 0x37EC8B4
	private void SetupDefaultState() { }

	// RVA: 0x37EDB7C Offset: 0x37EDB7C VA: 0x37EDB7C
	private void SetupClickMask() { }

	// RVA: 0x37ECB60 Offset: 0x37ECB60 VA: 0x37ECB60
	private void TryDestroyClickMask() { }

	// RVA: 0x37ED628 Offset: 0x37ED628 VA: 0x37ED628
	private void SetReviveCandidatesTitle() { }

	// RVA: 0x37ED748 Offset: 0x37ED748 VA: 0x37ED748
	private void PopulateReviveCandidates(UIHudPocketReviveSelectCandidateItemViewData[] candidatesViewData) { }

	// RVA: 0x37EDB10 Offset: 0x37EDB10 VA: 0x37EDB10
	private void RefreshLayout() { }

	// RVA: 0x37EDC90 Offset: 0x37EDC90 VA: 0x37EDC90
	private void HandleCandidateSelection(UIHudPocketReviveSelectCandidateItemController itemCtrl) { }

	// RVA: 0x37EE014 Offset: 0x37EE014 VA: 0x37EE014
	private void HandleSingleSelection(UIHudPocketReviveSelectCandidateItemController targetItem) { }

	// RVA: 0x37EE268 Offset: 0x37EE268 VA: 0x37EE268
	private void HandleMultiSelection(UIHudPocketReviveSelectCandidateItemController targetItem) { }

	// RVA: 0x37EDD68 Offset: 0x37EDD68 VA: 0x37EDD68
	private void HandleCandidateCancelSelection(UIHudPocketReviveSelectCandidateItemController itemCtrl) { }

	// RVA: 0x37EDA10 Offset: 0x37EDA10 VA: 0x37EDA10
	private void UpdateConfirmButtonState() { }

	// RVA: 0x37EE690 Offset: 0x37EE690 VA: 0x37EE690
	private int GetSelectedCandidatesCount() { }

	// RVA: 0x37ED090 Offset: 0x37ED090 VA: 0x37ED090
	private List<HMGPJFPFGNN> GetSelectedCandidates() { }

	// RVA: 0x37EE88C Offset: 0x37EE88C VA: 0x37EE88C
	public void .ctor() { }

	// RVA: 0x37EE91C Offset: 0x37EE91C VA: 0x37EE91C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37EE924 Offset: 0x37EE924 VA: 0x37EE924
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x37EE92C Offset: 0x37EE92C VA: 0x37EE92C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
