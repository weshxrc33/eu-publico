// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITenth_Special_Sys_WarmUpController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 15274
{

	// Fields
	private const ulong WARM_UP_COUNTDOWN_THRESHOLD_SECONDS = 172800;
	private UITenth_Special_Sys_WarmUpView m_View; // 0x128
	private UIModelTenth_Special_Sys m_Model; // 0x130
	private UITenth_Special_Sys_ShowModelWndController m_ShowModelCtrl; // 0x138
	private UITenth_Special_Sys_PrivilegeTimelineController m_PrivilegeTimelineCtrl; // 0x140
	private UIModelWeaponSkinUpgrader m_WeaponSkinModel; // 0x148
	private UITenth_Special_Sys_PrivilegeDetailController m_PrivilegeDetails; // 0x150
	private WeaponSkinFeature m_SelectedFeature; // 0x158
	private uint m_SelectedPrivilegeSkinId; // 0x15C
	private const float Model3DRefreshInterval = 0.1;
	private bool m_Model3DRefreshFinished; // 0x160
	private bool m_HasSampledModel3DPosition; // 0x161
	private Vector3 m_LastSampledModel3DPosition; // 0x164
	private uint m_Model3DRefreshDelayKey; // 0x170
	private UITexture m_BGRootTexture; // 0x178
	private Texture m_OriginalBGRootTexture; // 0x180
	private int m_OriginalBGRootWidth; // 0x188
	private int m_OriginalBGRootHeight; // 0x18C
	private bool m_OriginalActivityBGActive; // 0x190
	private bool m_HasCachedBGRootTexture; // 0x191
	private uint m_WarmUpTimeHeartbeatDelayKey; // 0x194
	private ulong m_ActivityCountDownTargetTimestamp; // 0x198
	private bool m_IsActivityCountDownActive; // 0x1A0
	private uint m_DelayTitleVfxKeyID; // 0x1A4
	private uint m_HideTitleVfxDelayKeyID; // 0x1A8

	// Methods

	// RVA: 0x1914D5C Offset: 0x1914D5C VA: 0x1914D5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1914E08 Offset: 0x1914E08 VA: 0x1914E08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x191612C Offset: 0x191612C VA: 0x191612C
	private void OnHideModelPreviewRequested() { }

	// RVA: 0x19161F8 Offset: 0x19161F8 VA: 0x19161F8
	private void OnShowModelPreviewRequested() { }

	// RVA: 0x19159C0 Offset: 0x19159C0 VA: 0x19159C0
	private void LoadTitleCdn() { }

	// RVA: 0x1916310 Offset: 0x1916310 VA: 0x1916310 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1915BE0 Offset: 0x1915BE0 VA: 0x1915BE0
	private void RefreshView() { }

	// RVA: 0x19173EC Offset: 0x19173EC VA: 0x19173EC Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1917550 Offset: 0x1917550 VA: 0x1917550 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19169D0 Offset: 0x19169D0 VA: 0x19169D0
	private void RefreshTitleDesc() { }

	// RVA: 0x19175FC Offset: 0x19175FC VA: 0x19175FC
	private bool IsPeriodIn48Hour() { }

	// RVA: 0x1916CD4 Offset: 0x1916CD4 VA: 0x1916CD4
	private void RefreshActivityTimeDisplay() { }

	// RVA: 0x19176D0 Offset: 0x19176D0 VA: 0x19176D0
	private void OnWarmUpActivityStartCountdownFinished() { }

	// RVA: 0x1916F8C Offset: 0x1916F8C VA: 0x1916F8C
	private void StartWarmUpTimeHeartbeat() { }

	// RVA: 0x1917830 Offset: 0x1917830 VA: 0x1917830
	private void OnWarmUpTimeHeartbeat() { }

	// RVA: 0x191648C Offset: 0x191648C VA: 0x191648C
	private void StopWarmUpTimeHeartbeat() { }

	// RVA: 0x1917744 Offset: 0x1917744 VA: 0x1917744
	private bool ShouldRunWarmUpTimeHeartbeat() { }

	// RVA: 0x19170DC Offset: 0x19170DC VA: 0x19170DC
	private void RefreshWeaponInfo(uint skinId) { }

	// RVA: 0x1917B80 Offset: 0x1917B80 VA: 0x1917B80
	private uint GetHighestAttributePrivilegeSkinId(uint skinId) { }

	// RVA: 0x19178B8 Offset: 0x19178B8 VA: 0x19178B8
	private void SetWeaponPropertyNames(string firstPropertyName, string secondPropertyName, string thirdPropertyName, int firstPropertyValue, int secondPropertyValue, int thirdPropertyValue) { }

	// RVA: 0x1915F98 Offset: 0x1915F98 VA: 0x1915F98
	public void SetPanelDepth(int depth) { }

	// RVA: 0x1917D1C Offset: 0x1917D1C VA: 0x1917D1C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1917DBC Offset: 0x1917DBC VA: 0x1917DBC Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1918020 Offset: 0x1918020 VA: 0x1918020
	private bool IsPreviewAnchorFinished() { }

	// RVA: 0x19180A8 Offset: 0x19180A8 VA: 0x19180A8
	private bool IsNodeAnchorFinished(Transform target) { }

	// RVA: 0x19157C8 Offset: 0x19157C8 VA: 0x19157C8
	private void RefreshPreviewAfterAnchor() { }

	// RVA: 0x19182E4 Offset: 0x19182E4 VA: 0x19182E4
	private void StartModel3DRefreshHeartbeat() { }

	// RVA: 0x1916540 Offset: 0x1916540 VA: 0x1916540
	private void StopModel3DRefreshHeartbeat() { }

	// RVA: 0x1918424 Offset: 0x1918424 VA: 0x1918424
	private void OnModel3DRefreshHeartbeat() { }

	// RVA: 0x1918604 Offset: 0x1918604 VA: 0x1918604
	private void OnModel3DScreenResize() { }

	// RVA: 0x1918720 Offset: 0x1918720 VA: 0x1918720 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x19165F4 Offset: 0x19165F4 VA: 0x19165F4
	private void SetBGRootTexture(bool applyActivityTexture) { }

	// RVA: 0x1917EE0 Offset: 0x1917EE0 VA: 0x1917EE0
	private void TryPlayDailyTitleVfx() { }

	// RVA: 0x1918998 Offset: 0x1918998 VA: 0x1918998
	private void LoadTitleVfx() { }

	// RVA: 0x19158F4 Offset: 0x19158F4 VA: 0x19158F4
	private void ClearTitleVfx() { }

	// RVA: 0x1918BA4 Offset: 0x1918BA4 VA: 0x1918BA4
	private void CancelTitleVfxDelay() { }

	// RVA: 0x1918C58 Offset: 0x1918C58 VA: 0x1918C58
	private void CancelTitleVfxHideDelay() { }

	// RVA: 0x1918D0C Offset: 0x1918D0C VA: 0x1918D0C
	private void OnPrivilegeLevelSelected(uint skinId, int level, WeaponSkinFeature feature) { }

	// RVA: 0x1918E44 Offset: 0x1918E44 VA: 0x1918E44
	private void OnPrivilegePreviewRequested(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle) { }

	// RVA: 0x1918F54 Offset: 0x1918F54 VA: 0x1918F54
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1918FEC Offset: 0x1918FEC VA: 0x1918FEC
	private UIBaseController <OnUIInit>b__24_0(Type controllerType, Transform root) { }

	[CompilerGenerated]
	// RVA: 0x191904C Offset: 0x191904C VA: 0x191904C
	private void <TryPlayDailyTitleVfx>b__55_0() { }

	[CompilerGenerated]
	// RVA: 0x19190A4 Offset: 0x19190A4 VA: 0x19190A4
	private void <LoadTitleVfx>b__58_0() { }

	// RVA: 0x19190AC Offset: 0x19190AC VA: 0x19190AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19190B4 Offset: 0x19190B4 VA: 0x19190B4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19190BC Offset: 0x19190BC VA: 0x19190BC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x19190C4 Offset: 0x19190C4 VA: 0x19190C4
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x19190CC Offset: 0x19190CC VA: 0x19190CC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15273
{

	// Fields
	public static readonly UITenth_Special_Sys_WarmUpController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__24_1; // 0x8

	// Methods

	// RVA: 0x19190D4 Offset: 0x19190D4 VA: 0x19190D4
	private static void .cctor() { }

	// RVA: 0x1919138 Offset: 0x1919138 VA: 0x1919138
	public void .ctor() { }

	// RVA: 0x1919140 Offset: 0x1919140 VA: 0x1919140
	internal void <OnUIInit>b__24_1() { }
}
