// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCSwitchModeController : UIPopupWindowController, IEasyList // TypeDefIndex: 23782
{

	// Fields
	private UIUGCSwitchModeView m_View; // 0xF0
	private WorkshopCreateNewManager m_Mgr; // 0xF8
	private Action<WorkshopCreateNewConfigData> m_SelectedCallBack; // 0x100
	private WorkshopCreateNewConfigData m_CurSelected; // 0x108
	private List<WorkshopCreateNewConfigData> m_ModeList; // 0x110

	// Methods

	// RVA: 0x4103F68 Offset: 0x4103F68 VA: 0x4103F68
	public static ResourceID GetResourceID() { }

	// RVA: 0x4104014 Offset: 0x4104014 VA: 0x4104014 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41046E0 Offset: 0x41046E0 VA: 0x41046E0
	public void SetUI(uint selected, Action<WorkshopCreateNewConfigData> action) { }

	// RVA: 0x41049AC Offset: 0x41049AC VA: 0x41049AC
	private void OnModeSelected(WorkshopCreateNewConfigData ctx) { }

	// RVA: 0x4104AF4 Offset: 0x4104AF4 VA: 0x4104AF4
	private void OnCloseUI() { }

	// RVA: 0x4104B58 Offset: 0x4104B58 VA: 0x4104B58
	private void OnBtnApplyClick() { }

	// RVA: 0x410505C Offset: 0x410505C VA: 0x410505C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x410513C Offset: 0x410513C VA: 0x410513C Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x41051AC Offset: 0x41051AC VA: 0x41051AC
	public void .ctor() { }

	// RVA: 0x4105238 Offset: 0x4105238 VA: 0x4105238
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 23780
{

	// Fields
	public uint curMapID; // 0x10
	public Predicate<uint> <>9__0; // 0x18

	// Methods

	// RVA: 0x41046D8 Offset: 0x41046D8 VA: 0x41046D8
	public void .ctor() { }

	// RVA: 0x4105240 Offset: 0x4105240 VA: 0x4105240
	internal bool <OnUIInit>b__0(uint mapid) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 23781
{

	// Fields
	public uint template; // 0x10

	// Methods

	// RVA: 0x41049A4 Offset: 0x41049A4 VA: 0x41049A4
	public void .ctor() { }

	// RVA: 0x4105250 Offset: 0x4105250 VA: 0x4105250
	internal bool <SetUI>b__0(WorkshopCreateNewConfigData e) { }
}
