// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITenth_Special_Sys_MainController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 15258
{

	// Fields
	protected UITenth_Special_Sys_MainView m_View; // 0x128
	protected UIModelTenth_Special_Sys m_Model; // 0x130
	private UITenth_Special_Sys_TitleRuleController m_TitleRuleCtrl; // 0x138
	private UITenth_Special_Sys_ShowModelWndController m_ShowModelCtrl; // 0x140
	private UITenth_Special_Sys_PrivilegeTimelineController m_PrivilegeTimelineCtrl; // 0x148
	private UITenth_Special_Sys_UpgradeController m_UpgradeCtrl; // 0x150
	private UITenth_Special_Sys_MissionController m_MissionCtrl; // 0x158
	private UITenth_Special_Sys_DailyTaskController m_DailyTaskCtrl; // 0x160
	private UIModelWeaponSkinUpgrader m_WeaponSkinModel; // 0x168
	private UIModelInventory m_ModelInventory; // 0x170
	private UIModelActivity m_ModelActivity; // 0x178
	private UITenth_Special_Sys_PrivilegeDetailController m_PrivilegeDetails; // 0x180
	private WeaponSkinFeature m_SelectedFeature; // 0x188
	private uint m_SelectedPrivilegeSkinId; // 0x18C
	private uint m_HidePreviewAfterVisibilityChangeDelayKey; // 0x190
	private const float Model3DRefreshInterval = 0.1;
	private bool m_Model3DRefreshFinished; // 0x194
	private uint m_Model3DRefreshDelayKey; // 0x198
	private UITexture m_BGRootTexture; // 0x1A0
	private Texture m_OriginalBGRootTexture; // 0x1A8
	private int m_OriginalBGRootWidth; // 0x1B0
	private int m_OriginalBGRootHeight; // 0x1B4
	private bool m_OriginalActivityBGActive; // 0x1B8
	private bool m_HasCachedBGRootTexture; // 0x1B9

	// Methods

	// RVA: 0x18FF008 Offset: 0x18FF008 VA: 0x18FF008
	public static ResourceID GetResourceID() { }

	// RVA: 0x18FF0B4 Offset: 0x18FF0B4 VA: 0x18FF0B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x18FFE48 Offset: 0x18FFE48 VA: 0x18FFE48 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1900A18 Offset: 0x1900A18 VA: 0x1900A18 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1900AC0 Offset: 0x1900AC0 VA: 0x1900AC0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1900D48 Offset: 0x1900D48 VA: 0x1900D48
	private void HidePreviewAfterVisibilityChange() { }

	// RVA: 0x1900E4C Offset: 0x1900E4C VA: 0x1900E4C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x18FFF18 Offset: 0x18FFF18 VA: 0x18FFF18
	private void SetBGRootTexture(bool applyActivityTexture) { }

	// RVA: 0x18FFD2C Offset: 0x18FFD2C VA: 0x18FFD2C
	public void SetPanelDepth(int depth) { }

	// RVA: 0x190135C Offset: 0x190135C VA: 0x190135C Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1901678 Offset: 0x1901678 VA: 0x1901678 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1901758 Offset: 0x1901758 VA: 0x1901758
	private void OnHideModelPreviewRequested() { }

	// RVA: 0x1901828 Offset: 0x1901828 VA: 0x1901828
	private void OnShowModelPreviewRequested() { }

	// RVA: 0x190190C Offset: 0x190190C VA: 0x190190C
	private bool IsPreviewAnchorFinished() { }

	// RVA: 0x19002F4 Offset: 0x19002F4 VA: 0x19002F4
	private void RefreshPreviewAfterAnchor() { }

	// RVA: 0x1901A0C Offset: 0x1901A0C VA: 0x1901A0C
	private void StartModel3DRefreshHeartbeat() { }

	// RVA: 0x1901004 Offset: 0x1901004 VA: 0x1901004
	private void StopModel3DRefreshHeartbeat() { }

	// RVA: 0x1901B4C Offset: 0x1901B4C VA: 0x1901B4C
	private void OnModel3DRefreshHeartbeat() { }

	// RVA: 0x1901C54 Offset: 0x1901C54 VA: 0x1901C54
	private void OnModel3DScreenResize() { }

	// RVA: 0x18FF7D0 Offset: 0x18FF7D0 VA: 0x18FF7D0
	private void OpenChildControllers() { }

	// RVA: 0x18FFAAC Offset: 0x18FFAAC VA: 0x18FFAAC
	private void InitChildControllers() { }

	// RVA: 0x1900438 Offset: 0x1900438 VA: 0x1900438
	private void RefreshEvoGunControllers() { }

	// RVA: 0x190152C Offset: 0x190152C VA: 0x190152C
	private void RefreshMissionControllers() { }

	// RVA: 0x1902234 Offset: 0x1902234 VA: 0x1902234
	private void OnPrivilegeLevelSelected(uint skinId, int level, WeaponSkinFeature feature) { }

	// RVA: 0x1902464 Offset: 0x1902464 VA: 0x1902464
	private void OnPrivilegePreviewRequested(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle) { }

	// RVA: 0x1902394 Offset: 0x1902394 VA: 0x1902394
	private bool IsCurrentActivityWeapon(uint skinId) { }

	// RVA: 0x19010B8 Offset: 0x19010B8 VA: 0x19010B8
	private void SetChildPanelDepth(int depth) { }

	// RVA: 0x1902638 Offset: 0x1902638 VA: 0x1902638
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19026D0 Offset: 0x19026D0 VA: 0x19026D0
	private UIBaseController <OnUIInit>b__25_0(Type controllerType, Transform root) { }

	// RVA: 0x1902730 Offset: 0x1902730 VA: 0x1902730
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1902738 Offset: 0x1902738 VA: 0x1902738
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1902740 Offset: 0x1902740 VA: 0x1902740
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1902748 Offset: 0x1902748 VA: 0x1902748
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1902750 Offset: 0x1902750 VA: 0x1902750
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15257
{

	// Fields
	public static readonly UITenth_Special_Sys_MainController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__25_1; // 0x8

	// Methods

	// RVA: 0x1902758 Offset: 0x1902758 VA: 0x1902758
	private static void .cctor() { }

	// RVA: 0x19027BC Offset: 0x19027BC VA: 0x19027BC
	public void .ctor() { }

	// RVA: 0x19027C4 Offset: 0x19027C4 VA: 0x19027C4
	internal void <OnUIInit>b__25_1() { }
}
