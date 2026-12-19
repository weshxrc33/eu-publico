// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMatchResultBaseController : UIHudResultShowBaseController // TypeDefIndex: 17871
{

	// Fields
	protected const string ANIM_PARAM_BOOL_OPEN = "open";
	protected const string ANIM_PARAM_TRIGGER_CLOSE = "close";
	protected const string ANIM_PARAM_BOOL_DETAIL = "detail";
	protected const string ANIM_PARAM_BOOL_SKIPANI = "SkipAni";
	protected const string ANIM_PARAM_BOOL_DATA = "data";
	private const int AUTO_SHOW_DETAIL_COUNTDOWN = 20;
	private const int AUTO_RETURN_LOBBY_COUNTDOWN = 30;
	private const int DETAIL_BUTTON_CLICK_INTERVAL = 1;
	public const int MAX_AVATAR_COUNT = 4;
	public const int MAX_PENTA_AVATAR_COUNT = 5;
	public const string RESULT_DATA_BTN_ICON = "UI_Result_Data_icon";
	public const string RESULT_OVERVIEW_BTN_ICON = "UI_BG_TeamBattle_icon_file";
	protected EMatchResultPageType m_PageType; // 0x1E0
	protected const string REPLAYTIPS_BACKGROUND_CLICK = "KEY_REPLAYTIPS_BACKGROUND_CLICK";
	protected const string REPLAYTIPS_SAVE_1 = "T_30_Z_RP_SAVE";
	protected const string REPLAYTIPS_SAVE_2 = "T_39_Z_RP_SAVE2";
	private const string ShowedPopMatchFeedbackKey = "ShowedPopMatchFeedback";
	protected float m_CountDownTime; // 0x1E4
	private float m_CurrentDetailClickTime; // 0x1E8
	protected bool m_NoFoundMatchResult; // 0x1EC
	private bool m_IsShowUIData; // 0x1ED
	protected bool m_HasShowDetailUI; // 0x1EE
	protected bool m_IsShowDetailUI; // 0x1EF
	protected GameObject TrainingTipContainer; // 0x1F0
	private UIHudMatchResultTrainingTipController m_TrainingTipController; // 0x1F8
	private bool m_LeavingForTraining; // 0x200
	private bool m_TrainingTipVisibleBeforeScreenshot; // 0x201
	private bool m_TrainingTipScreenshotInProgress; // 0x202
	private Coroutine m_TrainingTipLoadCoroutine; // 0x208
	private bool m_IsLowSetting; // 0x210
	private bool m_HasPopedAddFriendTips; // 0x211
	private bool m_IsLastUGCMatchResultNotify; // 0x212
	protected bool m_IsNeedPopMatchFeedback; // 0x213
	protected UIHudMatchFeedBackController m_UIMatchFeedBackController; // 0x218
	private uint m_InstantSurveyDelayCall; // 0x220
	private bool m_WaitingInstantSurveyData; // 0x224
	protected UIHUDAIChatParentController m_HUDAIChatParentController; // 0x228
	private bool m_IsBr; // 0x230
	protected bool IsFirstShowRatingVFX; // 0x231
	private int m_SavedGameCameraCullingMask; // 0x234
	private TeammateStats m_MVPPlayerData; // 0x238
	protected bool m_BiaoqianState; // 0x240
	private List<int> m_InfoTypeList; // 0x248
	private List<int> m_InfoTypeListData; // 0x250
	protected int[] InfoTypeForUGC; // 0x258
	private List<UIHudMatchResultItemBaseController> m_ItemCtrlList; // 0x260
	private List<UIMatchResultProfileInfoController> m_ProfileInfoCtrlList; // 0x268
	protected UIHudMatchResultItemBaseController m_SelfItemCtrl; // 0x270
	protected Dictionary<ulong, ExtraPlayerDataForMatchResult> m_PlayerMatchResultDataMap; // 0x278
	protected Dictionary<string, ExtraPlayerDataForMatchResult> m_ExtraMatchResultDatasForBot; // 0x280
	private bool m_IsShowFastSendGift; // 0x288
	private bool m_IsShowClanPopWnd; // 0x289
	private bool m_HasWatchRewardVideo; // 0x28A
	private bool m_IsSubscribeWorkshop; // 0x28B
	protected UIHudMatchResultStateMachine m_StateMachine; // 0x290
	private Camera m_ResultBGCamera; // 0x298
	private Camera m_ResultAvatarCamera; // 0x2A0
	private UIHudShowcaseBGRoot m_ResultShowBGRoot; // 0x2A8
	private UIMaleAvatar m_MVPAvatar; // 0x2B0
	protected UIHudMatchResultPosterTipsController m_PosterTipsCtrl; // 0x2B8
	protected UIBaseView BaseView; // 0x2C0
	protected Transform BaseCallSignContainer; // 0x2C8
	protected UILabel GameModeTxt; // 0x2D0
	protected UILabel GameMapTxt; // 0x2D8
	protected Animator MatchResultAni; // 0x2E0
	protected UITexture BGInFrontEndScene; // 0x2E8
	protected GameObject MaskBG; // 0x2F0
	protected UILabel MatchIdAndAccountId; // 0x2F8
	protected GameObject EmulatorIcon; // 0x300
	private GameObject m_ShareInfoContainer; // 0x308
	protected Transform m_ProfileFormationTran; // 0x310
	private UIButton m_ShareBtn; // 0x318
	private UITable m_BottomLeftTable; // 0x320
	private UIBaseController m_Age18LogoCtrl; // 0x328
	private UIButton m_DetailBtn; // 0x330
	private UIButton m_DataBtn; // 0x338
	private UIButton m_NextBtn; // 0x340
	private UIButton m_ModeNextBtn; // 0x348
	protected UIButton m_ReplayBtn; // 0x350
	protected UIButton m_BRMatchReviewBtn; // 0x358
	private bool m_IsBRMatchReviewBtnActiveBeforeScreenshot; // 0x360
	private UIGrid m_HQPageSwtichBtnGrid; // 0x368
	protected UIButton m_AvatarPageBtn; // 0x370
	protected UIButton m_NormalPageBtn; // 0x378
	protected UIButton m_DataPageBtn; // 0x380
	protected UIButton m_ReportBtn; // 0x388
	protected UIButton m_BlockBtn; // 0x390
	protected UIButton m_MatchFeedBackBtn; // 0x398
	protected bool IsShowMatchFeedBackBtn; // 0x3A0
	protected GameObject PosterShareIcon; // 0x3A8
	protected GameObject NormalShareIcon; // 0x3B0
	private UIGrid m_BattleTagGrid; // 0x3B8
	protected ResourceID SoundDetailIn; // 0x3C0
	protected ResourceID SoundDetailOut; // 0x3C4
	protected GameObject WorkShopGo; // 0x3C8
	protected UILabel NextBtnTime; // 0x3D0
	protected UILabel NextBtnLabel; // 0x3D8
	protected UIColor NextBtnColor; // 0x3E0
	protected UILabel ResultDesc; // 0x3E8
	protected GameObject ResultDescExRoot; // 0x3F0
	protected UILabel ResultDescEx; // 0x3F8
	protected GameObject ModeSuccessContainer; // 0x400
	protected GameObject ModeFailedContainer; // 0x408
	protected GameObject RankInfoContainer; // 0x410
	protected UIGrid RewardBtnGrid; // 0x418
	private UIButton m_FastSendGiftBtn; // 0x420
	protected UIHudMatchResultHighlightTipsController HighlightTipsCtrl; // 0x428
	private UIHudMatchResultLikePopupController likectrl; // 0x430
	private bool m_LikeSwitch; // 0x438
	private float m_likeInterval; // 0x43C
	private float m_likeTimeSendStamp; // 0x440
	private float m_showTimeStamp; // 0x444
	private float m_showTimeInterval; // 0x448
	private List<ulong> m_ShowlikeAccountIds; // 0x450
	private List<ulong> m_likeAccountIds; // 0x458
	private List<ulong> m_allAccountIds; // 0x460
	protected HashSet<ulong> m_hasShowLikeAccountIdsSet; // 0x468
	private uint m_showlikesLimit; // 0x470
	private uint showlikesLimitConfig; // 0x474
	private ulong m_localPlayerID; // 0x478
	protected bool isTeamMode; // 0x480
	private const string Team_COLOR = "2993FFFF";
	private const string Oppo_COLOR = "DD6C2EFF";
	private const string Normal_COLOR = "FFBA00FF";
	protected UIHudMatchResultWorkShopPanelController m_WorkShopCtrl; // 0x488
	private uint m_QuestionId; // 0x490
	protected bool hasAdjusted; // 0x494

	// Properties
	public bool HasPopedAddFriendTips { get; set; }
	public TeammateStats MVPPlayerData { get; set; }
	protected List<int> InfoTypeList { get; }
	protected List<int> InfoTypeListData { get; }
	protected List<UIHudMatchResultItemBaseController> ItemCtrlList { get; }
	protected Dictionary<ulong, ExtraPlayerDataForMatchResult> ExtraPlayerDataMap { get; }
	protected GameObject ShareInfoContainer { set; }
	protected UIButton ShareBtn { set; }
	protected UITable BottomLeftTable { set; }
	protected UIButton DetailBtn { set; }
	protected UIButton DataBtn { set; }
	protected UIButton NextBtn { set; }
	protected UIButton ModeNextBtn { set; }
	protected UIButton ReplayBtn { set; }
	protected UIButton BRMatchReviewBtn { set; }
	protected UIGrid HQPageSwtichBtnGrid { set; }
	protected UIButton AvatarPageBtn { set; }
	protected UIButton NormalPageBtn { set; }
	protected UIButton DataPageBtn { set; }
	protected UIButton ReportBtn { set; }
	protected UIButton BlockBtn { set; }
	protected UIButton MatchFeedBackBtn { set; }
	protected UIGrid BattleTagGrid { set; }
	protected UIButton FastSendGiftBtn { set; }

	// Methods

	// RVA: 0x2482BDC Offset: 0x2482BDC VA: 0x2482BDC
	public bool get_HasPopedAddFriendTips() { }

	// RVA: 0x2482C3C Offset: 0x2482C3C VA: 0x2482C3C
	public void set_HasPopedAddFriendTips(bool value) { }

	// RVA: 0x2482CA4 Offset: 0x2482CA4 VA: 0x2482CA4
	public TeammateStats get_MVPPlayerData() { }

	// RVA: 0x2482D04 Offset: 0x2482D04 VA: 0x2482D04
	protected void set_MVPPlayerData(TeammateStats value) { }

	// RVA: 0x2482DDC Offset: 0x2482DDC VA: 0x2482DDC
	protected List<int> get_InfoTypeList() { }

	// RVA: 0x2482EAC Offset: 0x2482EAC VA: 0x2482EAC
	protected List<int> get_InfoTypeListData() { }

	// RVA: 0x2482F7C Offset: 0x2482F7C VA: 0x2482F7C
	public List<int> GetCurrentInfoTypeList() { }

	// RVA: 0x2482FEC Offset: 0x2482FEC VA: 0x2482FEC
	protected List<UIHudMatchResultItemBaseController> get_ItemCtrlList() { }

	// RVA: 0x24830C4 Offset: 0x24830C4 VA: 0x24830C4
	protected Dictionary<ulong, ExtraPlayerDataForMatchResult> get_ExtraPlayerDataMap() { }

	// RVA: 0x248319C Offset: 0x248319C VA: 0x248319C
	protected void set_ShareInfoContainer(GameObject value) { }

	// RVA: 0x2483220 Offset: 0x2483220 VA: 0x2483220
	protected void set_ShareBtn(UIButton value) { }

	// RVA: 0x24832A0 Offset: 0x24832A0 VA: 0x24832A0
	protected void set_BottomLeftTable(UITable value) { }

	// RVA: 0x2483330 Offset: 0x2483330 VA: 0x2483330
	protected void set_DetailBtn(UIButton value) { }

	// RVA: 0x2483440 Offset: 0x2483440 VA: 0x2483440
	protected void set_DataBtn(UIButton value) { }

	// RVA: 0x2483570 Offset: 0x2483570 VA: 0x2483570
	protected void set_NextBtn(UIButton value) { }

	// RVA: 0x248367C Offset: 0x248367C VA: 0x248367C
	protected void set_ModeNextBtn(UIButton value) { }

	// RVA: 0x2483788 Offset: 0x2483788 VA: 0x2483788
	protected void set_ReplayBtn(UIButton value) { }

	// RVA: 0x24838D8 Offset: 0x24838D8 VA: 0x24838D8
	protected void set_BRMatchReviewBtn(UIButton value) { }

	// RVA: 0x2483948 Offset: 0x2483948 VA: 0x2483948
	protected void set_HQPageSwtichBtnGrid(UIGrid value) { }

	// RVA: 0x2483B00 Offset: 0x2483B00 VA: 0x2483B00
	protected void set_AvatarPageBtn(UIButton value) { }

	// RVA: 0x2483C10 Offset: 0x2483C10 VA: 0x2483C10
	protected void set_NormalPageBtn(UIButton value) { }

	// RVA: 0x2483D20 Offset: 0x2483D20 VA: 0x2483D20
	protected void set_DataPageBtn(UIButton value) { }

	// RVA: 0x2483E2C Offset: 0x2483E2C VA: 0x2483E2C
	protected void set_ReportBtn(UIButton value) { }

	// RVA: 0x2483E9C Offset: 0x2483E9C VA: 0x2483E9C
	protected void set_BlockBtn(UIButton value) { }

	// RVA: 0x2483F0C Offset: 0x2483F0C VA: 0x2483F0C
	protected void set_MatchFeedBackBtn(UIButton value) { }

	// RVA: 0x2484698 Offset: 0x2484698 VA: 0x2484698
	protected void set_BattleTagGrid(UIGrid value) { }

	// RVA: 0x2484724 Offset: 0x2484724 VA: 0x2484724 Slot: 93
	protected virtual bool IsShowReplayBtn() { }

	// RVA: 0x248481C Offset: 0x248481C VA: 0x248481C Slot: 94
	protected virtual bool IsShowBRMatchReviewBtn() { }

	// RVA: 0x248487C Offset: 0x248487C VA: 0x248487C
	protected void set_FastSendGiftBtn(UIButton value) { }

	// RVA: 0x2484990 Offset: 0x2484990 VA: 0x2484990 Slot: 95
	protected virtual bool NeedCountDown() { }

	// RVA: 0x24849EC Offset: 0x24849EC VA: 0x24849EC
	public void Update() { }

	// RVA: 0x248571C Offset: 0x248571C VA: 0x248571C
	public void GenerateMatchResultForSpectator() { }

	// RVA: 0x2486198 Offset: 0x2486198 VA: 0x2486198 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2486BB8 Offset: 0x2486BB8 VA: 0x2486BB8
	private void RestoreGameCameraCullingMask() { }

	// RVA: 0x2486D54 Offset: 0x2486D54 VA: 0x2486D54 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2487368 Offset: 0x2487368 VA: 0x2487368 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2486834 Offset: 0x2486834 VA: 0x2486834
	private void InitLikeInfo() { }

	// RVA: 0x24886C4 Offset: 0x24886C4 VA: 0x24886C4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2488C9C Offset: 0x2488C9C VA: 0x2488C9C
	private void CreateAge18Logo() { }

	// RVA: 0x2488ECC Offset: 0x2488ECC VA: 0x2488ECC Slot: 82
	protected sealed override void OnMatchStatsChange(MatchStats stats, MatchIncome income) { }

	// RVA: 0x248902C Offset: 0x248902C VA: 0x248902C Slot: 89
	public sealed override void CreateProfileCallSign(UIHudResultShowBaseController.AvatarProfileInfo data, int index) { }

	// RVA: 0x2489630 Offset: 0x2489630 VA: 0x2489630 Slot: 96
	protected virtual Transform GetHonorChallengeProfileCallSignContainer(UIHudResultShowBaseController.AvatarProfileInfo data, int index) { }

	// RVA: 0x24896AC Offset: 0x24896AC VA: 0x24896AC Slot: 92
	protected sealed override void PrepareShowAvatarData(out List<PlayerData> avatarData, out List<UIHudResultShowBaseController.AvatarProfileInfo> profileData) { }

	// RVA: 0x248A64C Offset: 0x248A64C VA: 0x248A64C
	private void PrepareShowAvatarDataInternal(out List<PlayerData> avatarData, out List<UIHudResultShowBaseController.AvatarProfileInfo> profileData) { }

	// RVA: 0x248ADE8 Offset: 0x248ADE8 VA: 0x248ADE8 Slot: 97
	protected virtual UIHudResultShowBaseController.AvatarProfileInfo GetAvatarProfileData(PlayerData data) { }

	// RVA: 0x248AE9C Offset: 0x248AE9C VA: 0x248AE9C Slot: 98
	protected virtual void AdjustCountDownLabelPos() { }

	// RVA: 0x2486704 Offset: 0x2486704 VA: 0x2486704
	private bool IsNotShowMatchResultAvatar() { }

	// RVA: 0x2483A14 Offset: 0x2483A14 VA: 0x2483A14
	private bool IsShowHQPageSwtichBtn() { }

	// RVA: 0x248B080 Offset: 0x248B080 VA: 0x248B080 Slot: 99
	protected virtual bool IsShowDetailBtn() { }

	// RVA: 0x248AFD8 Offset: 0x248AFD8 VA: 0x248AFD8
	private bool IsGameModeHasDataPage() { }

	// RVA: 0x24897C8 Offset: 0x24897C8 VA: 0x24897C8
	private void PrepareShowAvatarDataInternalForUGC(out List<PlayerData> avatarData, out List<UIHudResultShowBaseController.AvatarProfileInfo> profileData) { }

	// RVA: 0x248B21C Offset: 0x248B21C VA: 0x248B21C Slot: 87
	protected sealed override void ReturnToLobby() { }

	// RVA: 0x248BAD4 Offset: 0x248BAD4 VA: 0x248BAD4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x248C310 Offset: 0x248C310 VA: 0x248C310 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x248CC20 Offset: 0x248CC20 VA: 0x248CC20 Slot: 100
	protected virtual bool IsShowWin() { }

	// RVA: 0x248CC80 Offset: 0x248CC80 VA: 0x248CC80
	protected void RepositionRewardBtnGrid() { }

	// RVA: 0x248CD68 Offset: 0x248CD68 VA: 0x248CD68
	public static TeamTotalStats CalcTeamTotalStatsInfo(List<TeammateStats> players) { }

	// RVA: 0x248CEC0 Offset: 0x248CEC0 VA: 0x248CEC0
	protected void UpdateFakeLike(uint rank, uint kills = 0) { }

	[IteratorStateMachine]
	// RVA: 0x248D01C Offset: 0x248D01C VA: 0x248D01C
	private IEnumerator DelayCallFakeThumUpForBRTutorial(int nums, List<ulong> AIPlayerIDs) { }

	[IteratorStateMachine]
	// RVA: 0x248D0E8 Offset: 0x248D0E8 VA: 0x248D0E8
	private IEnumerator DelayCallFakeThumUpForCSTutorial(List<ulong> AIPlayerIDs) { }

	[IDTag(0)]
	// RVA: 0x248D1A8 Offset: 0x248D1A8 VA: 0x248D1A8
	protected void UpdateInfoTitle(UILabel infoTxt, int index) { }

	[IDTag(1)]
	// RVA: 0x248DBD8 Offset: 0x248DBD8 VA: 0x248DBD8
	protected void UpdateInfoTitle(UISprite infoSprite, int index) { }

	// RVA: 0x248DFFC Offset: 0x248DFFC VA: 0x248DFFC
	public void UpdateInfoTitleForUGC(UILabel label, int index) { }

	// RVA: -1 Offset: -1
	protected T OpenPlayerItemUI<T>(Transform parent, TeammateStats data, bool single) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D9444 Offset: 0x79D9444 VA: 0x79D9444
	|-UIHudMatchResultBaseController.OpenPlayerItemUI<object>
	*/

	// RVA: -1 Offset: -1
	public T OpenPlayerItemUI<T>(Transform parent, UGCPlayerStats stats, bool single) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D978C Offset: 0x79D978C VA: 0x79D978C
	|-UIHudMatchResultBaseController.OpenPlayerItemUI<object>
	*/

	// RVA: 0x248E124 Offset: 0x248E124 VA: 0x248E124
	protected void FillTeammateStatsToPlayerData(TeammateStats stats, PlayerData player) { }

	// RVA: 0x248E3C4 Offset: 0x248E3C4 VA: 0x248E3C4 Slot: 101
	protected virtual uint GetKillCount(TeammateStats stats) { }

	// RVA: 0x248E430 Offset: 0x248E430 VA: 0x248E430 Slot: 102
	protected virtual uint GetDamage(TeammateStats stats) { }

	// RVA: 0x248E49C Offset: 0x248E49C VA: 0x248E49C
	protected void FillMatchStatsToPlayerData(MatchStats stats, PlayerData player) { }

	// RVA: 0x248E56C Offset: 0x248E56C VA: 0x248E56C
	protected ExtraPlayerDataForMatchResult GetExtraPlayerDataForMatchResult(ulong accountID) { }

	// RVA: 0x248E63C Offset: 0x248E63C VA: 0x248E63C
	public ulong[] GetAllOtherPlayerAccountIds() { }

	// RVA: 0x248E908 Offset: 0x248E908 VA: 0x248E908
	public bool IsAllTeammatesInSamePreFormedGroup() { }

	// RVA: 0x248EB28 Offset: 0x248EB28 VA: 0x248EB28
	public bool IsShowInviteBtn() { }

	// RVA: 0x248EBF8 Offset: 0x248EBF8 VA: 0x248EBF8
	private void SetMapAndModeInfo() { }

	// RVA: 0x248EEE4 Offset: 0x248EEE4 VA: 0x248EEE4 Slot: 103
	protected virtual bool CanUpdateCountDown() { }

	// RVA: 0x248F038 Offset: 0x248F038 VA: 0x248F038
	private void CreateExtraPlayerDataForAllPlayers(MatchStats stats) { }

	// RVA: 0x2486A50 Offset: 0x2486A50 VA: 0x2486A50
	protected void ResetInfoTypeList() { }

	// RVA: 0x248FAD4 Offset: 0x248FAD4 VA: 0x248FAD4
	protected void OnClickCopyMatchIdAndAccountIdBtn() { }

	// RVA: 0x248FD20 Offset: 0x248FD20 VA: 0x248FD20
	public void ShowMatchResultInHistoryRecord(MatchRecordPersonal matchRecord) { }

	// RVA: 0x2487498 Offset: 0x2487498 VA: 0x2487498
	protected void ShowMatchResultUIData(MatchIncome income, MatchStats stats) { }

	// RVA: 0x2490CB8 Offset: 0x2490CB8 VA: 0x2490CB8
	protected void GoToMvp() { }

	// RVA: 0x2490EAC Offset: 0x2490EAC VA: 0x2490EAC Slot: 91
	protected override bool NeedUseNewMatchEndProcess() { }

	// RVA: 0x2490F0C Offset: 0x2490F0C VA: 0x2490F0C
	private bool ShouldShowNewMatchEndProcess() { }

	[IteratorStateMachine]
	// RVA: 0x249109C Offset: 0x249109C VA: 0x249109C
	protected IEnumerator DelayGoToMvp() { }

	// RVA: 0x2491150 Offset: 0x2491150 VA: 0x2491150 Slot: 104
	protected virtual void ShowInFrontEndScene() { }

	// RVA: 0x2491618 Offset: 0x2491618 VA: 0x2491618 Slot: 105
	protected virtual void ShowInFrontEndUpdateBtn() { }

	// RVA: 0x2491848 Offset: 0x2491848 VA: 0x2491848 Slot: 106
	protected virtual void OnMatchResultOpenAnimation() { }

	// RVA: 0x24918A4 Offset: 0x24918A4 VA: 0x24918A4
	private void TryShowTrainingTip() { }

	// RVA: 0x2491B5C Offset: 0x2491B5C VA: 0x2491B5C Slot: 107
	protected virtual bool IsTrainingTipEntryAnimationState(AnimatorStateInfo state) { }

	// RVA: 0x24871E8 Offset: 0x24871E8 VA: 0x24871E8
	private void CancelTrainingTipLoad() { }

	[IteratorStateMachine]
	// RVA: 0x2491A84 Offset: 0x2491A84 VA: 0x2491A84
	private IEnumerator LoadTrainingTipAfterEntryAnimation(List<uint> contents) { }

	// RVA: 0x2491BD0 Offset: 0x2491BD0 VA: 0x2491BD0
	private void OnRecommendedTrainingGo(uint content) { }

	// RVA: 0x249223C Offset: 0x249223C VA: 0x249223C
	private static void OpenRecommendedTrainingCenter() { }

	// RVA: 0x2491D90 Offset: 0x2491D90 VA: 0x2491D90
	private void StartRecommendedTrainingIsland() { }

	// RVA: 0x24922F4 Offset: 0x24922F4 VA: 0x24922F4
	private void OnStateMachineFinish() { }

	// RVA: 0x24933E0 Offset: 0x24933E0 VA: 0x24933E0
	private bool IsResultOptApplyOpen() { }

	// RVA: 0x24934E4 Offset: 0x24934E4 VA: 0x24934E4
	private void ShowAvatarInfoUI() { }

	// RVA: 0x24935C4 Offset: 0x24935C4 VA: 0x24935C4
	private void CheckAndPopTeammateRecommand() { }

	// RVA: 0x2493A34 Offset: 0x2493A34 VA: 0x2493A34
	private TeammateStats BuildTestBehaviour(MatchStats matchStats) { }

	// RVA: 0x2492754 Offset: 0x2492754 VA: 0x2492754
	private void CheckAndPopFriendRecommand() { }

	// RVA: 0x2492BF4 Offset: 0x2492BF4 VA: 0x2492BF4
	private void ShowAIChatView() { }

	// RVA: 0x2492E48 Offset: 0x2492E48 VA: 0x2492E48
	private bool CheckAndShowMatchFeedback() { }

	// RVA: 0x2493238 Offset: 0x2493238 VA: 0x2493238
	private void CheckAndShowInstantSurvey() { }

	// RVA: 0x2494538 Offset: 0x2494538 VA: 0x2494538
	private void ShowInstantSurveyAtMatchResult() { }

	// RVA: 0x249447C Offset: 0x249447C VA: 0x249447C
	private bool ShouldBlockInstantSurveyByInvitationTips() { }

	// RVA: 0x249486C Offset: 0x249486C VA: 0x249486C
	private void OnInstantSurveyDataUpdate() { }

	// RVA: 0x2487270 Offset: 0x2487270 VA: 0x2487270
	private void CancelInstantSurveyDelayCall() { }

	// RVA: 0x24941D4 Offset: 0x24941D4 VA: 0x24941D4
	private PlayerData GetCanRecommonedData() { }

	// RVA: 0x24948E8 Offset: 0x24948E8 VA: 0x24948E8 Slot: 108
	protected virtual void OnClickNextBtn() { }

	// RVA: 0x24951B8 Offset: 0x24951B8 VA: 0x24951B8 Slot: 109
	protected virtual void OnClickModeNextBtn() { }

	// RVA: 0x2495214 Offset: 0x2495214 VA: 0x2495214
	private void OnClickReplayBtn() { }

	// RVA: 0x2495328 Offset: 0x2495328 VA: 0x2495328 Slot: 110
	protected virtual bool SaveReplay() { }

	// RVA: 0x24955A8 Offset: 0x24955A8 VA: 0x24955A8
	private void ShowSaveReplayTips(string strContent) { }

	// RVA: 0x24913F0 Offset: 0x24913F0 VA: 0x24913F0
	private void OnClickDetailsBtn() { }

	// RVA: 0x2495A04 Offset: 0x2495A04 VA: 0x2495A04
	private void OnClickDataBtn() { }

	// RVA: 0x2495D84 Offset: 0x2495D84 VA: 0x2495D84
	private void OnClickNormalPageBtn() { }

	[IteratorStateMachine]
	// RVA: 0x2495FB4 Offset: 0x2495FB4 VA: 0x2495FB4 Slot: 111
	protected virtual IEnumerator PlayDataToNormalChangeAnim() { }

	[IteratorStateMachine]
	// RVA: 0x2496068 Offset: 0x2496068 VA: 0x2496068 Slot: 112
	protected virtual IEnumerator PlayNormalToDataChangeAnim() { }

	// RVA: 0x249611C Offset: 0x249611C VA: 0x249611C Slot: 113
	protected virtual void OnClickDataPageBtn() { }

	// RVA: 0x2484024 Offset: 0x2484024 VA: 0x2484024
	private void RefreshFeedBackBtn() { }

	// RVA: 0x2496414 Offset: 0x2496414 VA: 0x2496414
	private void OnClickMatchFeedBackBtn() { }

	// RVA: 0x24966A8 Offset: 0x24966A8 VA: 0x24966A8 Slot: 114
	protected virtual void OnFeedBackWndShow() { }

	// RVA: 0x2496704 Offset: 0x2496704 VA: 0x2496704
	private void HideFeedBackBtn() { }

	// RVA: 0x2496784 Offset: 0x2496784 VA: 0x2496784
	private void OnClickAvatarPageBtn() { }

	// RVA: 0x24968E0 Offset: 0x24968E0 VA: 0x24968E0
	private void OnClickFastSendGiftBtn() { }

	// RVA: 0x2496B80 Offset: 0x2496B80 VA: 0x2496B80 Slot: 115
	protected virtual bool GetDataBtnVisibility() { }

	// RVA: 0x2494D84 Offset: 0x2494D84 VA: 0x2494D84
	protected void ShowDetailUI() { }

	// RVA: 0x2496C84 Offset: 0x2496C84 VA: 0x2496C84 Slot: 116
	protected virtual void RefreshBtnState() { }

	// RVA: 0x249577C Offset: 0x249577C VA: 0x249577C
	protected void HideDetailUI() { }

	// RVA: 0x249034C Offset: 0x249034C VA: 0x249034C
	private void CheckNeedShowRewardBtn() { }

	// RVA: 0x2496F90 Offset: 0x2496F90 VA: 0x2496F90
	private void OnFastSendGiftPanelClose() { }

	// RVA: 0x2496FF0 Offset: 0x2496FF0 VA: 0x2496FF0
	private void ShowClanMatchResult() { }

	// RVA: 0x249717C Offset: 0x249717C VA: 0x249717C
	public void SetTimeCutDown() { }

	// RVA: 0x24971DC Offset: 0x24971DC VA: 0x24971DC Slot: 117
	protected virtual void SetResultDescTextByRank(MatchStats stats) { }

	// RVA: 0x24975E4 Offset: 0x24975E4 VA: 0x24975E4
	private int SortSpectator(SpectatorInteractionInfo a, SpectatorInteractionInfo b) { }

	// RVA: 0x248F58C Offset: 0x248F58C VA: 0x248F58C
	private void AddExtraPlayerDataForMatchResult(ulong accountID, ulong localPlayerID, bool isFriend = false, string region = "", string nickName = "", bool isSameTeam = true, List<SpectatorInteractionInfo> spectatorDataList) { }

	// RVA: 0x2488AC4 Offset: 0x2488AC4 VA: 0x2488AC4
	private void OnMatchResultNoResultFound() { }

	// RVA: 0x24978BC Offset: 0x24978BC VA: 0x24978BC
	private void OnMatchResultLikeCountChange(ulong account_id, bool isSamo) { }

	// RVA: 0x2497AB8 Offset: 0x2497AB8 VA: 0x2497AB8
	private void OnMVPLikeButtonPress() { }

	// RVA: 0x2497BC0 Offset: 0x2497BC0 VA: 0x2497BC0
	private void HandleExtraPlayerDataOnMVPLikeButtonPress(ExtraPlayerDataForMatchResult extraData) { }

	// RVA: 0x2484B84 Offset: 0x2484B84 VA: 0x2484B84
	private void SendLikeAccountIds() { }

	// RVA: 0x2497CD4 Offset: 0x2497CD4 VA: 0x2497CD4
	private void OnMatchResultFakeLikeRec(ulong like) { }

	// RVA: 0x2497F6C Offset: 0x2497F6C VA: 0x2497F6C
	private void OnMatchResultLikeRec(UiMatchResultLikepopupContext data) { }

	// RVA: 0x2490A38 Offset: 0x2490A38 VA: 0x2490A38
	private void OnMatchResultShowProfileInfo(bool isShow) { }

	// RVA: 0x24988AC Offset: 0x24988AC VA: 0x24988AC
	protected void FindOnePersonSendFakeLikeFromList(List<TeammateStats> likeList, ulong myAccountID) { }

	// RVA: 0x2485204 Offset: 0x2485204 VA: 0x2485204
	private void ShowLikeListPopup() { }

	// RVA: 0x2498A68 Offset: 0x2498A68 VA: 0x2498A68
	private void ShowLikePopup(string msg) { }

	// RVA: 0x249057C Offset: 0x249057C VA: 0x249057C
	private void CreateMVPAvatarInMatchResult(List<PlayerData> players, bool win) { }

	// RVA: 0x248FF08 Offset: 0x248FF08 VA: 0x248FF08
	private bool MatchStatsValidationForUGC() { }

	// RVA: 0x2498BEC Offset: 0x2498BEC VA: 0x2498BEC Slot: 118
	protected virtual void RefershMatchAchievementIcon(MatchStats stats) { }

	// RVA: 0x2498C50 Offset: 0x2498C50 VA: 0x2498C50 Slot: 119
	protected virtual int SortPlayerData(PlayerData player1, PlayerData player2) { }

	// RVA: 0x2498D7C Offset: 0x2498D7C VA: 0x2498D7C Slot: 120
	protected virtual int SortTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x2498E80 Offset: 0x2498E80 VA: 0x2498E80
	public static int SortMatchTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x2498F2C Offset: 0x2498F2C VA: 0x2498F2C Slot: 121
	protected virtual bool NeedReSortByTeamIndex() { }

	// RVA: 0x2498F80 Offset: 0x2498F80 VA: 0x2498F80
	protected void ReSortByTeamIndex(List<TeammateStats> list) { }

	// RVA: 0x2499094 Offset: 0x2499094 VA: 0x2499094
	protected int SortTeammateDataByTeamIndex(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x249914C Offset: 0x249914C VA: 0x249914C Slot: 122
	protected virtual int[] GetInfoTypes() { }

	// RVA: 0x24991AC Offset: 0x24991AC VA: 0x24991AC Slot: 123
	protected virtual int[] GetInfoTypesData() { }

	// RVA: 0x249022C Offset: 0x249022C VA: 0x249022C
	protected int[] GetInfoTypesForUGC(UGCMatchStats stats) { }

	// RVA: 0x2499264 Offset: 0x2499264 VA: 0x2499264 Slot: 124
	protected virtual void OnChangePageType() { }

	// RVA: 0x2499548 Offset: 0x2499548 VA: 0x2499548 Slot: 125
	protected virtual void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x24995AC Offset: 0x24995AC VA: 0x24995AC Slot: 126
	protected virtual void OnShowDetailUI(bool show) { }

	// RVA: 0x2499610 Offset: 0x2499610 VA: 0x2499610 Slot: 127
	protected virtual bool CanShowHighlightTips() { }

	// RVA: 0x2499670 Offset: 0x2499670 VA: 0x2499670 Slot: 128
	protected virtual void OnShowAvatarInfoUI() { }

	// RVA: 0x24996CC Offset: 0x24996CC VA: 0x24996CC Slot: 129
	protected virtual void OnUpdate(float delta) { }

	// RVA: 0x249973C Offset: 0x249973C VA: 0x249973C Slot: 130
	protected virtual List<PlayerData> CreateShowAvatarPlayerData() { }

	// RVA: 0x2499C98 Offset: 0x2499C98 VA: 0x2499C98
	private List<PlayerData> CreateHonorChallengeShowAvatarPlayerData() { }

	// RVA: 0x2499FBC Offset: 0x2499FBC VA: 0x2499FBC Slot: 131
	protected virtual EMatchResultIsWin CheckIsWin(MatchStats stats) { }

	// RVA: 0x24902A8 Offset: 0x24902A8 VA: 0x24902A8
	protected EMatchResultIsWin CheckIsWinForUGC(MatchStats stats) { }

	// RVA: 0x249A094 Offset: 0x249A094 VA: 0x249A094 Slot: 132
	public virtual void CloseReportAndBlock() { }

	// RVA: 0x249A27C Offset: 0x249A27C VA: 0x249A27C Slot: 133
	protected virtual bool CheckIsWinTeamPlayerForSpectator(HMGPJFPFGNN playerID) { }

	// RVA: 0x249A2F0 Offset: 0x249A2F0 VA: 0x249A2F0 Slot: 134
	protected virtual bool IsNeedShowAvatar() { }

	// RVA: 0x249A350 Offset: 0x249A350 VA: 0x249A350 Slot: 83
	protected override void OnShareBtnClick() { }

	[IDTag(1)]
	// RVA: 0x248DD48 Offset: 0x248DD48 VA: 0x248DD48
	public static string SetMatchResultPlayerInfoString(UISprite sprite, EMatchResultPlayerInfoType type) { }

	// RVA: 0x249A4A4 Offset: 0x249A4A4 VA: 0x249A4A4
	public BriefClanInfo GetMyTeamBriefClanInfo(MatchStats stats) { }

	// RVA: 0x2490D24 Offset: 0x2490D24 VA: 0x2490D24
	private void RefeshShareBtnIcon(MatchStats stats) { }

	[IDTag(0)]
	// RVA: 0x248D310 Offset: 0x248D310 VA: 0x248D310
	public static string SetMatchResultPlayerInfoString(UILabel label, EMatchResultPlayerInfoType type) { }

	// RVA: 0x249A6CC Offset: 0x249A6CC VA: 0x249A6CC Slot: 135
	public virtual void RefreshUISkinChange() { }

	// RVA: 0x249A728 Offset: 0x249A728 VA: 0x249A728
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x249A8FC Offset: 0x249A8FC VA: 0x249A8FC
	private void <OnUIOpen>b__187_0(bool res) { }

	[CompilerGenerated]
	// RVA: 0x249A904 Offset: 0x249A904 VA: 0x249A904
	private bool <PrepareShowAvatarDataInternal>b__193_0(PlayerData item) { }

	[CompilerGenerated]
	// RVA: 0x249A934 Offset: 0x249A934 VA: 0x249A934
	private UIHudResultShowBaseController.AvatarProfileInfo <PrepareShowAvatarDataInternal>b__193_1(PlayerData x) { }

	[CompilerGenerated]
	// RVA: 0x249A970 Offset: 0x249A970 VA: 0x249A970
	private bool <PrepareShowAvatarDataInternalForUGC>b__201_0(UGCTeamStats item) { }

	[CompilerGenerated]
	// RVA: 0x249A9A8 Offset: 0x249A9A8 VA: 0x249A9A8
	private bool <PrepareShowAvatarDataInternalForUGC>b__201_1(UGCPlayerStats x) { }

	[CompilerGenerated]
	// RVA: 0x249A9E0 Offset: 0x249A9E0 VA: 0x249A9E0
	private bool <PrepareShowAvatarDataInternalForUGC>b__201_2(PlayerData item) { }

	[CompilerGenerated]
	// RVA: 0x249AA18 Offset: 0x249AA18 VA: 0x249AA18
	private bool <IsAllTeammatesInSamePreFormedGroup>b__222_0(TeammateStats t) { }

	[CompilerGenerated]
	// RVA: 0x249AA48 Offset: 0x249AA48 VA: 0x249AA48
	private void <CheckAndShowInstantSurvey>b__253_0() { }

	[CompilerGenerated]
	// RVA: 0x249AA50 Offset: 0x249AA50 VA: 0x249AA50
	private bool <SetResultDescTextByRank>b__284_0(UGCTeamStats item) { }

	// RVA: 0x249AA88 Offset: 0x249AA88 VA: 0x249AA88
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x249AA90 Offset: 0x249AA90 VA: 0x249AA90
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x249AA98 Offset: 0x249AA98 VA: 0x249AA98
	public void <>iFixBaseProxy_OnShareBtnClick() { }

	// RVA: 0x249AAA0 Offset: 0x249AAA0 VA: 0x249AAA0
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x249AAA8 Offset: 0x249AAA8 VA: 0x249AAA8
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x249AAB0 Offset: 0x249AAB0 VA: 0x249AAB0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x249AAB8 Offset: 0x249AAB8 VA: 0x249AAB8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x249AAC0 Offset: 0x249AAC0 VA: 0x249AAC0
	public void <>iFixBaseProxy_OnMatchStatsChange(MatchStats P0, MatchIncome P1) { }

	// RVA: 0x249AAC8 Offset: 0x249AAC8 VA: 0x249AAC8
	public void <>iFixBaseProxy_PrepareShowAvatarData(out List<PlayerData> P0, out List<UIHudResultShowBaseController.AvatarProfileInfo> P1) { }

	// RVA: 0x249AAD0 Offset: 0x249AAD0 VA: 0x249AAD0
	public void <>iFixBaseProxy_ReturnToLobby() { }

	// RVA: 0x249AAD8 Offset: 0x249AAD8 VA: 0x249AAD8
	public bool <>iFixBaseProxy_NeedUseNewMatchEndProcess() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17862
{

	// Fields
	public static readonly UIHudMatchResultBaseController.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__202_0; // 0x8
	public static Predicate<TeammateStats> <>9__248_0; // 0x10
	public static Predicate<uint> <>9__250_0; // 0x18
	public static Converter<TeammateStats, FriendInfo> <>9__275_0; // 0x20

	// Methods

	// RVA: 0x249FBC0 Offset: 0x249FBC0 VA: 0x249FBC0
	private static void .cctor() { }

	// RVA: 0x249FC24 Offset: 0x249FC24 VA: 0x249FC24
	public void .ctor() { }

	// RVA: 0x249FC2C Offset: 0x249FC2C VA: 0x249FC2C
	internal void <ReturnToLobby>b__202_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x249FC30 Offset: 0x249FC30 VA: 0x249FC30
	internal bool <CheckAndPopTeammateRecommand>b__248_0(TeammateStats info) { }

	// RVA: 0x249FC98 Offset: 0x249FC98 VA: 0x249FC98
	internal bool <CheckAndPopFriendRecommand>b__250_0(uint type) { }

	// RVA: 0x249FCA4 Offset: 0x249FCA4 VA: 0x249FCA4
	internal FriendInfo <OnClickFastSendGiftBtn>b__275_0(TeammateStats teamMate) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass248_0 // TypeDefIndex: 17863
{

	// Fields
	public TeammateStats res; // 0x10

	// Methods

	// RVA: 0x249FCB0 Offset: 0x249FCB0 VA: 0x249FCB0
	public void .ctor() { }

	// RVA: 0x249FCB8 Offset: 0x249FCB8 VA: 0x249FCB8
	internal bool <CheckAndPopTeammateRecommand>b__1(TeammateStats info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass299_0 // TypeDefIndex: 17864
{

	// Fields
	public UIHudMatchResultBaseController <>4__this; // 0x10
	public UGCMatchStats ugcMatchStates; // 0x18

	// Methods

	// RVA: 0x249FCFC Offset: 0x249FCFC VA: 0x249FCFC
	public void .ctor() { }

	// RVA: 0x249FD04 Offset: 0x249FD04 VA: 0x249FD04
	internal bool <MatchStatsValidationForUGC>b__0(UGCTeamStats item) { }

	// RVA: 0x249FD44 Offset: 0x249FD44 VA: 0x249FD44
	internal bool <MatchStatsValidationForUGC>b__1(UGCPlayerStats item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCallFakeThumUpForBRTutorial>d__209 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17865
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public List<ulong> AIPlayerIDs; // 0x20
	public int nums; // 0x28
	private int <count>5__2; // 0x2C
	private int <i>5__3; // 0x30
	private int <AIPlayerIdIndex>5__4; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x249FD74 Offset: 0x249FD74 VA: 0x249FD74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x249FDA0 Offset: 0x249FDA0 VA: 0x249FDA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x249FDA4 Offset: 0x249FDA4 VA: 0x249FDA4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x249FFDC Offset: 0x249FFDC VA: 0x249FFDC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x249FFE4 Offset: 0x249FFE4 VA: 0x249FFE4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24A0024 Offset: 0x24A0024 VA: 0x24A0024 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCallFakeThumUpForCSTutorial>d__210 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17866
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public List<ulong> AIPlayerIDs; // 0x20
	private int <count>5__2; // 0x28
	private int <i>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24A002C Offset: 0x24A002C VA: 0x24A002C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24A0058 Offset: 0x24A0058 VA: 0x24A0058 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24A005C Offset: 0x24A005C VA: 0x24A005C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24A0278 Offset: 0x24A0278 VA: 0x24A0278 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24A0280 Offset: 0x24A0280 VA: 0x24A0280 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24A02C0 Offset: 0x24A02C0 VA: 0x24A02C0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayGoToMvp>d__234 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17867
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMatchResultBaseController <>4__this; // 0x20
	private uint <maxFrameToWait>5__2; // 0x28
	private int <currentFrame>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24A02C8 Offset: 0x24A02C8 VA: 0x24A02C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24A02F4 Offset: 0x24A02F4 VA: 0x24A02F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24A02F8 Offset: 0x24A02F8 VA: 0x24A02F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24A03B4 Offset: 0x24A03B4 VA: 0x24A03B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24A03BC Offset: 0x24A03BC VA: 0x24A03BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24A03FC Offset: 0x24A03FC VA: 0x24A03FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadTrainingTipAfterEntryAnimation>d__241 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17868
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMatchResultBaseController <>4__this; // 0x20
	public List<uint> contents; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24A0404 Offset: 0x24A0404 VA: 0x24A0404
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24A0430 Offset: 0x24A0430 VA: 0x24A0430 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24A0434 Offset: 0x24A0434 VA: 0x24A0434 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24A081C Offset: 0x24A081C VA: 0x24A081C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24A0824 Offset: 0x24A0824 VA: 0x24A0824 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24A0864 Offset: 0x24A0864 VA: 0x24A0864 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayDataToNormalChangeAnim>d__267 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17869
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMatchResultBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24A086C Offset: 0x24A086C VA: 0x24A086C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24A0898 Offset: 0x24A0898 VA: 0x24A0898 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24A089C Offset: 0x24A089C VA: 0x24A089C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24A0B74 Offset: 0x24A0B74 VA: 0x24A0B74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24A0B7C Offset: 0x24A0B7C VA: 0x24A0B7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24A0BBC Offset: 0x24A0BBC VA: 0x24A0BBC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayNormalToDataChangeAnim>d__268 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17870
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMatchResultBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24A0BC4 Offset: 0x24A0BC4 VA: 0x24A0BC4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24A0BF0 Offset: 0x24A0BF0 VA: 0x24A0BF0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24A0BF4 Offset: 0x24A0BF4 VA: 0x24A0BF4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24A0ECC Offset: 0x24A0ECC VA: 0x24A0ECC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24A0ED4 Offset: 0x24A0ED4 VA: 0x24A0ED4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24A0F14 Offset: 0x24A0F14 VA: 0x24A0F14 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
