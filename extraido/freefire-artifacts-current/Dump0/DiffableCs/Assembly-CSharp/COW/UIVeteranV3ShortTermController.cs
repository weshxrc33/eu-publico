// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIVeteranV3ShortTermController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23984
{

	// Fields
	private UIVeteranV3ShortTermView m_View; // 0xF0
	private UIModelVeteran m_ModelVeteran; // 0xF8
	private List<Transform> m_ListRewardItemPos; // 0x100
	private ClientVeteranTaskDesc m_MissionDesc; // 0x108
	private uint m_DelayCallClose; // 0x110
	private readonly List<UIVeteranV3ShortTermRewardItemController> m_ShortTermAwardCtrlList; // 0x118
	private int m_CurRewardIndex; // 0x120
	private const string VETERAN_PLAYERPREFS_PRIVILEGE_SHORTTERM = "VeteranPrivilegeShortTerm_{0}";
	private const int SHORTTERM_RAWARD_NUM = 4;

	// Methods

	// RVA: 0x4216924 Offset: 0x4216924 VA: 0x4216924
	public static ResourceID GetResourceID() { }

	// RVA: 0x42169D0 Offset: 0x42169D0 VA: 0x42169D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4217498 Offset: 0x4217498 VA: 0x4217498 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4217564 Offset: 0x4217564 VA: 0x4217564 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x42177B8 Offset: 0x42177B8 VA: 0x42177B8
	private void OnPrivilegeClick() { }

	// RVA: 0x4217AB8 Offset: 0x4217AB8 VA: 0x4217AB8
	private void OnGotoClick() { }

	// RVA: 0x4217220 Offset: 0x4217220 VA: 0x4217220
	private void SetupDefaultStateOnInit() { }

	// RVA: 0x4217308 Offset: 0x4217308 VA: 0x4217308
	private void HideUI() { }

	// RVA: 0x4217B9C Offset: 0x4217B9C VA: 0x4217B9C
	private void ShowUI() { }

	// RVA: 0x4216DB4 Offset: 0x4216DB4 VA: 0x4216DB4
	private void PrepareCtrl() { }

	// RVA: 0x4217C90 Offset: 0x4217C90 VA: 0x4217C90
	private void RefreshDailyRewardAndTask(int index) { }

	// RVA: 0x4218480 Offset: 0x4218480 VA: 0x4218480
	private void RefreshCurArrowIcon(int index) { }

	// RVA: 0x42173FC Offset: 0x42173FC VA: 0x42173FC
	private void RefreshView() { }

	// RVA: 0x42186F8 Offset: 0x42186F8 VA: 0x42186F8
	private void RefreshCountTime() { }

	// RVA: 0x42175CC Offset: 0x42175CC VA: 0x42175CC
	private void CloseWnd() { }

	// RVA: 0x4218828 Offset: 0x4218828 VA: 0x4218828
	private void CLosePopWnd() { }

	// RVA: 0x42188F8 Offset: 0x42188F8 VA: 0x42188F8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x42189E4 Offset: 0x42189E4 VA: 0x42189E4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4218A70 Offset: 0x4218A70 VA: 0x4218A70
	public void .ctor() { }

	// RVA: 0x4218B04 Offset: 0x4218B04 VA: 0x4218B04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4218B0C Offset: 0x4218B0C VA: 0x4218B0C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x4218B14 Offset: 0x4218B14 VA: 0x4218B14
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}
