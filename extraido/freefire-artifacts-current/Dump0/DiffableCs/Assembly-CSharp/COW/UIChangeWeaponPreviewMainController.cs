// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIChangeWeaponPreviewMainController : UIPopupWindowController, IEasyList // TypeDefIndex: 19961
{

	// Fields
	private UIChangeWeaponPreviewMainView m_View; // 0xF0
	private uint m_ItemId; // 0xF8
	private EPrivilegePreviewType m_PrivilegePreviewType; // 0xFC
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x100
	private UIChangeWeaponSkinStatsController m_SkinStatsController; // 0x108
	private uint m_FirstSwitchWeaponSkinID; // 0x110
	private uint m_SecondSwitchWeaponSkinID; // 0x114
	private uint m_ThirdSwitchWeaponSkinID; // 0x118
	private uint m_PreviewWeaponSkinID; // 0x11C
	private int m_CurrentFeatureID; // 0x120
	private List<int> m_FeatureList; // 0x128
	private UIScopeSelectController m_ScopeSelectController; // 0x130
	private uint m_SelectedScopeId; // 0x138
	private List<uint> m_EffectTriggerIDs; // 0x140
	private UIPrivilegePreviewController.SwitchType m_AvatarSwitchState; // 0x148
	private UIModelPreviewWebShow m_ModelPreviewWebShow; // 0x150
	private UIPrivilegePreviewController m_PrivilegePreviewController; // 0x158
	private UIStandardItemMiniController m_FeatureIconController; // 0x160
	private GameObject m_BGEffect; // 0x168
	private ulong m_StartShowTime; // 0x170
	private ulong m_StartPauseTime; // 0x178
	private ulong m_PauseTime; // 0x180
	private Coroutine m_SelectFirstTabCor; // 0x188
	private bool m_MagnifierState; // 0x190
	private UIPopupWindowTopBtnController m_PopClose; // 0x198
	private bool m_IsFinishMoveJumping; // 0x1A0

	// Methods

	// RVA: 0x2E70790 Offset: 0x2E70790 VA: 0x2E70790
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E7083C Offset: 0x2E7083C VA: 0x2E7083C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E70E5C Offset: 0x2E70E5C VA: 0x2E70E5C Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2E70F2C Offset: 0x2E70F2C VA: 0x2E70F2C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2E7115C Offset: 0x2E7115C VA: 0x2E7115C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2E71228 Offset: 0x2E71228 VA: 0x2E71228 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2E712D8 Offset: 0x2E712D8 VA: 0x2E712D8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E713E4 Offset: 0x2E713E4 VA: 0x2E713E4 Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x2E71460 Offset: 0x2E71460 VA: 0x2E71460
	private void SetCameraVisiable(bool state) { }

	// RVA: 0x2E71554 Offset: 0x2E71554 VA: 0x2E71554
	public EPrivilegePreviewType GetPrivilegePreviewType() { }

	// RVA: 0x2E715B4 Offset: 0x2E715B4 VA: 0x2E715B4
	public void SetWeaponSkinID(uint weaponSkinID) { }

	// RVA: 0x2E72C34 Offset: 0x2E72C34 VA: 0x2E72C34
	public void SetItemIDAndEventClothEffectIDs(uint itemId, List<uint> effectTriggerIDs, bool isFemale, uint clothesSetID, bool selectFirstItem = true) { }

	// RVA: 0x2E73EBC Offset: 0x2E73EBC VA: 0x2E73EBC
	public void SetFinalShotID(uint finalShotID) { }

	// RVA: 0x2E74114 Offset: 0x2E74114 VA: 0x2E74114
	private void InitFinalShotFeatureItems() { }

	// RVA: 0x2E74304 Offset: 0x2E74304 VA: 0x2E74304
	public void SetFlightID(uint flightID) { }

	// RVA: 0x2E74584 Offset: 0x2E74584 VA: 0x2E74584
	private void InitFlightFeatureItems() { }

	[IteratorStateMachine]
	// RVA: 0x2E73E14 Offset: 0x2E73E14 VA: 0x2E73E14
	private IEnumerator SelectFirstTabCor() { }

	// RVA: 0x2E7265C Offset: 0x2E7265C VA: 0x2E7265C
	private void RefreshDesc(bool isWeapon = false) { }

	// RVA: 0x2E74858 Offset: 0x2E74858 VA: 0x2E74858
	private Color GetQualityColor(uint quality) { }

	// RVA: 0x2E73B50 Offset: 0x2E73B50 VA: 0x2E73B50
	private void InitClothEventEffectItems() { }

	// RVA: 0x2E7363C Offset: 0x2E7363C VA: 0x2E7363C
	private void TryMergeKillAndBeKilled() { }

	// RVA: 0x2E72F5C Offset: 0x2E72F5C VA: 0x2E72F5C
	private void TryMergeKillAndKnockDown() { }

	// RVA: 0x2E74984 Offset: 0x2E74984 VA: 0x2E74984
	public void RefreshClothEventEffectPreview(ClothTriggerEffectPreviewData data) { }

	// RVA: 0x2E75628 Offset: 0x2E75628 VA: 0x2E75628
	public void HackNB2Transformer() { }

	[IDTag(1)]
	// RVA: 0x2E74FF8 Offset: 0x2E74FF8 VA: 0x2E74FF8
	private void SetFeatureDesc(ClothTriggerEffectPreviewData data) { }

	[IDTag(0)]
	// RVA: 0x2E756AC Offset: 0x2E756AC VA: 0x2E756AC
	private void SetFeatureDesc(WeaponSkinFeature featureId) { }

	[IDTag(2)]
	// RVA: 0x2E758C8 Offset: 0x2E758C8 VA: 0x2E758C8
	private void SetFeatureDesc(EFinalShotFeature featureId) { }

	// RVA: 0x2E75944 Offset: 0x2E75944 VA: 0x2E75944
	private void SelectFirstTab() { }

	// RVA: 0x2E70D34 Offset: 0x2E70D34 VA: 0x2E70D34
	private void HideAll() { }

	// RVA: 0x2E71F10 Offset: 0x2E71F10 VA: 0x2E71F10
	private void InitWeaponSkinPrivilegeItem() { }

	// RVA: 0x2E72B74 Offset: 0x2E72B74 VA: 0x2E72B74
	private void RefreshWebViewBtn() { }

	// RVA: 0x2E75B30 Offset: 0x2E75B30 VA: 0x2E75B30
	private void ShowScopeSelector(uint weaponSkinId) { }

	// RVA: 0x2E75A4C Offset: 0x2E75A4C VA: 0x2E75A4C
	private void HideScopeSelector() { }

	// RVA: 0x2E75FFC Offset: 0x2E75FFC VA: 0x2E75FFC
	private void OnScopeTypeSelected(uint scopeAttachmentId) { }

	// RVA: 0x2E75E78 Offset: 0x2E75E78 VA: 0x2E75E78
	private static List<uint> BuildScopeListForSightReskin(uint weaponSkinId) { }

	// RVA: 0x2E76120 Offset: 0x2E76120 VA: 0x2E76120
	public void SetMagnifierStateDefault() { }

	[IDTag(1)]
	// RVA: 0x2E761E8 Offset: 0x2E761E8 VA: 0x2E761E8
	public void RefreshMagnifier(WeaponSkinFeature featureID) { }

	[IDTag(0)]
	// RVA: 0x2E754AC Offset: 0x2E754AC VA: 0x2E754AC
	public void RefreshMagnifier(bool isBelow = false) { }

	// RVA: 0x2E7225C Offset: 0x2E7225C VA: 0x2E7225C
	private void InitSwitchButton() { }

	// RVA: 0x2E72520 Offset: 0x2E72520 VA: 0x2E72520
	private void RefreshAvatarSwitchIcon() { }

	// RVA: 0x2E71DC8 Offset: 0x2E71DC8 VA: 0x2E71DC8
	private void RefreshBGVFX() { }

	// RVA: 0x2E771EC Offset: 0x2E771EC VA: 0x2E771EC
	private void UpdatePreviewUIState(int wpSKinFeature) { }

	// RVA: 0x2E77350 Offset: 0x2E77350 VA: 0x2E77350
	public void RefreshPreviewComponent(int weaponFeatureID) { }

	// RVA: 0x2E7748C Offset: 0x2E7748C VA: 0x2E7748C
	public void RefreshPreviewComponentForFinalShot(int finalShotFeatureID) { }

	// RVA: 0x2E77528 Offset: 0x2E77528 VA: 0x2E77528
	public void SelectPrivilegeItem(int weaponFeatureID) { }

	// RVA: 0x2E776B0 Offset: 0x2E776B0 VA: 0x2E776B0
	public void SelectClothPrivilegeItem(uint triggerID) { }

	// RVA: 0x2E71950 Offset: 0x2E71950 VA: 0x2E71950
	private void RefreshBG() { }

	// RVA: 0x2E77840 Offset: 0x2E77840 VA: 0x2E77840
	private bool IsPrivilegeChange(uint skinId) { }

	// RVA: 0x2E779A0 Offset: 0x2E779A0 VA: 0x2E779A0
	private void OnFirstSwitchClick() { }

	// RVA: 0x2E77AB4 Offset: 0x2E77AB4 VA: 0x2E77AB4
	private void OnSecondSwitchClick() { }

	// RVA: 0x2E77BC8 Offset: 0x2E77BC8 VA: 0x2E77BC8
	private void OnThirdSwitchClick() { }

	// RVA: 0x2E77CDC Offset: 0x2E77CDC VA: 0x2E77CDC
	private void OnAvatarSwitchClick() { }

	// RVA: 0x2E77D68 Offset: 0x2E77D68 VA: 0x2E77D68
	private void OnWebGuideBtnClick() { }

	// RVA: 0x2E77F90 Offset: 0x2E77F90 VA: 0x2E77F90
	private void OnMagnifierClick() { }

	// RVA: 0x2E780F4 Offset: 0x2E780F4 VA: 0x2E780F4
	private void OnFinishMoveJumpBtnClick() { }

	// RVA: 0x2E782DC Offset: 0x2E782DC VA: 0x2E782DC Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2E78584 Offset: 0x2E78584 VA: 0x2E78584 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2E785F4 Offset: 0x2E785F4 VA: 0x2E785F4
	private void OnApplicationPauseEvent(bool pause) { }

	// RVA: 0x2E78718 Offset: 0x2E78718 VA: 0x2E78718 Slot: 80
	protected virtual void LogOnUIDestroy() { }

	// RVA: 0x2E78858 Offset: 0x2E78858 VA: 0x2E78858
	public void .ctor() { }

	// RVA: 0x2E788E4 Offset: 0x2E788E4 VA: 0x2E788E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E788EC Offset: 0x2E788EC VA: 0x2E788EC
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x2E788F4 Offset: 0x2E788F4 VA: 0x2E788F4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2E788FC Offset: 0x2E788FC VA: 0x2E788FC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2E78904 Offset: 0x2E78904 VA: 0x2E78904
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2E7890C Offset: 0x2E7890C VA: 0x2E7890C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2E78914 Offset: 0x2E78914 VA: 0x2E78914
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SelectFirstTabCor>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19960
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIChangeWeaponPreviewMainController <>4__this; // 0x20
	private int <waitedFrames>5__2; // 0x28
	private UIMaleAvatar <avatar>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2E7482C Offset: 0x2E7482C VA: 0x2E7482C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2E7891C Offset: 0x2E7891C VA: 0x2E7891C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2E78920 Offset: 0x2E78920 VA: 0x2E78920 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2E78B04 Offset: 0x2E78B04 VA: 0x2E78B04 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2E78B0C Offset: 0x2E78B0C VA: 0x2E78B0C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2E78B4C Offset: 0x2E78B4C VA: 0x2E78B4C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
