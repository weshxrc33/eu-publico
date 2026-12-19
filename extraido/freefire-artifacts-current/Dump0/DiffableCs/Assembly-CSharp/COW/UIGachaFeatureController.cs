// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaFeatureController : UIPreviewPopUpWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20900
{

	// Fields
	public static bool IsOpen; // 0x0
	private UIGachaFeatureView m_View; // 0x118
	private Transform m_FeatureSubTrans; // 0x120
	private GameObject m_GroundShadow; // 0x128
	private CSSharedItemData m_Data; // 0x130
	private GachaLuckyData m_GachaLuckyData; // 0x138
	private UIGachaFeatureLuckyController m_GachaFeatureLuckyController; // 0x140
	private bool m_WeaponCGCanRotate; // 0x148
	private UI2dCommonController m_2dPreviewitem; // 0x150
	private UIQuickMessagePreviewController m_QuickMessagePreviewCtrl; // 0x158
	private Texture2D m_BgTerxture; // 0x160
	private Texture m_DefaultBgTexture; // 0x168
	private bool m_DefaultBgTextureCached; // 0x170
	private ItemUtil.ItemShareType m_ShareType; // 0x174
	private UINewDownloadInfoController m_Downloader; // 0x178
	private bool m_IsABReady; // 0x180
	private const float SHRINK_ICON_SIZE_RATIO = 0.8;
	private UIModelVirtualBrand m_ModelVirtualBrand; // 0x188
	private bool m_ShowFeatureHasDone; // 0x190
	private bool m_AnimPaused; // 0x191
	private GameObject m_BGUIFX; // 0x198
	private bool m_IsGacha; // 0x1A0
	private uint m_GachaID; // 0x1A4
	private bool m_IsSuperEmote; // 0x1A8
	private FrontEndPreviewPrivilegeContextAdapter m_EvoGunPrivilegeContextAdapter; // 0x1B0
	private bool m_EnableEvoGunPrivilegePreview; // 0x1B8
	private UIGachaFeatureController.GachaEvoGunPrivilegeInteractionHost m_EvoGunPrivilegeInteractionHost; // 0x1C0
	private UIEvoGunPrivilegeTimelineController m_EvoGunPrivilegeTimelineController; // 0x1C8
	private UIEVOGunPrivilegeUpgradeAttributeController m_EvoGunPrivilegePropertyController; // 0x1D0
	private UIEvoGunPrivilegeUnlockAbilityController m_EvoGunPrivilegeSkillController; // 0x1D8
	private UIEvoGunKillCountController m_EvoGunKillCountController; // 0x1E0
	private UIScopeSelectController m_EvoGunScopeSelectController; // 0x1E8
	private UISightReskinCommonController m_EvoGunSightReskinController; // 0x1F0
	private EvoGunPrivilegeSelection m_EvoGunPrivilegeSelection; // 0x1F8
	private bool m_CanRotateEvoGunWeapon; // 0x200
	private uint m_EvoGunSelectedScopeId; // 0x204
	private uint m_EvoGunEntranceUIDelayTicket; // 0x208
	private bool m_IsEvoGunEntranceUIHidden; // 0x20C
	private bool m_WaitingEvoGunEntrancePreview; // 0x20D
	private readonly List<GameObject> m_EvoGunEntranceHiddenUI; // 0x210
	private uint m_LaunchTagID; // 0x218
	private uint m_LaunchTagSerialNumber; // 0x21C
	private bool m_IsCommonLaunchTag; // 0x220
	private bool m_LaunchTagResReady; // 0x221
	private UILaunchTagShowController m_LaunchTagShowCtrl; // 0x228
	private uint m_AsyncLoadPetTicket; // 0x230
	private bool m_IsGrenade; // 0x234
	private bool m_IsFinalShot; // 0x235
	private bool m_HasInitFinalShotUI; // 0x236
	private GameObject m_FinalShotBooyahUI; // 0x238
	private UIMaleAvatar m_PausedPreviewAvatar; // 0x240
	private GameObject m_PausedPreviewModelRoot; // 0x248
	private readonly List<AvatarTimelineSync> m_PausedPreviewAvatarTimelineSyncs; // 0x250
	private const uint DAPP_ITEM_ID = 277173009;
	private const uint DAPP_ITEM_ID_2 = 281432849;
	private GameObject m_LuckyVFX; // 0x258
	private bool m_HasSendLuckyLog; // 0x260
	private static readonly Vector3 LuckyContainerContentOffset; // 0x4
	private static readonly string Anim_Purple_Enter; // 0x10
	private static readonly string Anim_Purple_Skip; // 0x18
	private static readonly string Anim_Purple_Loop; // 0x20
	private static readonly string Anim_Orange_Enter; // 0x28
	private static readonly string Anim_Orange_Skip; // 0x30
	private static readonly string Anim_Orange_Loop; // 0x38
	private static readonly string Anim_Red_Enter; // 0x40
	private static readonly string Anim_Red_Skip; // 0x48
	private static readonly string Anim_Red_Loop; // 0x50
	private static readonly string Anim_Purple_Enter_LaunchTag; // 0x58
	private static readonly string Anim_Purple_Loop_LaunchTag; // 0x60
	private static readonly string Anim_Orange_Enter_LaunchTag; // 0x68
	private static readonly string Anim_Orange_Loop_LaunchTag; // 0x70
	private static readonly string Anim_Red_Enter_LaunchTag; // 0x78
	private static readonly string Anim_Red_Loop_LaunchTag; // 0x80
	private static readonly string Anim_LaunchTagSp; // 0x88
	private static readonly string Anim_LaunchTagCommon; // 0x90
	public Action m_CloseAction; // 0x268
	private Camera m_CaptureDepthCamera; // 0x270
	private float m_OriginalCaptureDepth; // 0x278
	private const int CaptureCameraRetryFrames = 180;
	private Coroutine m_CaptureCameraRetry; // 0x280
	private Camera m_CaptureCamera; // 0x288
	private Camera m_PreviousCaptureCamera; // 0x290
	private bool m_UsingPreviewComponent; // 0x298

	// Properties
	private bool ShowLaunchTag { get; }

	// Methods

	// RVA: 0x32CCB08 Offset: 0x32CCB08 VA: 0x32CCB08
	private bool get_ShowLaunchTag() { }

	// RVA: 0x32CCB68 Offset: 0x32CCB68 VA: 0x32CCB68 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x32CCBC8 Offset: 0x32CCBC8 VA: 0x32CCBC8 Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x32CCC30 Offset: 0x32CCC30 VA: 0x32CCC30
	public Transform GetKillNotifyContainer() { }

	// RVA: 0x32CCCA8 Offset: 0x32CCCA8 VA: 0x32CCCA8
	private static bool IsEmoteWithAnimationCamera(CSSharedItemData data) { }

	// RVA: 0x32CCE08 Offset: 0x32CCE08 VA: 0x32CCE08 Slot: 110
	public override UIFrontEndPreviewController GetFrontEndPreviewUIController() { }

	// RVA: 0x32CCEFC Offset: 0x32CCEFC VA: 0x32CCEFC
	public static ResourceID GetResourceID() { }

	// RVA: 0x32CCFA8 Offset: 0x32CCFA8 VA: 0x32CCFA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32CDB98 Offset: 0x32CDB98 VA: 0x32CDB98
	private void OnCaptureStarted(bool success, string message) { }

	// RVA: 0x32CDD1C Offset: 0x32CDD1C VA: 0x32CDD1C
	private void OnCaptureStopped(bool success, string message) { }

	// RVA: 0x32CDE80 Offset: 0x32CDE80 VA: 0x32CDE80
	private void OnClothPreviewCameraChanged(FrontEndPreviewComponent preview) { }

	// RVA: 0x32CDF00 Offset: 0x32CDF00 VA: 0x32CDF00
	private void UnregisterCaptureEvents() { }

	// RVA: 0x32CDC28 Offset: 0x32CDC28 VA: 0x32CDC28
	private void UpdateCaptureDepth() { }

	[IteratorStateMachine]
	// RVA: 0x32CE4B0 Offset: 0x32CE4B0 VA: 0x32CE4B0
	private IEnumerator RetryCaptureCameras() { }

	// RVA: 0x32CE428 Offset: 0x32CE428 VA: 0x32CE428
	private void StopCaptureCameraRetry() { }

	// RVA: 0x32CE0C0 Offset: 0x32CE0C0 VA: 0x32CE0C0
	private bool TryUpdateCaptureDepth() { }

	// RVA: 0x32CE6B8 Offset: 0x32CE6B8 VA: 0x32CE6B8
	private bool TryGetCaptureDepth(Camera animationCamera, out float captureDepth) { }

	// RVA: 0x32CE564 Offset: 0x32CE564 VA: 0x32CE564
	private void RestoreCaptureDepth() { }

	// RVA: 0x32CE65C Offset: 0x32CE65C VA: 0x32CE65C
	private void RequestFeatureCaptureCamera() { }

	// RVA: 0x32CDDB8 Offset: 0x32CDDB8 VA: 0x32CDDB8
	private void ReleaseFeatureCaptureCamera() { }

	// RVA: 0x32CEA9C Offset: 0x32CEA9C VA: 0x32CEA9C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x32CDA84 Offset: 0x32CDA84 VA: 0x32CDA84
	private void InitButtonBg() { }

	// RVA: 0x32CED24 Offset: 0x32CED24 VA: 0x32CED24
	public void ShowELSButtonBg() { }

	// RVA: 0x32CEE38 Offset: 0x32CEE38 VA: 0x32CEE38
	public void ShowNB2ButtonBg() { }

	// RVA: 0x32CEF4C Offset: 0x32CEF4C VA: 0x32CEF4C
	private void RefreshThemeButtonBg() { }

	// RVA: 0x32CF03C Offset: 0x32CF03C VA: 0x32CF03C
	public void ShowLaunchTagFeatureView(uint itemID, ItemUtil.ItemShareType shareType, GachaLuckyData gachaLuckyData, uint launchTagSeriesNumber = 520093696, bool isGacha = false, uint chestID = 0) { }

	// RVA: 0x32CF92C Offset: 0x32CF92C VA: 0x32CF92C
	private void TryShowScreenShotCDNBg() { }

	// RVA: 0x32CFDF0 Offset: 0x32CFDF0 VA: 0x32CFDF0
	private void TryHideScreenShotCDNBg() { }

	// RVA: 0x32CFD64 Offset: 0x32CFD64 VA: 0x32CFD64
	private void SetPreviewCameraVisible(bool visible) { }

	// RVA: 0x32CF4D4 Offset: 0x32CF4D4 VA: 0x32CF4D4
	public void ShowFeatureView(uint itemID, ItemUtil.ItemShareType shareType, GachaLuckyData gachaLuckyData, bool isGacha = false, uint chestID = 0) { }

	// RVA: 0x32D1014 Offset: 0x32D1014 VA: 0x32D1014
	private void LoadCongratulation() { }

	// RVA: 0x32CFEE8 Offset: 0x32CFEE8 VA: 0x32CFEE8
	private void RefreshBg() { }

	// RVA: 0x32D09B8 Offset: 0x32D09B8 VA: 0x32D09B8
	private bool IsEvoGunFeature() { }

	// RVA: 0x32D2FF0 Offset: 0x32D2FF0 VA: 0x32D2FF0
	private bool TryRefreshEvoGunBg() { }

	// RVA: 0x32D2ED8 Offset: 0x32D2ED8 VA: 0x32D2ED8
	private void CacheDefaultBgTexture() { }

	// RVA: 0x32D35EC Offset: 0x32D35EC VA: 0x32D35EC
	private void RestoreDefaultBgTexture() { }

	// RVA: 0x32D1288 Offset: 0x32D1288 VA: 0x32D1288
	private void TryPreDownloadScreenShotBg() { }

	// RVA: 0x32D3764 Offset: 0x32D3764 VA: 0x32D3764
	private bool CanUsePreviewComponent() { }

	// RVA: 0x32D3A38 Offset: 0x32D3A38 VA: 0x32D3A38
	private void CreateFeatureByPreviewComponent() { }

	// RVA: 0x32D3B34 Offset: 0x32D3B34 VA: 0x32D3B34
	private void TryCreateFinalShotBooyahUI() { }

	// RVA: 0x32D422C Offset: 0x32D422C VA: 0x32D422C
	private void EnsureFinalShotBooyahUIActive() { }

	// RVA: 0x32D43D0 Offset: 0x32D43D0 VA: 0x32D43D0
	private void ShowPreviewByPreviewComponent(Action show3DItemCallback, bool skipWeaponAnim = false) { }

	// RVA: 0x32D4700 Offset: 0x32D4700 VA: 0x32D4700
	private void CreateFeature() { }

	// RVA: 0x32D4FDC Offset: 0x32D4FDC VA: 0x32D4FDC
	private void ShowEvoGunPrivilegeTimeline() { }

	// RVA: 0x32D5664 Offset: 0x32D5664 VA: 0x32D5664
	private void HideEvoGunPrivilegeTimeline() { }

	// RVA: 0x32D5530 Offset: 0x32D5530 VA: 0x32D5530
	private static bool HasEvoGunPrivilegeTimelineItem(EvoGunPrivilegeTimelineData timelineData) { }

	// RVA: 0x32D0C0C Offset: 0x32D0C0C VA: 0x32D0C0C
	private void ClearEvoGunPrivilegePreview() { }

	// RVA: 0x32D5A90 Offset: 0x32D5A90 VA: 0x32D5A90
	private void OnEvoGunPrivilegeSelected(EvoGunPrivilegeSelection selection) { }

	// RVA: 0x32D5DB0 Offset: 0x32D5DB0 VA: 0x32D5DB0
	private void ShowEvoGunPrivilegeTip() { }

	// RVA: 0x32D6050 Offset: 0x32D6050 VA: 0x32D6050
	private void ShowEvoGunKillCount(EvoGunPrivilegeItemData itemData) { }

	// RVA: 0x32D6300 Offset: 0x32D6300 VA: 0x32D6300
	private void ShowEvoGunPrivilegeDetail(EvoGunPrivilegeItemData itemData) { }

	// RVA: 0x32D6E00 Offset: 0x32D6E00 VA: 0x32D6E00
	private void ShowEvoGunQuickSwitchDetail(EvoGunPrivilegeItemData itemData) { }

	// RVA: 0x32D6BFC Offset: 0x32D6BFC VA: 0x32D6BFC
	private void ShowEvoGunCustomizeDetail(EvoGunPrivilegeItemData itemData) { }

	// RVA: 0x32D68F8 Offset: 0x32D68F8 VA: 0x32D68F8
	private void ShowEvoGunScopeSelector(uint weaponSkinId) { }

	// RVA: 0x32D7028 Offset: 0x32D7028 VA: 0x32D7028
	private void OnEvoGunScopeSelected(uint scopeId) { }

	// RVA: 0x32D5804 Offset: 0x32D5804 VA: 0x32D5804
	private void HideEvoGunPrivilegeDetail() { }

	// RVA: 0x32D71A0 Offset: 0x32D71A0 VA: 0x32D71A0
	private static void HideEvoGunPrivilegeDetailController(UIBaseController controller, Transform container) { }

	// RVA: 0x32D6C74 Offset: 0x32D6C74 VA: 0x32D6C74
	private void OnEvoGunPrivilegeDetailControlSelected(EVOGunUIPrivilegeType type, int index) { }

	// RVA: 0x32D6738 Offset: 0x32D6738 VA: 0x32D6738
	private void PreviewEvoGunPrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle) { }

	// RVA: 0x32D711C Offset: 0x32D711C VA: 0x32D711C
	private void SetEvoGunSightReskinScope(uint scopeId) { }

	// RVA: 0x32D72F8 Offset: 0x32D72F8 VA: 0x32D72F8
	private void RefreshEvoGunSightReskinView(uint weaponSkinId, uint scopeAttachmentId, bool useSpecialSightReskin) { }

	// RVA: 0x32D59AC Offset: 0x32D59AC VA: 0x32D59AC
	private void HideEvoGunSightReskinView() { }

	// RVA: 0x32D6E9C Offset: 0x32D6E9C VA: 0x32D6E9C
	private static List<uint> BuildEvoGunScopeList(uint weaponSkinId) { }

	// RVA: 0x32D7518 Offset: 0x32D7518 VA: 0x32D7518
	private void OnShowFeature() { }

	// RVA: 0x32D29C4 Offset: 0x32D29C4 VA: 0x32D29C4
	private bool ShouldWaitForEvoGunEntranceTimeline() { }

	// RVA: 0x32D84C4 Offset: 0x32D84C4 VA: 0x32D84C4
	private void OnEvoGunEntrancePreviewCreated() { }

	// RVA: 0x32D854C Offset: 0x32D854C VA: 0x32D854C
	private bool TryHideUIForEvoGunEntranceTimeline() { }

	// RVA: 0x32D89A4 Offset: 0x32D89A4 VA: 0x32D89A4
	private void OnEvoGunEntranceWeaponRotateStateChanged(bool canRotate, bool _) { }

	// RVA: 0x32D8918 Offset: 0x32D8918 VA: 0x32D8918
	private void CompleteEvoGunEntranceUI() { }

	// RVA: 0x32D8368 Offset: 0x32D8368 VA: 0x32D8368
	private void RefreshFeatureActionButtons() { }

	// RVA: 0x32D2BA4 Offset: 0x32D2BA4 VA: 0x32D2BA4
	private void HideUIForEvoGunEntrance() { }

	// RVA: 0x32D8AC4 Offset: 0x32D8AC4 VA: 0x32D8AC4
	private void CacheAndHideEvoGunEntranceUI(GameObject target) { }

	// RVA: 0x32D8C48 Offset: 0x32D8C48 VA: 0x32D8C48
	private void RestoreUIAfterEvoGunEntrance() { }

	// RVA: 0x32D0AEC Offset: 0x32D0AEC VA: 0x32D0AEC
	private void CancelEvoGunEntranceUIDelay(bool restoreUI) { }

	// RVA: 0x32D7B48 Offset: 0x32D7B48 VA: 0x32D7B48
	private void ShowGachaLuckyView() { }

	// RVA: 0x32D0D7C Offset: 0x32D0D7C VA: 0x32D0D7C
	private void SetGotNewContentLuckyOffset(bool hasLucky) { }

	// RVA: 0x32D8DC8 Offset: 0x32D8DC8 VA: 0x32D8DC8
	private void SetGotNewContentVisible(bool visible) { }

	// RVA: 0x32D21C0 Offset: 0x32D21C0 VA: 0x32D21C0
	private void ShowGachaLuckyEnterVFX() { }

	// RVA: 0x32D7EBC Offset: 0x32D7EBC VA: 0x32D7EBC
	private void TryShowLuckyWheelShareInfo() { }

	// RVA: 0x32D80F4 Offset: 0x32D80F4 VA: 0x32D80F4
	private void TryShowAvatarInfo() { }

	// RVA: 0x32D8F48 Offset: 0x32D8F48 VA: 0x32D8F48
	private void TryGetFrontEndPreviewFeatureTargets(out UIMaleAvatar avatar, out GameObject modelRoot) { }

	// RVA: 0x32D3998 Offset: 0x32D3998 VA: 0x32D3998
	private bool Is2DCollectionItem() { }

	// RVA: 0x32D4888 Offset: 0x32D4888 VA: 0x32D4888
	private void SetupNonPreviewFeatureItemUI() { }

	// RVA: 0x32D2444 Offset: 0x32D2444 VA: 0x32D2444
	private void RefreshDownloader() { }

	// RVA: 0x32D0F10 Offset: 0x32D0F10 VA: 0x32D0F10
	private bool CheckItemABReady(uint itemID) { }

	// RVA: 0x32D95F4 Offset: 0x32D95F4 VA: 0x32D95F4
	private void OnFeatureModelCreated() { }

	// RVA: 0x32D9698 Offset: 0x32D9698 VA: 0x32D9698
	private bool IsNeedDisablePauseReplayItem(uint itemid) { }

	[IDTag(1)]
	// RVA: 0x32D8244 Offset: 0x32D8244 VA: 0x32D8244
	private void EnablePauseReplay() { }

	[IDTag(0)]
	// RVA: 0x32D9724 Offset: 0x32D9724 VA: 0x32D9724
	private bool EnablePauseReplay(uint itemid) { }

	// RVA: 0x32D9B34 Offset: 0x32D9B34 VA: 0x32D9B34
	private void OnOKBtnClick() { }

	// RVA: 0x32CC5F8 Offset: 0x32CC5F8 VA: 0x32CC5F8
	public void OnShareBtnClick() { }

	// RVA: 0x32D9B98 Offset: 0x32D9B98 VA: 0x32D9B98
	private void OnScreenShotClose() { }

	// RVA: 0x32D9CC4 Offset: 0x32D9CC4 VA: 0x32D9CC4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x32D9DC8 Offset: 0x32D9DC8 VA: 0x32D9DC8 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x32D1440 Offset: 0x32D1440 VA: 0x32D1440
	private void SetShareUIVisiable(bool isScreenShot) { }

	// RVA: 0x32D9E4C Offset: 0x32D9E4C VA: 0x32D9E4C Slot: 75
	public override void OnNavigationBack() { }

	// RVA: 0x32DA114 Offset: 0x32DA114 VA: 0x32DA114 Slot: 102
	public override void RecoverPreview(bool needShowCurrentPreview = true) { }

	// RVA: 0x32DA190 Offset: 0x32DA190 VA: 0x32DA190 Slot: 103
	protected override void OnRecoverPreview() { }

	// RVA: 0x32D1EDC Offset: 0x32D1EDC VA: 0x32D1EDC
	private void AdjustBGScale() { }

	// RVA: 0x32DA3D8 Offset: 0x32DA3D8 VA: 0x32DA3D8
	private void ShowTagTable() { }

	// RVA: 0x32DA990 Offset: 0x32DA990 VA: 0x32DA990
	private void SetLeftLabels() { }

	// RVA: 0x32D1948 Offset: 0x32D1948 VA: 0x32D1948
	private void UpdateViewInfo() { }

	// RVA: 0x32DAB70 Offset: 0x32DAB70 VA: 0x32DAB70
	public void OnMaskClick() { }

	// RVA: 0x32DB034 Offset: 0x32DB034 VA: 0x32DB034
	private void OnPauseResumeBtnClick() { }

	// RVA: 0x32DB280 Offset: 0x32DB280 VA: 0x32DB280
	private void OnPauseResumeBtnClickByPreviewComponent() { }

	// RVA: 0x32DB4EC Offset: 0x32DB4EC VA: 0x32DB4EC
	private void PauseResumePreviewComponentTargets(bool pause) { }

	// RVA: 0x32DB728 Offset: 0x32DB728 VA: 0x32DB728
	private void PauseResumeAvatarEffectVFX(UIMaleAvatar avatar, bool pause) { }

	// RVA: 0x32DBAF8 Offset: 0x32DBAF8 VA: 0x32DBAF8
	private void ResumePausedFeatureResources() { }

	// RVA: 0x32DBCAC Offset: 0x32DBCAC VA: 0x32DBCAC
	private void OnReplayBtnClick() { }

	// RVA: 0x32DBDD8 Offset: 0x32DBDD8 VA: 0x32DBDD8
	private void OnReplayBtnClickByPreviewComponent() { }

	// RVA: 0x32DA4B0 Offset: 0x32DA4B0 VA: 0x32DA4B0
	public void ShowIPTag() { }

	// RVA: 0x32DA708 Offset: 0x32DA708 VA: 0x32DA708
	private void ShowVirtualBrandTag() { }

	// RVA: 0x32D3DAC Offset: 0x32D3DAC VA: 0x32D3DAC
	private void ChangeLayer(Transform trans, string targetLayer) { }

	// RVA: 0x32D2824 Offset: 0x32D2824 VA: 0x32D2824
	private void ChangeNewCollectionTipsBoxLayer(string layer) { }

	// RVA: 0x32D4790 Offset: 0x32D4790 VA: 0x32D4790
	private void Destroy3DModel() { }

	// RVA: 0x32DBF30 Offset: 0x32DBF30 VA: 0x32DBF30 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x32DC164 Offset: 0x32DC164 VA: 0x32DC164 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x32DC3F4 Offset: 0x32DC3F4 VA: 0x32DC3F4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x32DC54C Offset: 0x32DC54C VA: 0x32DC54C Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x32DC5E8 Offset: 0x32DC5E8 VA: 0x32DC5E8 Slot: 113
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x32DC7D8 Offset: 0x32DC7D8 VA: 0x32DC7D8 Slot: 114
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x32D1658 Offset: 0x32D1658 VA: 0x32D1658
	private void CreateShadow(uint itemID) { }

	[IteratorStateMachine]
	// RVA: 0x32CD9D0 Offset: 0x32CD9D0 VA: 0x32CD9D0
	private IEnumerator IEChangeBtnLayer() { }

	// RVA: 0x32DC864 Offset: 0x32DC864 VA: 0x32DC864
	private void OnOptionalDownloadPopWindowClose() { }

	// RVA: 0x32D8A40 Offset: 0x32D8A40 VA: 0x32D8A40
	private bool NeedHideShareBtn() { }

	// RVA: 0x32D1FC8 Offset: 0x32D1FC8 VA: 0x32D1FC8
	private void RefreshTakePhotoBtn() { }

	// RVA: 0x32DC934 Offset: 0x32DC934 VA: 0x32DC934
	private void OnGotoPhotoBtnClick() { }

	// RVA: 0x32D38C8 Offset: 0x32D38C8 VA: 0x32D38C8
	private bool IsVoicePackageItem(uint itemId) { }

	// RVA: 0x32D90B0 Offset: 0x32D90B0 VA: 0x32D90B0
	private void CreateQuickMessagePreview() { }

	// RVA: 0x32DD0AC Offset: 0x32DD0AC VA: 0x32DD0AC
	private Vector3 GetVoicePackagePreviewScale() { }

	// RVA: 0x32DCA60 Offset: 0x32DCA60 VA: 0x32DCA60
	private Color[] VoicePackageParseColorSet(string colorStr) { }

	// RVA: 0x32DCD30 Offset: 0x32DCD30 VA: 0x32DCD30
	private Color VoicePackageParseColor(string colorStr) { }

	// RVA: 0x32DCC18 Offset: 0x32DCC18 VA: 0x32DCC18
	private string VoicePackageGetCDNLink(int itemIdsCount, string item_cdn_link, string bundle_cdn_link) { }

	// RVA: 0x32DCF98 Offset: 0x32DCF98 VA: 0x32DCF98
	private string VoicePackageGetDefaultCDNLink(bool isSingleItem) { }

	// RVA: 0x32DD180 Offset: 0x32DD180 VA: 0x32DD180
	public void .ctor() { }

	// RVA: 0x32DD26C Offset: 0x32DD26C VA: 0x32DD26C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x32DD584 Offset: 0x32DD584 VA: 0x32DD584
	private void <RefreshBg>b__114_0() { }

	[CompilerGenerated]
	// RVA: 0x32DD5BC Offset: 0x32DD5BC VA: 0x32DD5BC
	private void <RefreshBg>b__114_1() { }

	[CompilerGenerated]
	// RVA: 0x32DD628 Offset: 0x32DD628 VA: 0x32DD628
	private void <TryRefreshEvoGunBg>b__116_0() { }

	[CompilerGenerated]
	// RVA: 0x32DD660 Offset: 0x32DD660 VA: 0x32DD660
	private void <TryHideUIForEvoGunEntranceTimeline>b__151_0() { }

	// RVA: 0x32DD668 Offset: 0x32DD668 VA: 0x32DD668
	public UIFrontEndPreviewController <>iFixBaseProxy_GetFrontEndPreviewUIController() { }

	// RVA: 0x32DD670 Offset: 0x32DD670 VA: 0x32DD670
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32DD678 Offset: 0x32DD678 VA: 0x32DD678
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x32DD680 Offset: 0x32DD680 VA: 0x32DD680
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x32DD688 Offset: 0x32DD688 VA: 0x32DD688
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x32DD690 Offset: 0x32DD690 VA: 0x32DD690
	public void <>iFixBaseProxy_OnNavigationBack() { }

	// RVA: 0x32DD698 Offset: 0x32DD698 VA: 0x32DD698
	public void <>iFixBaseProxy_RecoverPreview(bool P0) { }

	// RVA: 0x32DD6A0 Offset: 0x32DD6A0 VA: 0x32DD6A0
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x32DD6A8 Offset: 0x32DD6A8 VA: 0x32DD6A8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x32DD6B0 Offset: 0x32DD6B0 VA: 0x32DD6B0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x32DD6B8 Offset: 0x32DD6B8 VA: 0x32DD6B8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x32DD6C0 Offset: 0x32DD6C0 VA: 0x32DD6C0
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class GachaEvoGunPrivilegeInteractionHost : IEvoGunPrivilegeInteractionHost // TypeDefIndex: 20896
{

	// Fields
	private readonly UIGachaFeatureController m_Owner; // 0x10

	// Methods

	// RVA: 0x32DD6C8 Offset: 0x32DD6C8 VA: 0x32DD6C8
	public void .ctor(UIGachaFeatureController owner) { }

	// RVA: 0x32DD6FC Offset: 0x32DD6FC VA: 0x32DD6FC Slot: 4
	public void OnPrivilegeSelected(EvoGunPrivilegeSelection selection) { }

	// RVA: 0x32DD7F0 Offset: 0x32DD7F0 VA: 0x32DD7F0 Slot: 5
	public void OnPrivilegeDetailControlSelected(EVOGunUIPrivilegeType type, int index) { }

	// RVA: 0x32DD8F0 Offset: 0x32DD8F0 VA: 0x32DD8F0 Slot: 6
	public void PreviewPrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle) { }

	// RVA: 0x32DDA0C Offset: 0x32DDA0C VA: 0x32DDA0C Slot: 7
	public void SetSightReskinScope(uint scopeId) { }

	// RVA: 0x32DDB00 Offset: 0x32DDB00 VA: 0x32DDB00 Slot: 8
	public void OpenCustomizePrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass168_0 // TypeDefIndex: 20897
{

	// Fields
	public UIGachaFeatureController <>4__this; // 0x10
	public List<ResourceID> needDownloadResList; // 0x18
	public CSSharedItemData itemData; // 0x20

	// Methods

	// RVA: 0x32DDB78 Offset: 0x32DDB78 VA: 0x32DDB78
	public void .ctor() { }

	// RVA: 0x32DDB80 Offset: 0x32DDB80 VA: 0x32DDB80
	internal void <RefreshDownloader>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEChangeBtnLayer>d__207 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20898
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaFeatureController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32DDDB8 Offset: 0x32DDDB8 VA: 0x32DDDB8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32DDDE4 Offset: 0x32DDDE4 VA: 0x32DDDE4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32DDDE8 Offset: 0x32DDDE8 VA: 0x32DDDE8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32DDF1C Offset: 0x32DDF1C VA: 0x32DDF1C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32DDF24 Offset: 0x32DDF24 VA: 0x32DDF24 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32DDF64 Offset: 0x32DDF64 VA: 0x32DDF64 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RetryCaptureCameras>d__94 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20899
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaFeatureController <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32DDF6C Offset: 0x32DDF6C VA: 0x32DDF6C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32DDF98 Offset: 0x32DDF98 VA: 0x32DDF98 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32DDF9C Offset: 0x32DDF9C VA: 0x32DDF9C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32DE0BC Offset: 0x32DE0BC VA: 0x32DE0BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32DE0C4 Offset: 0x32DE0C4 VA: 0x32DE0C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32DE104 Offset: 0x32DE104 VA: 0x32DE104 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
