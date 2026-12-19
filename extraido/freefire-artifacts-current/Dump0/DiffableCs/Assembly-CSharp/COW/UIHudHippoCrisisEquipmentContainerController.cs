// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHippoCrisisEquipmentContainerController : UIBaseController, IUIHippoCrisisDragResponseController, IUIModelDataChangeObserver // TypeDefIndex: 21476
{

	// Fields
	private UIHudHippoCrisisEquipmentContainerView m_View; // 0xB0
	private UIHudHippoCrisisEquipmentController m_HudHippoCrisisEquipmentController; // 0xB8
	public UIHudHippoCrisisBackpackBoxController m_HudHippoCrisisBackpackBoxController; // 0xC0
	private UIHippoCrisisItemBriefBoxController m_ItemBriefBoxController; // 0xC8
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xD0
	private IHippoCrisisEquipmentBackpackData m_Data; // 0xD8
	private List<GameObject> AllLines; // 0xE0
	private bool IsOpenFromPrestart; // 0xE8
	private bool IsOpeningBack; // 0xE9
	private bool IsOpening; // 0xEA
	private IHippoCrisisBackPackItemUIData m_CurrentDragingItemData; // 0xF0
	private float TotalPartScrollLen; // 0xF8
	private int CurPartScrollCnt; // 0xFC
	private int ScrollBarTotalHeight; // 0x100
	private int m_NextGuideStep; // 0x104
	private bool IsOverDropLeft; // 0x108
	private int OneGroupAmout; // 0x10C
	private int GroupNum; // 0x110
	private bool ReturnNextDragMove; // 0x114

	// Methods

	// RVA: 0x35BB330 Offset: 0x35BB330 VA: 0x35BB330
	public static ResourceID GetResourceID() { }

	// RVA: 0x35BB3DC Offset: 0x35BB3DC VA: 0x35BB3DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35BBF44 Offset: 0x35BBF44 VA: 0x35BBF44
	private void StartGuideByEvent() { }

	// RVA: 0x35BBFA8 Offset: 0x35BBFA8 VA: 0x35BBFA8
	public void StartGuide(bool init = false) { }

	// RVA: 0x35BC200 Offset: 0x35BC200 VA: 0x35BC200
	private void OnDragEnd() { }

	// RVA: 0x35BC354 Offset: 0x35BC354 VA: 0x35BC354
	private void OnDragOver(int value) { }

	// RVA: 0x35BC59C Offset: 0x35BC59C VA: 0x35BC59C
	private void OnDragOver_DropLeft() { }

	// RVA: 0x35B8438 Offset: 0x35B8438 VA: 0x35B8438
	public void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x35BCB48 Offset: 0x35BCB48 VA: 0x35BCB48
	private void UpdatePartScrollBar() { }

	// RVA: 0x35BCDC4 Offset: 0x35BCDC4 VA: 0x35BCDC4
	private void OnDragOut(int value) { }

	// RVA: 0x35BD07C Offset: 0x35BD07C VA: 0x35BD07C
	private void OnDragStart(UiHippoCrisisDragStartContext ctx) { }

	// RVA: 0x35BD664 Offset: 0x35BD664 VA: 0x35BD664
	private void OnInventoryOpen() { }

	// RVA: 0x35BD6F4 Offset: 0x35BD6F4 VA: 0x35BD6F4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x35BD948 Offset: 0x35BD948 VA: 0x35BD948
	private void InternalHide() { }

	// RVA: 0x35BBC04 Offset: 0x35BBC04 VA: 0x35BBC04
	private void OpenUI() { }

	// RVA: 0x35BDC6C Offset: 0x35BDC6C VA: 0x35BDC6C
	public void SetOpenFromPrestart() { }

	// RVA: 0x35BDD78 Offset: 0x35BDD78 VA: 0x35BDD78
	private void RefreshUI_Event(int refreshType) { }

	// RVA: 0x35BD830 Offset: 0x35BD830 VA: 0x35BD830
	public void RefreshUI(int refreshType, bool isResetBackpack = false) { }

	// RVA: 0x35BDB88 Offset: 0x35BDB88 VA: 0x35BDB88
	private void RefreshBg() { }

	// RVA: 0x35BE484 Offset: 0x35BE484 VA: 0x35BE484 Slot: 56
	private HippoCrisisDragOperationResult COW.IUIHippoCrisisDragResponseController.HippoCrisisDragResponseCB(HippoCrisisDragSourceInfo hippoCrisisDragSourceInfo, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x35BE590 Offset: 0x35BE590 VA: 0x35BE590
	public void SetEquipmentGuideMaskState(bool show) { }

	// RVA: 0x35BE67C Offset: 0x35BE67C VA: 0x35BE67C
	public void SetSafeBoxGuideMaskState(bool show) { }

	// RVA: 0x35BE6EC Offset: 0x35BE6EC VA: 0x35BE6EC
	private void ShowItemBriefBox(UiHippoCrisisShowItemBriefboxContext ctx) { }

	// RVA: 0x35BEB20 Offset: 0x35BEB20 VA: 0x35BEB20
	public Transform GetBriefBoxRootTransform() { }

	// RVA: 0x35BEB88 Offset: 0x35BEB88 VA: 0x35BEB88
	public void ShowBackpack() { }

	// RVA: 0x35BEC14 Offset: 0x35BEC14 VA: 0x35BEC14 Slot: 57
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x35BED54 Offset: 0x35BED54 VA: 0x35BED54 Slot: 58
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x35BEDE4 Offset: 0x35BEDE4 VA: 0x35BEDE4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x35BEEA8 Offset: 0x35BEEA8 VA: 0x35BEEA8
	private void <StartGuide>b__18_0() { }

	// RVA: 0x35BEF78 Offset: 0x35BEF78 VA: 0x35BEF78
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35BEF80 Offset: 0x35BEF80 VA: 0x35BEF80
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
