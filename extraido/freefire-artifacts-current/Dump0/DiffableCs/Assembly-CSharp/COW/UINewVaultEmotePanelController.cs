// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINewVaultEmotePanelController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22862
{

	// Fields
	private UINewVaultEmotePanelView m_View; // 0xB0
	private UINewVaultController m_NewVaultController; // 0xB8
	private List<UINewVaultEmoteSlotItemController> m_EmoteSlotItemCtrl; // 0xC0
	private List<Transform> m_NormalEmoteSlotTransform; // 0xC8
	private List<Transform> m_BPEmoteSlotTransform; // 0xD0
	private uint m_DelayCallIdLockAnim; // 0xD8

	// Methods

	// RVA: 0x3CF5630 Offset: 0x3CF5630 VA: 0x3CF5630
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CF56DC Offset: 0x3CF56DC VA: 0x3CF56DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CF67E8 Offset: 0x3CF67E8 VA: 0x3CF67E8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3CF598C Offset: 0x3CF598C VA: 0x3CF598C
	private void SetTransformList() { }

	// RVA: 0x3CF6040 Offset: 0x3CF6040 VA: 0x3CF6040
	private void ProcessEmoteSlotCtrl() { }

	// RVA: 0x3CF6414 Offset: 0x3CF6414 VA: 0x3CF6414
	private void ProcessBPEmoteSlotCtrl() { }

	// RVA: 0x3CF68B0 Offset: 0x3CF68B0 VA: 0x3CF68B0
	private bool IsRightSideSlot(Transform slotTransform) { }

	// RVA: 0x3CF69F4 Offset: 0x3CF69F4 VA: 0x3CF69F4
	public void RefreshBpLockIcon() { }

	// RVA: 0x3CF6FB8 Offset: 0x3CF6FB8 VA: 0x3CF6FB8
	public void InitItemView(uint slotIndex, int index, Action<int, bool> act, Action<Vector3, ResourceID> startDrag, Action endDrag, Action<Vector3> dragMove, Func<GameObject> getDragDropCloneObject) { }

	// RVA: 0x3CF7108 Offset: 0x3CF7108 VA: 0x3CF7108
	public void SetLeftRightPos(Vector3 leftPos) { }

	// RVA: 0x3CF7210 Offset: 0x3CF7210 VA: 0x3CF7210
	public UINewVaultEmoteSlotItemController GetSlotItemViewByIndex(int index) { }

	// RVA: 0x3CF7408 Offset: 0x3CF7408 VA: 0x3CF7408 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3CF7550 Offset: 0x3CF7550 VA: 0x3CF7550 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3CF75DC Offset: 0x3CF75DC VA: 0x3CF75DC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3CF76AC Offset: 0x3CF76AC VA: 0x3CF76AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3CF7764 Offset: 0x3CF7764 VA: 0x3CF7764
	private void <RefreshBpLockIcon>b__13_0() { }

	// RVA: 0x3CF7814 Offset: 0x3CF7814 VA: 0x3CF7814
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CF781C Offset: 0x3CF781C VA: 0x3CF781C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3CF7824 Offset: 0x3CF7824 VA: 0x3CF7824
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
