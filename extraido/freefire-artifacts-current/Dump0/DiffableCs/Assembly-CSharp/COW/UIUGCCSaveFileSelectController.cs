// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCCSaveFileSelectController : UIPopupWindowController // TypeDefIndex: 23684
{

	// Fields
	private UIUGCCSaveFileSelectView m_View; // 0xF0
	private uint m_SelecetedSlot; // 0xF8
	private EWorkshop.SlotType m_SelectedSlotType; // 0xFC
	private bool m_SelectedLocal; // 0x100
	private Action<bool> m_OnApplyCallBack; // 0x108
	private UIModelSceneEdit m_ModelSceneEdit; // 0x110

	// Methods

	// RVA: 0x408CE70 Offset: 0x408CE70 VA: 0x408CE70
	public static ResourceID GetResourceID() { }

	// RVA: 0x408CF1C Offset: 0x408CF1C VA: 0x408CF1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x408D2E8 Offset: 0x408D2E8 VA: 0x408D2E8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x408D35C Offset: 0x408D35C VA: 0x408D35C
	public void SetSelect(uint selected, Action<bool> action, EWorkshop.SlotType slotType = 5) { }

	// RVA: 0x408D70C Offset: 0x408D70C VA: 0x408D70C
	private void OnCloseUI() { }

	// RVA: 0x408D770 Offset: 0x408D770 VA: 0x408D770
	private void OnBtnApplyClick() { }

	// RVA: 0x408D7F0 Offset: 0x408D7F0 VA: 0x408D7F0
	private void OnBtnPublishedClick() { }

	// RVA: 0x408D884 Offset: 0x408D884 VA: 0x408D884
	private void OnBtnLocalClick() { }

	// RVA: 0x408D91C Offset: 0x408D91C VA: 0x408D91C
	public void .ctor() { }

	// RVA: 0x408D924 Offset: 0x408D924 VA: 0x408D924
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x408D92C Offset: 0x408D92C VA: 0x408D92C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
