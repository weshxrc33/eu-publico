// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISparkPetAvatarWindowController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19167
{

	// Fields
	private UIModelSparkPet m_ModelSparkPet; // 0xB0
	private UIModelSparkPetTest m_ModelSparkPetTest; // 0xB8
	private UIModelUser m_ModelUser; // 0xC0
	private UISparkPetAvatarWindowView m_View; // 0xC8
	private UISparkPetAvatar m_SparkPetAvatar; // 0xD0
	private UISparkPetAvatar m_CollabSparkPetAvatar; // 0xD8
	private UISparkPetDragDropItem m_DragDropItem; // 0xE0
	private UISparkPetDragDropItem m_CollabDragDropItem; // 0xE8
	private UISparkPetRaycastDragHandler m_RaycastDragHandler; // 0xF0
	private UISparkPetRaycastDragHandler m_CollabRaycastDragHandler; // 0xF8
	private UISparkPetProfileController m_ProfileController; // 0x100
	private UISparkPetDialogueController m_PetDialogueController; // 0x108
	private UISparkPetDialogueLobbyController m_PetDialogueLobbyController; // 0x110
	private UISparkPetBubbleController m_PetBubbleController; // 0x118
	private UISparkPetBubbleController m_CollabPetBubbleController; // 0x120
	private UISparkPetCosmeticVaultController m_PetCosmeticVaultController; // 0x128
	private bool m_IsSparkCollabInviteBubbleShowing; // 0x130
	private UIRoot m_UIRoot; // 0x138
	private Coroutine m_BoomVFXCoroutine; // 0x140
	private ESparkPetPopType m_SparkPetPopType; // 0x148
	private Camera m_UICamera; // 0x150
	private uint m_AsyncCreateSparkPetTicket; // 0x158
	private uint m_AsyncCreateBuddySparkPetTicket; // 0x15C
	private bool m_DelayCreateCollabSparkPet; // 0x160
	private ESparkAvatarOrigin m_ESparkAvatarOrigin; // 0x164
	private OtherSparkPetCreateParams m_OtherCreateParams; // 0x168
	private uint[] m_NeedToClaimAwards; // 0x170
	private bool m_IsFirstCreate; // 0x178
	private uint m_DailyFirstLoginDialogueDelayCall; // 0x17C
	private uint m_CollabBubblePosDelayCall; // 0x180
	private bool m_SetSnapTarget; // 0x184
	private bool m_NeedShowSecondExtinguishedDialogue; // 0x185
	private bool m_IsCoveredByPopup; // 0x186
	private bool m_IsTakePhotoOpen; // 0x187
	private bool m_IsCameraInGameOpen; // 0x188
	private const float FALLBACK_UI_POSITION_X = 300;
	private const float FALLBACK_UI_POSITION_Y = 50;
	private const string SPARK_COLLAB_RETURN_REMIND_NEXT_AVAILABLE_TIME_KEY = "SparkCollabReturnRemindNextAvailableTime_{0}";
	private const string PREF_KEY_POS_X = "SparkPet_Position_NormalizedX";
	private const string PREF_KEY_POS_Y = "SparkPet_Position_NormalizedY";
	private string m_PlayAnimNameAfterCreate; // 0x190
	private UICommonGuideController m_StageEvolutionGuideCtrl; // 0x198
	private uint m_StageEvolutionGuideDelayCall; // 0x1A0
	private ESparkPetStage m_PendingEvolutionStage; // 0x1A4
	private uint m_FirstClaimGuideDelayCall; // 0x1A8
	private bool m_PendingFirstClaimGuide; // 0x1AC
	private bool m_FirstClaimGuideShown; // 0x1AD
	private UICommonGuideController m_FirstClaimGuideCtrl; // 0x1B0
	private const float VFX_STAGE_EVOLUTION_LIFETIME = 3;
	private VisualInstanceHolder m_StageEvolutionVFXHolder; // 0x1B8
	private UINewDownloadInfoController m_DownloadCtrl; // 0x1C0
	private bool m_IsPartialDownload; // 0x1C8
	private bool m_PendingDownloadRefresh; // 0x1C9
	private bool m_ShouldShowDownloadInfo; // 0x1CA
	private bool m_IsDownloadHiddenForScreenshot; // 0x1CB
	private bool m_IsBoomPlaying; // 0x1CC
	private bool m_WaitingBoomForRewards; // 0x1CD

	// Properties
	public ESparkPetPopType SparkPetPopType { get; }
	public bool IsPartialDownload { get; }

	// Methods

	// RVA: 0x2A698A8 Offset: 0x2A698A8 VA: 0x2A698A8
	public ESparkPetPopType get_SparkPetPopType() { }

	// RVA: 0x2A69908 Offset: 0x2A69908 VA: 0x2A69908
	public bool get_IsPartialDownload() { }

	// RVA: 0x2A69968 Offset: 0x2A69968 VA: 0x2A69968
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A69A1C Offset: 0x2A69A1C VA: 0x2A69A1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A6A520 Offset: 0x2A6A520 VA: 0x2A6A520
	public void CreateSelfSparkPet(bool isFirstCreate = false, string animName = "") { }

	// RVA: 0x2A6B198 Offset: 0x2A6B198 VA: 0x2A6B198
	public void CreateOther(uint sparkPetStage, uint collabSparkPetStage, uint[] appearanceItemIdsSelf, uint[] appearanceItemIdsCollab, EFriend.SparkState stateSelf, EFriend.SparkState stateCollab, uint selfLoginStreakDays = 0, uint collabLoginStreakDays = 0, uint colorIDSelf = 1, uint colorIDCollab = 1) { }

	// RVA: 0x2A6B760 Offset: 0x2A6B760 VA: 0x2A6B760
	private void CleanupSparkPetState() { }

	// RVA: 0x2A6BE84 Offset: 0x2A6BE84 VA: 0x2A6BE84 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2A6A3D8 Offset: 0x2A6A3D8 VA: 0x2A6A3D8
	private void CancelAsyncCreateSparkPet() { }

	// RVA: 0x2A6A47C Offset: 0x2A6A47C VA: 0x2A6A47C
	private void CancelAsyncCollabCreateSparkPet() { }

	// RVA: 0x2A6B0C0 Offset: 0x2A6B0C0 VA: 0x2A6B0C0
	private void ClearCreateTicketIfSyncCompleted(ref uint ticketField) { }

	// RVA: 0x2A6C258 Offset: 0x2A6C258 VA: 0x2A6C258
	private void OnSparkPetCreated(uint ticket, UISparkPetAvatar sparkPetAvatar, uint sparkAvatarType) { }

	// RVA: 0x2A6CAB8 Offset: 0x2A6CAB8 VA: 0x2A6CAB8
	private void ApplyInitialTransform(UISparkPetAvatar sparkPetAvatar, ESparkAvatarType avatarType) { }

	// RVA: 0x2A6EBB4 Offset: 0x2A6EBB4 VA: 0x2A6EBB4
	private void PlayDebugAnim() { }

	// RVA: 0x2A6E2D4 Offset: 0x2A6E2D4 VA: 0x2A6E2D4
	private void SetLoginDaysUI(uint sparkAvatarType) { }

	// RVA: 0x2A6E8A8 Offset: 0x2A6E8A8 VA: 0x2A6E8A8
	public void SetSparkUI(uint sparkAvatarType) { }

	// RVA: 0x2A6F634 Offset: 0x2A6F634 VA: 0x2A6F634
	private void ShowChooseTemperDialogue() { }

	// RVA: 0x2A6F920 Offset: 0x2A6F920 VA: 0x2A6F920
	private void ShowDailyLoginDialogue() { }

	// RVA: 0x2A70604 Offset: 0x2A70604 VA: 0x2A70604
	private void ShowExtinguishedDailyLoginDialogue() { }

	// RVA: 0x2A71108 Offset: 0x2A71108 VA: 0x2A71108
	private void OnExtinguishedFirstDialogueClose() { }

	// RVA: 0x2A70A0C Offset: 0x2A70A0C VA: 0x2A70A0C
	private void ShowExtinguishedSecondDialogue() { }

	// RVA: 0x2A71210 Offset: 0x2A71210 VA: 0x2A71210
	private void ShowAnimLoopDialogue(ESparkPetDialogueType dialogueType, string dialogueText) { }

	// RVA: 0x2A71178 Offset: 0x2A71178 VA: 0x2A71178
	private void OnDialogueCtrlClose() { }

	// RVA: 0x2A71650 Offset: 0x2A71650 VA: 0x2A71650
	private void OnBubbleClose(Vector3 boomVFXStartPos) { }

	// RVA: 0x2A71AB4 Offset: 0x2A71AB4 VA: 0x2A71AB4
	private void StartFlyVFX() { }

	// RVA: 0x2A71E3C Offset: 0x2A71E3C VA: 0x2A71E3C
	private void OnFlyVFXArcEnd(TweenPositionArc arc) { }

	// RVA: 0x2A6B994 Offset: 0x2A6B994 VA: 0x2A6B994
	private void StopFlyVFX() { }

	// RVA: 0x2A6BAC0 Offset: 0x2A6BAC0 VA: 0x2A6BAC0
	private void StopBoomVFX() { }

	// RVA: 0x2A71FF0 Offset: 0x2A71FF0 VA: 0x2A71FF0
	private void OnBubbleAwardsClaim() { }

	// RVA: 0x2A7210C Offset: 0x2A7210C VA: 0x2A7210C
	private void RequestClaimLevelAwardFromPending() { }

	// RVA: 0x2A7218C Offset: 0x2A7218C VA: 0x2A7218C
	private void ShowClaimLevelRewardsWnd() { }

	// RVA: 0x2A721E4 Offset: 0x2A721E4 VA: 0x2A721E4
	private void ShowClaimRewardThenLuckyDraw() { }

	// RVA: 0x2A72468 Offset: 0x2A72468 VA: 0x2A72468
	private void OnClaimRewardWndClosed() { }

	// RVA: 0x2A72340 Offset: 0x2A72340 VA: 0x2A72340
	private void ShowLuckyDrawWndIfNeeded() { }

	// RVA: 0x2A72064 Offset: 0x2A72064 VA: 0x2A72064
	private void PlayLevelUpVFX() { }

	// RVA: 0x2A71978 Offset: 0x2A71978 VA: 0x2A71978
	private void OnBoomStart(Vector3 boomVFXStartPos) { }

	[IteratorStateMachine]
	// RVA: 0x2A72560 Offset: 0x2A72560 VA: 0x2A72560
	private IEnumerator StartBoomVFx() { }

	// RVA: 0x2A715F8 Offset: 0x2A715F8 VA: 0x2A715F8
	private void ResetPopTipType() { }

	// RVA: 0x2A6F474 Offset: 0x2A6F474 VA: 0x2A6F474
	private void CloseChooseTemperDialogue() { }

	// RVA: 0x2A6F554 Offset: 0x2A6F554 VA: 0x2A6F554
	private void CloseLobbyDialogue() { }

	// RVA: 0x2A6D5C4 Offset: 0x2A6D5C4 VA: 0x2A6D5C4
	private void SetupRaycastDragHandler() { }

	// RVA: 0x2A72828 Offset: 0x2A72828 VA: 0x2A72828
	private void OnSparkPetRotateEnd() { }

	// RVA: 0x2A7260C Offset: 0x2A7260C VA: 0x2A7260C
	private void SetupSnapTarget() { }

	// RVA: 0x2A6DC84 Offset: 0x2A6DC84 VA: 0x2A6DC84
	private void SetupCollabRaycastDragHandler() { }

	// RVA: 0x2A72900 Offset: 0x2A72900 VA: 0x2A72900
	private void OnSelfSparkPetDragPositionChanged() { }

	// RVA: 0x2A72BE0 Offset: 0x2A72BE0 VA: 0x2A72BE0
	private void OnCollabSparkPetPositionChanged() { }

	// RVA: 0x2A73194 Offset: 0x2A73194 VA: 0x2A73194
	private void OnSelfSparkPetPositionChanged() { }

	// RVA: 0x2A6E084 Offset: 0x2A6E084 VA: 0x2A6E084
	private void ResetDragBounds() { }

	// RVA: 0x2A73414 Offset: 0x2A73414 VA: 0x2A73414
	private void CalculateCollabModeBounds() { }

	// RVA: 0x2A6D054 Offset: 0x2A6D054 VA: 0x2A6D054
	private void SetSparkPetPosition(bool checkIsSuccessFix = false) { }

	// RVA: 0x2A6DA70 Offset: 0x2A6DA70 VA: 0x2A6DA70
	private void SetCollabSparkPetPosition() { }

	// RVA: 0x2A73C18 Offset: 0x2A73C18 VA: 0x2A73C18
	private Vector2 LoadPositionFromPlayerPrefs() { }

	// RVA: 0x2A73DF0 Offset: 0x2A73DF0 VA: 0x2A73DF0
	private bool FixPositionFromPlayerPrefs(ref Vector2 uiSize) { }

	// RVA: 0x2A746DC Offset: 0x2A746DC VA: 0x2A746DC
	private void SavePositionToPlayerPrefs() { }

	// RVA: 0x2A74D04 Offset: 0x2A74D04 VA: 0x2A74D04
	private bool IsLobbyHudIn3DLobby() { }

	// RVA: 0x2A73AB0 Offset: 0x2A73AB0 VA: 0x2A73AB0
	private Vector2 GetDefaultUIPosition() { }

	// RVA: 0x2A74B0C Offset: 0x2A74B0C VA: 0x2A74B0C
	private string GetPosKeyX() { }

	// RVA: 0x2A74C08 Offset: 0x2A74C08 VA: 0x2A74C08
	private string GetPosKeyY() { }

	// RVA: 0x2A745E8 Offset: 0x2A745E8 VA: 0x2A745E8
	private float GetCameraZDepth() { }

	// RVA: 0x2A70FCC Offset: 0x2A70FCC VA: 0x2A70FCC
	private float GetScreenToUIRatio() { }

	// RVA: 0x2A74E38 Offset: 0x2A74E38 VA: 0x2A74E38
	private void OnDragStart() { }

	// RVA: 0x2A75014 Offset: 0x2A75014 VA: 0x2A75014
	private void OnDragEnd() { }

	// RVA: 0x2A751A4 Offset: 0x2A751A4 VA: 0x2A751A4
	private void OnSparkPetClicked() { }

	// RVA: 0x2A763C8 Offset: 0x2A763C8 VA: 0x2A763C8
	private void ShowProfilePopup() { }

	// RVA: 0x2A762BC Offset: 0x2A762BC VA: 0x2A762BC
	public void CloseProfilePopup() { }

	// RVA: 0x2A76814 Offset: 0x2A76814 VA: 0x2A76814
	private void OnCollabSparkPetClicked() { }

	// RVA: 0x2A76BD4 Offset: 0x2A76BD4 VA: 0x2A76BD4
	private void ShowCollabSparkPetBubble(ESparkPetBubbleType bubbleType) { }

	// RVA: 0x2A6BB88 Offset: 0x2A6BB88 VA: 0x2A6BB88
	private void CancelCollabBubblePosDelayCall() { }

	// RVA: 0x2A77044 Offset: 0x2A77044 VA: 0x2A77044
	private void RefreshCollabSparkPetBubblePos() { }

	// RVA: 0x2A6F314 Offset: 0x2A6F314 VA: 0x2A6F314
	private void TryShowCollabSparkPetSendBubble() { }

	// RVA: 0x2A76B68 Offset: 0x2A76B68 VA: 0x2A76B68
	private bool IsCollabSparkPetExtinguished() { }

	// RVA: 0x2A6F414 Offset: 0x2A6F414 VA: 0x2A6F414
	private static bool ShouldSkipBuddySummonAnim(EFriend.SparkState state) { }

	// RVA: 0x2A771BC Offset: 0x2A771BC VA: 0x2A771BC
	private bool IsCollabSparkPetOwnerOffline() { }

	// RVA: 0x2A77298 Offset: 0x2A77298 VA: 0x2A77298
	private bool IsSparkCollabReturnRemindInCD() { }

	// RVA: 0x2A773C8 Offset: 0x2A773C8 VA: 0x2A773C8
	private string GetSparkCollabReturnRemindCDKey() { }

	// RVA: 0x2A774C8 Offset: 0x2A774C8 VA: 0x2A774C8
	private void OnCollabSparkPetSendBubbleClick() { }

	// RVA: 0x2A7587C Offset: 0x2A7587C VA: 0x2A7587C
	private void CloseCollabSparkPetEmotionBubble() { }

	// RVA: 0x2A72970 Offset: 0x2A72970 VA: 0x2A72970
	private void ForceCloseCollabSparkPetBubble() { }

	// RVA: 0x2A77664 Offset: 0x2A77664 VA: 0x2A77664
	private void OnCollabSparkPetBubbleClose(Vector3 bubblePosition) { }

	// RVA: 0x2A75DC8 Offset: 0x2A75DC8 VA: 0x2A75DC8
	private Vector3 GetSparkPetCornerPosition(UISparkPetAvatar sparkPet, out bool preferRight, out bool preferUp) { }

	// RVA: 0x2A77728 Offset: 0x2A77728 VA: 0x2A77728
	public void SetSelfSparkPetColor(uint colorID) { }

	// RVA: 0x2A724C8 Offset: 0x2A724C8 VA: 0x2A724C8
	public bool IsSelfLevelUp() { }

	// RVA: 0x2A77814 Offset: 0x2A77814 VA: 0x2A77814
	public void HideSpark() { }

	// RVA: 0x2A77A18 Offset: 0x2A77A18 VA: 0x2A77A18
	public void ShowSpark() { }

	// RVA: 0x2A6E748 Offset: 0x2A6E748 VA: 0x2A6E748
	private void OnShowLoginDaysLabel(bool isShow) { }

	// RVA: 0x2A78540 Offset: 0x2A78540 VA: 0x2A78540
	private void OnShowInLobby(bool isShow) { }

	// RVA: 0x2A78838 Offset: 0x2A78838 VA: 0x2A78838
	private void OnShowAnimDialogueLobby(int dialogueTypeValue, string dialogueText) { }

	// RVA: 0x2A78A0C Offset: 0x2A78A0C VA: 0x2A78A0C
	private void OnNavigationChanged() { }

	// RVA: 0x2A78A90 Offset: 0x2A78A90 VA: 0x2A78A90
	private bool ShouldShowSparkInCurrentNavigation() { }

	// RVA: 0x2A6CFC0 Offset: 0x2A6CFC0 VA: 0x2A6CFC0
	private bool ShouldShowCollabSparkPet() { }

	// RVA: 0x2A6E5F8 Offset: 0x2A6E5F8 VA: 0x2A6E5F8
	private bool IsInProfileNavigation() { }

	// RVA: 0x2A78244 Offset: 0x2A78244 VA: 0x2A78244
	private bool IsInTakePhotoMode() { }

	// RVA: 0x2A78E88 Offset: 0x2A78E88 VA: 0x2A78E88
	public void RefreshSparkPetSocialAreaLight() { }

	// RVA: 0x2A78FCC Offset: 0x2A78FCC VA: 0x2A78FCC
	private bool IsLobbySocialImmersiveMode() { }

	// RVA: 0x2A790C8 Offset: 0x2A790C8 VA: 0x2A790C8
	private bool IsLocalPlayerHorizontalMoving() { }

	// RVA: 0x2A785CC Offset: 0x2A785CC VA: 0x2A785CC
	public void UpdateSparkVisibility() { }

	// RVA: 0x2A79404 Offset: 0x2A79404 VA: 0x2A79404
	private void OnShowBuddy(bool isShow) { }

	// RVA: 0x2A7992C Offset: 0x2A7992C VA: 0x2A7992C
	private void RefreshCollabSparkPetFromModel() { }

	// RVA: 0x2A79C90 Offset: 0x2A79C90 VA: 0x2A79C90
	private void DestroyCollabSparkPetAvatar() { }

	// RVA: 0x2A79E98 Offset: 0x2A79E98 VA: 0x2A79E98
	private void OnShowAward() { }

	// RVA: 0x2A79F18 Offset: 0x2A79F18 VA: 0x2A79F18
	private void OnSetPopType(UiSparkpetsetpoptypeContext ctx) { }

	// RVA: 0x2A7A06C Offset: 0x2A7A06C VA: 0x2A7A06C
	private bool ShouldShowRotateIcon() { }

	// RVA: 0x2A76664 Offset: 0x2A76664 VA: 0x2A76664
	public void UpdateRotateIconVisibility() { }

	// RVA: 0x2A7A0E8 Offset: 0x2A7A0E8 VA: 0x2A7A0E8
	private bool ShouldShowCollabRotateIcon() { }

	// RVA: 0x2A7A140 Offset: 0x2A7A140 VA: 0x2A7A140
	private void OnPopupWindowChanged(bool flag) { }

	// RVA: 0x2A7A1A8 Offset: 0x2A7A1A8 VA: 0x2A7A1A8
	private void OnTakePhotoVisibilityChanged(bool isTakePhotoOpen) { }

	// RVA: 0x2A7A22C Offset: 0x2A7A22C VA: 0x2A7A22C
	private void OnCameraInGameVisibilityChanged(bool isCameraInGameOpen) { }

	// RVA: 0x2A7A2B0 Offset: 0x2A7A2B0 VA: 0x2A7A2B0
	private void OnGameModeVisibleChange() { }

	// RVA: 0x2A7A310 Offset: 0x2A7A310 VA: 0x2A7A310
	private void OnSparkPetRefreshVisibility() { }

	// RVA: 0x2A79220 Offset: 0x2A79220 VA: 0x2A79220
	public bool IsCoveredByPopupWindow() { }

	// RVA: 0x2A71904 Offset: 0x2A71904 VA: 0x2A71904
	private void OnBubbleClick() { }

	// RVA: 0x2A6FD2C Offset: 0x2A6FD2C VA: 0x2A6FD2C
	private bool ShowAwardsBubble() { }

	// RVA: 0x2A72A98 Offset: 0x2A72A98 VA: 0x2A72A98
	private bool CloseSparkCollabInviteBubble() { }

	// RVA: 0x2A758D4 Offset: 0x2A758D4 VA: 0x2A758D4
	private void CloseAwardBubble() { }

	// RVA: 0x2A700C8 Offset: 0x2A700C8 VA: 0x2A700C8
	public void ShowStageEvolutionBubble() { }

	// RVA: 0x2A7A388 Offset: 0x2A7A388 VA: 0x2A7A388
	private void StartStageEvolutionGuideDelayCall() { }

	// RVA: 0x2A6BC3C Offset: 0x2A6BC3C VA: 0x2A6BC3C
	private void CancelStageEvolutionGuideDelayCall() { }

	// RVA: 0x2A7A4A0 Offset: 0x2A7A4A0 VA: 0x2A7A4A0
	private void ShowStageEvolutionGuide() { }

	// RVA: 0x2A6BCF0 Offset: 0x2A6BCF0 VA: 0x2A6BCF0
	private void CloseStageEvolutionGuide() { }

	// RVA: 0x2A7A8D4 Offset: 0x2A7A8D4 VA: 0x2A7A8D4
	private void OnStageEvolutionGuideClose() { }

	// RVA: 0x2A7A934 Offset: 0x2A7A934 VA: 0x2A7A934
	private void OnStageEvolutionBubbleClose(Vector3 bubblePos) { }

	// RVA: 0x2A759A4 Offset: 0x2A759A4 VA: 0x2A759A4
	private void OnStageEvolutionClick() { }

	// RVA: 0x2A7AAA8 Offset: 0x2A7AAA8 VA: 0x2A7AAA8
	private void PlayStageEvolutionVFX() { }

	// RVA: 0x2A7ACC8 Offset: 0x2A7ACC8 VA: 0x2A7ACC8
	private void OnStageEvolutionVFXCreated(GameObject vfxInstance) { }

	// RVA: 0x2A70518 Offset: 0x2A70518 VA: 0x2A70518
	private void ShowFirstClaimGuide() { }

	// RVA: 0x2A7AE44 Offset: 0x2A7AE44 VA: 0x2A7AE44
	private void StartFirstClaimGuideDelayCall() { }

	// RVA: 0x2A6BDD0 Offset: 0x2A6BDD0 VA: 0x2A6BDD0
	private void CancelFirstClaimGuideDelayCall() { }

	// RVA: 0x2A77EB8 Offset: 0x2A77EB8 VA: 0x2A77EB8
	private void TryShowFirstClaimGuideInternal() { }

	// RVA: 0x2A7AF5C Offset: 0x2A7AF5C VA: 0x2A7AF5C
	private void OnFirstClaimGuideClose() { }

	// RVA: 0x2A7AFB4 Offset: 0x2A7AFB4 VA: 0x2A7AFB4
	private void ShowFirstClaimCdnGuide() { }

	// RVA: 0x2A7B610 Offset: 0x2A7B610 VA: 0x2A7B610
	private void OnFirstClaimCdnGuideClose() { }

	// RVA: 0x2A7B6E8 Offset: 0x2A7B6E8 VA: 0x2A7B6E8
	public void PlaySparkPetAnim(string aniName) { }

	// RVA: 0x2A7B7D4 Offset: 0x2A7B7D4 VA: 0x2A7B7D4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2A7B890 Offset: 0x2A7B890 VA: 0x2A7B890 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2A6AEA8 Offset: 0x2A6AEA8 VA: 0x2A6AEA8
	private void CheckHideAfterRefresh() { }

	// RVA: 0x2A7C364 Offset: 0x2A7C364 VA: 0x2A7C364
	private void OnScreenshot(UiScreenshotContext ctx) { }

	// RVA: 0x2A7C3E0 Offset: 0x2A7C3E0 VA: 0x2A7C3E0
	private void SetDownloadInfoHiddenForScreenshot(bool hidden) { }

	// RVA: 0x2A7C4DC Offset: 0x2A7C4DC VA: 0x2A7C4DC
	private void HideDownloadInfoVisuals() { }

	// RVA: 0x2A7C75C Offset: 0x2A7C75C VA: 0x2A7C75C
	private void RestoreDownloadInfoVisuals() { }

	// RVA: 0x2A6AAA8 Offset: 0x2A6AAA8 VA: 0x2A6AAA8
	private void RefreshDownloadInfo() { }

	// RVA: 0x2A72E0C Offset: 0x2A72E0C VA: 0x2A72E0C
	private void UpdateDownloadCtrlPosition() { }

	// RVA: 0x2A75A74 Offset: 0x2A75A74 VA: 0x2A75A74
	private void OnDownloadClick() { }

	// RVA: 0x2A7C7D4 Offset: 0x2A7C7D4 VA: 0x2A7C7D4
	private void MoveClickWidgetToDefaultPosition() { }

	// RVA: 0x2A6AF48 Offset: 0x2A6AF48 VA: 0x2A6AF48
	private void HideDownloadInfo() { }

	// RVA: 0x2A7BEC8 Offset: 0x2A7BEC8 VA: 0x2A7BEC8
	private void OnSparkPetDownloadComplete() { }

	// RVA: 0x2A7C1C8 Offset: 0x2A7C1C8 VA: 0x2A7C1C8
	private void OnSparkPetLobbyResRefreshed() { }

	// RVA: 0x2A7C12C Offset: 0x2A7C12C VA: 0x2A7C12C
	private void OnSparkPetDownloadDeleted() { }

	// RVA: 0x2A77D7C Offset: 0x2A77D7C VA: 0x2A77D7C
	private void RecreateSparkPet() { }

	// RVA: 0x2A695D0 Offset: 0x2A695D0 VA: 0x2A695D0
	public void PreviewSelfAppearanceStage(ESparkPetStage stage) { }

	// RVA: 0x2A7C8C0 Offset: 0x2A7C8C0 VA: 0x2A7C8C0
	public void RefreshCollabSparkPetSpacing() { }

	// RVA: 0x2A7BC74 Offset: 0x2A7BC74 VA: 0x2A7BC74
	private void ChangeSparkPetStage(ESparkPetStage stage) { }

	// RVA: 0x2A7CA14 Offset: 0x2A7CA14 VA: 0x2A7CA14
	private void Update() { }

	// RVA: 0x2A7CB90 Offset: 0x2A7CB90 VA: 0x2A7CB90
	public void DebugPlayLevelUpVFX() { }

	// RVA: 0x2A7CC60 Offset: 0x2A7CC60 VA: 0x2A7CC60
	public void DebugPlayFlyVFX() { }

	// RVA: 0x2A7CEB8 Offset: 0x2A7CEB8 VA: 0x2A7CEB8
	public void DebugForceSelfSparkPetExtinguished() { }

	// RVA: 0x2A6EF88 Offset: 0x2A6EF88 VA: 0x2A6EF88
	private void SyncSelfSparkPetStateFromModel() { }

	// RVA: 0x2A7D13C Offset: 0x2A7D13C VA: 0x2A7D13C
	public void PlayRecoveryStateSwitch() { }

	// RVA: 0x2A7D248 Offset: 0x2A7D248 VA: 0x2A7D248
	private void RefreshSelfClickWidgetAfterColliderChanged() { }

	// RVA: 0x2A7D410 Offset: 0x2A7D410 VA: 0x2A7D410
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A7D4B8 Offset: 0x2A7D4B8 VA: 0x2A7D4B8
	private void <ShowCollabSparkPetBubble>b__125_0() { }

	[CompilerGenerated]
	// RVA: 0x2A7D4C0 Offset: 0x2A7D4C0 VA: 0x2A7D4C0
	private void <OnStageEvolutionBubbleClose>b__179_0() { }

	[CompilerGenerated]
	// RVA: 0x2A7D5F4 Offset: 0x2A7D5F4 VA: 0x2A7D5F4
	private void <DebugPlayFlyVFX>b__212_0() { }

	// RVA: 0x2A7D5F8 Offset: 0x2A7D5F8 VA: 0x2A7D5F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A7D600 Offset: 0x2A7D600 VA: 0x2A7D600
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 19165
{

	// Fields
	public UISparkPetAvatarWindowController <>4__this; // 0x10
	public ulong peerAccountId; // 0x18

	// Methods

	// RVA: 0x2A7D608 Offset: 0x2A7D608 VA: 0x2A7D608
	public void .ctor() { }

	// RVA: 0x2A7D610 Offset: 0x2A7D610 VA: 0x2A7D610
	internal void <OnCollabSparkPetSendBubbleClick>b__0(bool success) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartBoomVFx>d__95 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19166
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISparkPetAvatarWindowController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A7D8C4 Offset: 0x2A7D8C4 VA: 0x2A7D8C4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A7D8F0 Offset: 0x2A7D8F0 VA: 0x2A7D8F0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A7D8F4 Offset: 0x2A7D8F4 VA: 0x2A7D8F4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A7DA08 Offset: 0x2A7DA08 VA: 0x2A7DA08 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A7DA10 Offset: 0x2A7DA10 VA: 0x2A7DA10 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A7DA50 Offset: 0x2A7DA50 VA: 0x2A7DA50 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
