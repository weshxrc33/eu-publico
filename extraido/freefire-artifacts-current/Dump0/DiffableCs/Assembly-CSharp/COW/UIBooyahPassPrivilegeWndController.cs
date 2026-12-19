// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBooyahPassPrivilegeWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19892
{

	// Fields
	private UIBooyahPassPrivilegeWndView m_View; // 0xF0
	private UIBooyahPassPrivilegeWndController.EPrivilegeWndType m_WndType; // 0xF8
	private UIBooyahPassPrivilegeWndController.EActivePrivilegeStep m_StepType; // 0xFC
	private UIModelBooyahPass m_ModelBooyahPass; // 0x100
	private UIModelProfile m_ModelProfile; // 0x108
	private List<UIBooyahPassImportantRewardMaxController> m_ItemCtrlList; // 0x110
	private CommonRewardWindowStyleBaseController m_StyleBaseCtrl; // 0x118
	private ulong m_AccountID; // 0x120
	private BasicEPInfo m_LastSeapnsonEpInfo; // 0x128

	// Methods

	// RVA: 0x2E10E50 Offset: 0x2E10E50 VA: 0x2E10E50
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E10EFC Offset: 0x2E10EFC VA: 0x2E10EFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E1126C Offset: 0x2E1126C VA: 0x2E1126C
	private void RefereshBgView() { }

	// RVA: 0x2E11714 Offset: 0x2E11714 VA: 0x2E11714 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2E11778 Offset: 0x2E11778 VA: 0x2E11778 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2E117DC Offset: 0x2E117DC VA: 0x2E117DC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E11840 Offset: 0x2E11840 VA: 0x2E11840
	public void SetViewData(UIBooyahPassPrivilegeWndController.EPrivilegeWndType type) { }

	// RVA: 0x2E1194C Offset: 0x2E1194C VA: 0x2E1194C
	private void RefreshShowPrivilege() { }

	// RVA: 0x2E11C40 Offset: 0x2E11C40 VA: 0x2E11C40
	private void RefreshActivePrigilege() { }

	// RVA: 0x2E126EC Offset: 0x2E126EC VA: 0x2E126EC
	private void RefreshFirstStepView() { }

	// RVA: 0x2E12574 Offset: 0x2E12574 VA: 0x2E12574
	private bool CheckLastSeasonBpGrade() { }

	// RVA: 0x2E12004 Offset: 0x2E12004 VA: 0x2E12004
	private void RefreshGainPrivilege() { }

	// RVA: 0x2E129B4 Offset: 0x2E129B4 VA: 0x2E129B4
	private void OnSkipMaskBtnClick() { }

	// RVA: 0x2E12A20 Offset: 0x2E12A20 VA: 0x2E12A20
	private void OnOkayBtnClick() { }

	// RVA: 0x2E12BFC Offset: 0x2E12BFC VA: 0x2E12BFC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E12CD8 Offset: 0x2E12CD8 VA: 0x2E12CD8 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E12D64 Offset: 0x2E12D64 VA: 0x2E12D64
	public void .ctor() { }

	// RVA: 0x2E12DF0 Offset: 0x2E12DF0 VA: 0x2E12DF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E12DF8 Offset: 0x2E12DF8 VA: 0x2E12DF8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2E12E00 Offset: 0x2E12E00 VA: 0x2E12E00
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2E12E08 Offset: 0x2E12E08 VA: 0x2E12E08
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPrivilegeWndType // TypeDefIndex: 19889
{

	// Fields
	public int value__; // 0x0
	public const UIBooyahPassPrivilegeWndController.EPrivilegeWndType ShowPrivilege = 0;
	public const UIBooyahPassPrivilegeWndController.EPrivilegeWndType ActivePrivilege = 1;
	public const UIBooyahPassPrivilegeWndController.EPrivilegeWndType GainPrivilege = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EActivePrivilegeStep // TypeDefIndex: 19890
{

	// Fields
	public int value__; // 0x0
	public const UIBooyahPassPrivilegeWndController.EActivePrivilegeStep First = 0;
	public const UIBooyahPassPrivilegeWndController.EActivePrivilegeStep Second = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 19891
{

	// Fields
	public uint curBpEventId; // 0x10

	// Methods

	// RVA: 0x2E129AC Offset: 0x2E129AC VA: 0x2E129AC
	public void .ctor() { }

	// RVA: 0x2E12E10 Offset: 0x2E12E10 VA: 0x2E12E10
	internal bool <CheckLastSeasonBpGrade>b__0(BasicEPInfo x) { }
}
