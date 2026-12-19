// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITenth_Special_Sys_MainEventsController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15259
{

	// Fields
	private UITenth_Special_Sys_MainEventsView m_View; // 0xB0
	private UIModelTenth_Special_Sys m_Model; // 0xB8
	private UIModelActivity m_ModelActivity; // 0xC0
	private ulong m_StartShowTime; // 0xC8
	private UITenth_Special_Sys_TitleRuleController m_TitleRuleCtrl; // 0xD0
	private UITenth_Special_Sys_ShowModelWndController m_ShowModelCtrl; // 0xD8
	private UITenth_Special_Sys_PrivilegeTimelineController m_PrivilegeTimelineCtrl; // 0xE0
	private UITenth_Special_Sys_UpgradeController m_UpgradeCtrl; // 0xE8
	private UITenth_Special_Sys_MissionController m_MissionCtrl; // 0xF0
	private UITenth_Special_Sys_DailyTaskController m_DailyTaskCtrl; // 0xF8
	private UIModelWeaponSkinUpgrader m_WeaponSkinModel; // 0x100
	private UIModelInventory m_ModelInventory; // 0x108
	private UITenth_Special_Sys_PrivilegeDetailController m_PrivilegeDetails; // 0x110
	private WeaponSkinFeature m_SelectedFeature; // 0x118
	private uint m_SelectedPrivilegeSkinId; // 0x11C
	private uint m_ActivityGroupId; // 0x120
	private bool m_Model3DRefreshFinished; // 0x124
	private uint m_Model3DRefreshDelayKey; // 0x128
	private const float Model3DRefreshInterval = 0.1;
	private uint m_PositionRefreshDelayKey; // 0x12C
	private UITexture m_SubBGRootTexture; // 0x130
	private UITexture m_BGRootTexture; // 0x138
	private bool m_OriginalActivityBGActive; // 0x140
	private bool m_HasCachedActivityBGActive; // 0x141
	private bool m_OriginalBGRootActive; // 0x142
	private bool m_HasCachedBGRootActive; // 0x143

	// Methods

	// RVA: 0x190285C Offset: 0x190285C VA: 0x190285C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1902908 Offset: 0x1902908 VA: 0x1902908 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x190359C Offset: 0x190359C VA: 0x190359C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x190476C Offset: 0x190476C VA: 0x190476C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1904920 Offset: 0x1904920 VA: 0x1904920 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1904D30 Offset: 0x1904D30 VA: 0x1904D30
	private void OnDisable() { }

	// RVA: 0x1904C04 Offset: 0x1904C04 VA: 0x1904C04
	private void DestroySubBGRootTexture() { }

	// RVA: 0x1904DE8 Offset: 0x1904DE8 VA: 0x1904DE8 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x1905170 Offset: 0x1905170 VA: 0x1905170 Slot: 65
	public override void Reload() { }

	// RVA: 0x19051D0 Offset: 0x19051D0 VA: 0x19051D0 Slot: 69
	public override void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x1903480 Offset: 0x1903480 VA: 0x1903480
	public void SetPanelDepth(int depth) { }

	// RVA: 0x190369C Offset: 0x190369C VA: 0x190369C
	private void SetBGRootTexture(bool applyActivityTexture) { }

	// RVA: 0x1905610 Offset: 0x1905610 VA: 0x1905610
	private void RestoreBGTextureVisibility() { }

	// RVA: 0x1905A1C Offset: 0x1905A1C VA: 0x1905A1C
	private void AlignSubBGTextureTopLeft(UIFrontEndScene scene) { }

	// RVA: 0x1905FEC Offset: 0x1905FEC VA: 0x1905FEC Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19061D4 Offset: 0x19061D4 VA: 0x19061D4 Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1902F14 Offset: 0x1902F14 VA: 0x1902F14
	private void OpenChildControllers() { }

	// RVA: 0x1903200 Offset: 0x1903200 VA: 0x1903200
	private void InitChildControllers() { }

	// RVA: 0x19062B4 Offset: 0x19062B4 VA: 0x19062B4
	private bool IsPreviewAnchorFinished() { }

	// RVA: 0x19040B8 Offset: 0x19040B8 VA: 0x19040B8
	private void RefreshPreviewAfterAnchor() { }

	// RVA: 0x19063B4 Offset: 0x19063B4 VA: 0x19063B4
	private void StartModel3DRefreshHeartbeat() { }

	// RVA: 0x1904B50 Offset: 0x1904B50 VA: 0x1904B50
	private void StopModel3DRefreshHeartbeat() { }

	// RVA: 0x19064F4 Offset: 0x19064F4 VA: 0x19064F4
	private void OnModel3DRefreshHeartbeat() { }

	// RVA: 0x19065FC Offset: 0x19065FC VA: 0x19065FC
	private void OnModel3DScreenResize() { }

	// RVA: 0x1905E9C Offset: 0x1905E9C VA: 0x1905E9C
	private void SchedulePositionRefresh() { }

	// RVA: 0x1904A9C Offset: 0x1904A9C VA: 0x1904A9C
	private void StopPositionRefresh() { }

	// RVA: 0x1906794 Offset: 0x1906794 VA: 0x1906794
	private void RefreshPositionsAfterAnchorUpdate() { }

	// RVA: 0x19057C8 Offset: 0x19057C8 VA: 0x19057C8
	private void SyncBGTextureToSubBg() { }

	// RVA: 0x1905D8C Offset: 0x1905D8C VA: 0x1905D8C
	private void ShowSubBGTexture() { }

	// RVA: 0x190695C Offset: 0x190695C VA: 0x190695C
	private void OnHideModelPreviewRequested() { }

	// RVA: 0x1906A2C Offset: 0x1906A2C VA: 0x1906A2C
	private void OnShowModelPreviewRequested() { }

	// RVA: 0x19041FC Offset: 0x19041FC VA: 0x19041FC
	private void RefreshEvoGunControllers() { }

	// RVA: 0x1904ED4 Offset: 0x1904ED4 VA: 0x1904ED4
	private void RefreshMissionControllers() { }

	// RVA: 0x1905024 Offset: 0x1905024 VA: 0x1905024
	private void RefreshEventsTabRedPoint() { }

	// RVA: 0x19047D0 Offset: 0x19047D0 VA: 0x19047D0
	private void LogViewDuration() { }

	// RVA: 0x190536C Offset: 0x190536C VA: 0x190536C
	private void SetChildPanelDepth(int depth) { }

	// RVA: 0x1906B10 Offset: 0x1906B10 VA: 0x1906B10
	private void OnPrivilegeLevelSelected(uint skinId, int level, WeaponSkinFeature feature) { }

	// RVA: 0x1906D40 Offset: 0x1906D40 VA: 0x1906D40
	private void OnPrivilegePreviewRequested(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle) { }

	// RVA: 0x1906C70 Offset: 0x1906C70 VA: 0x1906C70
	private bool IsCurrentActivityWeapon(uint skinId) { }

	// RVA: 0x1906EA0 Offset: 0x1906EA0 VA: 0x1906EA0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1906EB0 Offset: 0x1906EB0 VA: 0x1906EB0
	private UIBaseController <OnUIInit>b__27_0(Type controllerType, Transform root) { }

	// RVA: 0x1906F10 Offset: 0x1906F10 VA: 0x1906F10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1906F18 Offset: 0x1906F18 VA: 0x1906F18
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1906F20 Offset: 0x1906F20 VA: 0x1906F20
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1906F28 Offset: 0x1906F28 VA: 0x1906F28
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1906F30 Offset: 0x1906F30 VA: 0x1906F30
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x1906F38 Offset: 0x1906F38 VA: 0x1906F38
	public void <>iFixBaseProxy_Reload() { }

	// RVA: 0x1906F40 Offset: 0x1906F40 VA: 0x1906F40
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0, bool P1) { }
}
