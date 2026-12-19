// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEquipSetSelectionController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20440
{

	// Fields
	private UIEquipSetSelectionView m_View; // 0xF0
	private UIModelLinkActivity m_Model; // 0xF8
	private bool m_ModelRegistered; // 0x100
	private UITimeLabelHelper m_TimeHelper; // 0x108
	private List<UIEquipSetItemController> m_Items; // 0x110
	private int m_SelectedIndex; // 0x118
	private bool m_InGame; // 0x11C
	private int m_SetId; // 0x120

	// Methods

	// RVA: 0x3098234 Offset: 0x3098234 VA: 0x3098234
	public static ResourceID GetResourceID() { }

	// RVA: 0x30982E0 Offset: 0x30982E0 VA: 0x30982E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3098670 Offset: 0x3098670 VA: 0x3098670 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x30987D4 Offset: 0x30987D4 VA: 0x30987D4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3098868 Offset: 0x3098868 VA: 0x3098868
	private void SetUIData(int setId) { }

	// RVA: 0x3098F48 Offset: 0x3098F48 VA: 0x3098F48 Slot: 80
	protected virtual UIEquipSetItemController OpenChildContainer(Transform parent) { }

	// RVA: 0x3098CB8 Offset: 0x3098CB8 VA: 0x3098CB8
	private void SetLastTime(DateTime start, DateTime end) { }

	// RVA: 0x3099020 Offset: 0x3099020 VA: 0x3099020
	public void ShowInGameWindow(int index, float secs) { }

	// RVA: 0x309924C Offset: 0x309924C VA: 0x309924C
	private void InitUIDataAndShow(bool lobby) { }

	// RVA: 0x3099430 Offset: 0x3099430 VA: 0x3099430
	private void SetUIDataAndShow() { }

	// RVA: 0x30985CC Offset: 0x30985CC VA: 0x30985CC
	private void ShowContent(bool inGame, bool lobby) { }

	// RVA: 0x30993A4 Offset: 0x30993A4 VA: 0x30993A4
	private void RequestEquipSets() { }

	// RVA: 0x30994C4 Offset: 0x30994C4 VA: 0x30994C4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x309952C Offset: 0x309952C VA: 0x309952C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3099310 Offset: 0x3099310 VA: 0x3099310
	private void SelectItem(int index) { }

	// RVA: 0x30995C8 Offset: 0x30995C8 VA: 0x30995C8
	private void HighLightIndex(int index, bool hightlight) { }

	// RVA: 0x30996A8 Offset: 0x30996A8 VA: 0x30996A8
	private void OnClickConfirm() { }

	// RVA: 0x3099788 Offset: 0x3099788 VA: 0x3099788 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x30986FC Offset: 0x30986FC VA: 0x30986FC
	private void EnableInventory(bool enable) { }

	// RVA: 0x3099804 Offset: 0x3099804 VA: 0x3099804
	private void Update() { }

	// RVA: 0x3099898 Offset: 0x3099898 VA: 0x3099898
	public void .ctor() { }

	// RVA: 0x30998AC Offset: 0x30998AC VA: 0x30998AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30998B4 Offset: 0x30998B4 VA: 0x30998B4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x30998BC Offset: 0x30998BC VA: 0x30998BC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x30998C4 Offset: 0x30998C4 VA: 0x30998C4
	public void <>iFixBaseProxy_OnUIClose() { }
}
