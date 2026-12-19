// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIMatchNpc_MainController : UINavigationController, IUIModelDataChangeObserver, IGuideQueueContainer, IBigEventTemplateIdentifier // TypeDefIndex: 14938
{

	// Fields
	private const string GUIDE_STEP1_KEY = "CustomEventMatchNPC_GuideStep1";
	private const string GUIDE_STEP2_KEY = "CustomEventMatchNPC_GuideStep2";
	private const string GUIDE_STEP3_KEY = "CustomEventMatchNPC_GuideStep3";
	private const int MillisecondToSecond = 1000;
	private const int LogTimeDigit = 1;
	private UIMatchNpc_MainView m_View; // 0x128
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x130
	private UIModelBigEvent_MatchNPC m_ModelBigEventMatchNpc; // 0x138
	private List<UIBigEvent_Template_BtnItemBaseController> m_LeftBtnCtrls; // 0x140
	private uint m_NextStoryId; // 0x148
	private uint m_NowStoryId; // 0x14C
	private uint m_CurrentDialogStartStoryID; // 0x150
	private double m_CurrentDialogStartTimestamp; // 0x158
	private BigEventMatchNpcStoryType m_LastStoryShowType; // 0x160
	private Action m_OnStoryFinished; // 0x168
	private uint m_LastCharType; // 0x170
	private List<UIMatchNpc_RewardBoxItemController> m_ShowRewardBoxItemList; // 0x178
	private UIMatchNpc_RepeatRewardPrePopController m_RepeatRewardPopWnd; // 0x180
	private UIBigEvent_MatchNPC_TokenItemController m_TokenCtrl; // 0x188
	private BigEventMatchNpcCharPos m_PlayerPos; // 0x190
	private const uint LEFT_CHARTALK = 1;
	private const uint RIGHT_CHARTALK = 2;
	private const uint NARRATION = 3;
	private uint m_PlayerProcessMax; // 0x194
	private uint m_NpcProcessMax; // 0x198
	private uint m_PlayerTotalProcess; // 0x19C
	private bool m_ShowRedDotTexture; // 0x1A0
	private uint m_PlayerBeforeAddTokenProcessValue; // 0x1A4
	private uint m_PlayerBeforeTurnFinishedTotalProcessValue; // 0x1A8
	private GuideQueue m_GuideQueue; // 0x1B0
	private Coroutine m_DelayRunGuideQueueCoroutine; // 0x1B8
	private GameObject m_PlayerWinIcon; // 0x1C0
	private GameObject m_NpcWinIcon; // 0x1C8
	private bool m_PlayerWinInThisTurn; // 0x1D0
	private Vector3 m_LNpcBeginFlyInEffectPos; // 0x1D4
	private Vector3 m_RNpcBeginFlyInEffectPos; // 0x1E0
	private uint m_NowStoryProcessAmount; // 0x1EC
	private ulong HourToSec; // 0x1F0
	private static int SINGLEDIALOGMAXSHOWCHAR; // 0x0
	private BigEventMatchNpcStoryType m_NowStoryShowType; // 0x1F8
	private AudioResource m_WriterTypeSound; // 0x200
	private AudioResource m_LoopUpgradeSound; // 0x208
	private bool m_ShowSingleDialogTypeEffect; // 0x210
	private bool m_ShowSpecialDialogTypeEffect; // 0x211
	private uint m_DialogWriterSoundDelaycallID; // 0x214
	private uint m_GuideDelayID; // 0x218
	private uint m_AnimationInEffectDelayCall; // 0x21C
	private bool isFirstInMatchNPC; // 0x220
	private bool m_isTotalProcessUseCdn; // 0x221
	private bool m_hasInitTemplateUI; // 0x222
	private ResourceID m_TokenToCharProcessVFXResID; // 0x224
	private GameObject m_TokenToCharProcessVFXResGO; // 0x228
	private ResourceID m_GainCharProcessVFXResID; // 0x230
	private GameObject m_GainCharProcessVFXResGO; // 0x238
	private ResourceID m_GainTotalProcessNPCVFXResID; // 0x240
	private GameObject m_GainTotalProcessNPCVFXResGO; // 0x248
	private ResourceID m_GainTotalProcessPlayerVFXResID; // 0x250
	private GameObject m_GainTotalProcessPlayerVFXResGO; // 0x258
	private ResourceID m_LeftFlyInEffectToTotalProcessVFXResID; // 0x260
	private GameObject m_LeftFlyInEffectToTotalProcessVFXResGO; // 0x268
	private ResourceID m_RightFlyInEffectToTotalProcessVFXResID; // 0x270
	private GameObject m_RightFlyInEffectToTotalProcessVFXResGO; // 0x278
	private ResourceID m_ShowResultBtnVFXResID; // 0x280
	private GameObject m_ShowResultBtnVFXResGO; // 0x288
	private ResourceID m_AddTokenBtnVFXResID; // 0x290
	private GameObject m_AddTokenBtnVFXResGO; // 0x298
	private ResourceID m_NpcUpGradeProcessEffectVFXResID; // 0x2A0
	private GameObject m_NpcUpGradeProcessEffectVFXGO; // 0x2A8
	private ResourceID m_WeakEnvironmentVFXResID; // 0x2B0
	private GameObject m_WeakEnvironmentVFXResGO; // 0x2B8
	private ResourceID m_DivideIconVFXResID; // 0x2C0
	private GameObject m_DivideIconVFXResGO; // 0x2C8
	private bool m_ShowGainProcessPlayerUp; // 0x2D0
	private Coroutine m_PlayProceeUpgradeCoroutine; // 0x2D8
	private Coroutine m_PlayTotalProcessUpgradeCoroutine; // 0x2E0
	private const string SpecialDialogInAnimation = "UIFX_Common_UIMatch_Main_In";
	private const string SpecialDialogOutAnimation = "UIFX_Common_UIMatch_Main_Out";
	private const string SpecialDialogRoleInAnimation = "UIFX_UIMatchNpc_Role_In";
	private UIButton m_AddTokenBtn; // 0x2E8
	private bool m_AddTokenShowNormal; // 0x2F0
	private UIButton m_TurnFinishedBtn; // 0x2F8
	private uint m_OpenSkipBtnDelayCall; // 0x300
	private ulong m_LastClickTimeStamp; // 0x308
	private static ulong TIMEGAP; // 0x8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x310
	private ulong countDownDetalTimeRefreshNpcProcess; // 0x318
	private uint preProcessDetalTime; // 0x320
	private uint m_CloseWndCount; // 0x324
	private uint m_NeedCloseWnd; // 0x328
	private bool m_ShowTypeEffect; // 0x32C
	private string m_NextShowStoryContent; // 0x330

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17A9478 Offset: 0x17A9478 VA: 0x17A9478 Slot: 86
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17A94D0 Offset: 0x17A94D0 VA: 0x17A94D0 Slot: 83
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17A94D8 Offset: 0x17A94D8 VA: 0x17A94D8
	public void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17A94E0 Offset: 0x17A94E0 VA: 0x17A94E0 Slot: 85
	public void OnTemplateUIInit() { }

	// RVA: 0x17A9C20 Offset: 0x17A9C20 VA: 0x17A9C20
	public static ResourceID GetResourceID() { }

	// RVA: 0x17A9CCC Offset: 0x17A9CCC VA: 0x17A9CCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17AA7C8 Offset: 0x17AA7C8 VA: 0x17AA7C8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x17AAEF0 Offset: 0x17AAEF0 VA: 0x17AAEF0
	public static string PlayerFirstInMatchNpcActivity() { }

	// RVA: 0x17AB048 Offset: 0x17AB048 VA: 0x17AB048
	private void CheckPlayerFirstInMatchNpcBigEvent() { }

	// RVA: 0x17A9768 Offset: 0x17A9768 VA: 0x17A9768
	private void CheckShowPopUpPeakDayWnd() { }

	// RVA: 0x17AB764 Offset: 0x17AB764 VA: 0x17AB764
	private void InitCDN() { }

	// RVA: 0x17AB6C0 Offset: 0x17AB6C0 VA: 0x17AB6C0
	private void InitUserInBigEventWndPlayDialog() { }

	// RVA: 0x17AEFD0 Offset: 0x17AEFD0 VA: 0x17AEFD0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x17AF02C Offset: 0x17AF02C VA: 0x17AF02C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x17AF6A8 Offset: 0x17AF6A8 VA: 0x17AF6A8 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x17AB81C Offset: 0x17AB81C VA: 0x17AB81C
	private void InitLeftTopTitleCDNAndOpenTime() { }

	// RVA: 0x17ABA7C Offset: 0x17ABA7C VA: 0x17ABA7C
	private void InitTokenOwnedShowState() { }

	// RVA: 0x17AF7EC Offset: 0x17AF7EC VA: 0x17AF7EC
	private void RefreshTokenOwnNumAndCanAddNum() { }

	// RVA: 0x17AB55C Offset: 0x17AB55C VA: 0x17AB55C
	private void ShowPeakDayPopWnd() { }

	// RVA: 0x17ABDA4 Offset: 0x17ABDA4 VA: 0x17ABDA4
	private void InitLeftBtnGrid() { }

	// RVA: 0x17AF9D4 Offset: 0x17AF9D4 VA: 0x17AF9D4
	private void InitLeftBtnCtrls() { }

	// RVA: 0x17AC454 Offset: 0x17AC454 VA: 0x17AC454
	private void InitCenterCDNPic() { }

	// RVA: 0x17ADF58 Offset: 0x17ADF58 VA: 0x17ADF58
	private void InitCentreCharactarProcessNum() { }

	// RVA: 0x17AFF94 Offset: 0x17AFF94 VA: 0x17AFF94
	private void InitIsYouTagShowState() { }

	// RVA: 0x17B009C Offset: 0x17B009C VA: 0x17B009C
	private void OnInitCountDownUpdateCallBack() { }

	// RVA: 0x17B01C0 Offset: 0x17B01C0 VA: 0x17B01C0
	private void RefreshCountDownBeginTime() { }

	// RVA: 0x17B02D4 Offset: 0x17B02D4 VA: 0x17B02D4
	private void CountDownUpdateRefreshNpcProcess() { }

	// RVA: 0x17B03CC Offset: 0x17B03CC VA: 0x17B03CC
	private void CheckCountDownFinishedNpcProcess() { }

	// RVA: 0x17B0464 Offset: 0x17B0464 VA: 0x17B0464
	private void RefreshNpcCountDownLabel() { }

	// RVA: 0x17ADA00 Offset: 0x17ADA00 VA: 0x17ADA00
	private void InitSpecialDialogCdn() { }

	// RVA: 0x17ADD20 Offset: 0x17ADD20 VA: 0x17ADD20
	private void InitRightRewardShow() { }

	// RVA: 0x17B09B8 Offset: 0x17B09B8 VA: 0x17B09B8
	private void CheckIsTotalProcessUseCdn() { }

	// RVA: 0x17B1160 Offset: 0x17B1160 VA: 0x17B1160
	private void RefreshTotalProcess() { }

	// RVA: 0x17B0FF8 Offset: 0x17B0FF8 VA: 0x17B0FF8
	private void InitRepeatRewardItem() { }

	// RVA: 0x17B1280 Offset: 0x17B1280 VA: 0x17B1280
	private void OnRepeatRewardBtnClick() { }

	// RVA: 0x17B0A78 Offset: 0x17B0A78 VA: 0x17B0A78
	private void InitRewardBoxItemShow() { }

	// RVA: 0x17B169C Offset: 0x17B169C VA: 0x17B169C
	private bool IsDialogProcessing() { }

	// RVA: 0x17B179C Offset: 0x17B179C VA: 0x17B179C
	private void SendLogOnDialogFinished() { }

	// RVA: 0x17AA004 Offset: 0x17AA004 VA: 0x17AA004
	private void AddEventDelegate() { }

	// RVA: 0x17B1A54 Offset: 0x17B1A54 VA: 0x17B1A54
	private void OnSkipBtnClick() { }

	// RVA: 0x17B203C Offset: 0x17B203C VA: 0x17B203C
	private void OnBgDialogClick() { }

	// RVA: 0x17B2210 Offset: 0x17B2210 VA: 0x17B2210
	private void ClaimReward(uint process_amount, bool claimed_special) { }

	// RVA: 0x17B22D4 Offset: 0x17B22D4 VA: 0x17B22D4
	private void ShowRewardPopWnd(AutoOpenIntegrationData ctx) { }

	// RVA: 0x17B2458 Offset: 0x17B2458 VA: 0x17B2458
	protected void OnFirstComeinAnimationClose() { }

	// RVA: 0x17B25C8 Offset: 0x17B25C8 VA: 0x17B25C8
	private void InitMainGameShow() { }

	// RVA: 0x17B26AC Offset: 0x17B26AC VA: 0x17B26AC
	private void OnTurnResultWndOkBtnClick() { }

	// RVA: 0x17B29C4 Offset: 0x17B29C4 VA: 0x17B29C4
	private void AddTokenBtnClick() { }

	// RVA: 0x17B2DAC Offset: 0x17B2DAC VA: 0x17B2DAC
	private void OnTurnFinishedBtnClick() { }

	// RVA: 0x17B2F0C Offset: 0x17B2F0C VA: 0x17B2F0C
	private void PauseCounDownLabel() { }

	// RVA: 0x17B2F8C Offset: 0x17B2F8C VA: 0x17B2F8C
	private void OnMissionEntranceBtnClick() { }

	// RVA: 0x17B315C Offset: 0x17B315C VA: 0x17B315C
	private void OnRuleBtnClick() { }

	// RVA: 0x17B3380 Offset: 0x17B3380 VA: 0x17B3380
	private void OnCountDownloadBtnClick() { }

	// RVA: 0x17B3698 Offset: 0x17B3698 VA: 0x17B3698
	private void OnCloseBtnClick() { }

	// RVA: 0x17AEC9C Offset: 0x17AEC9C VA: 0x17AEC9C
	private void ShowDiaglog(BigEventMatchNpcTriggerDialogState state, Action onStoryFinished) { }

	// RVA: 0x17B3750 Offset: 0x17B3750 VA: 0x17B3750
	private void InitSingleDialogTalkContent(CustomEventMatchNPCStoryDesc story_item) { }

	// RVA: 0x17B4640 Offset: 0x17B4640 VA: 0x17B4640
	private void InitNextShowStoryString(string story_content) { }

	// RVA: 0x17B4490 Offset: 0x17B4490 VA: 0x17B4490
	private bool IsInTypeWriteEffect() { }

	// RVA: 0x17B1C48 Offset: 0x17B1C48 VA: 0x17B1C48
	private void StopTypeEffectSound() { }

	// RVA: 0x17B44E8 Offset: 0x17B44E8 VA: 0x17B44E8
	private void ResetSingleDialogWriteSoundState() { }

	// RVA: 0x17B4784 Offset: 0x17B4784 VA: 0x17B4784
	private void ResetSpecialWriterSoundState() { }

	// RVA: 0x17B48DC Offset: 0x17B48DC VA: 0x17B48DC
	private void OnLNpcSingleDialogMaskClick() { }

	// RVA: 0x17B498C Offset: 0x17B498C VA: 0x17B498C
	private void OnRNpcSingleDialogMaskClick() { }

	// RVA: 0x17B4A3C Offset: 0x17B4A3C VA: 0x17B4A3C
	private void OnNextSingleDialogBtnClick() { }

	// RVA: 0x17B4BC4 Offset: 0x17B4BC4 VA: 0x17B4BC4
	private void InitSpecialDialogCharNameShow() { }

	// RVA: 0x17B3F18 Offset: 0x17B3F18 VA: 0x17B3F18
	private void InitSpecialDialogSpeak(CustomEventMatchNPCStoryDesc storyItem) { }

	// RVA: 0x17B508C Offset: 0x17B508C VA: 0x17B508C
	private void OpenSkipBtn() { }

	// RVA: 0x17B5034 Offset: 0x17B5034 VA: 0x17B5034
	private void InitSpecialDialogShowStateNarration() { }

	// RVA: 0x17B4EF8 Offset: 0x17B4EF8 VA: 0x17B4EF8
	private void InitSpecialDialogShowStatePlayerTalk() { }

	// RVA: 0x17B4CA8 Offset: 0x17B4CA8 VA: 0x17B4CA8
	private void InitSpecialDialogShowStateFromNarrationToPlayerTalk() { }

	// RVA: 0x17B4DD0 Offset: 0x17B4DD0 VA: 0x17B4DD0
	private void InitSpecialDialogShowStateFromPlayerTalkToNarration() { }

	// RVA: 0x17B3E34 Offset: 0x17B3E34 VA: 0x17B3E34
	private void HideAllYouTag() { }

	// RVA: 0x17B1DD0 Offset: 0x17B1DD0 VA: 0x17B1DD0
	private void OnTPSpecialDialogNextBtnClick() { }

	// RVA: 0x17AE194 Offset: 0x17AE194 VA: 0x17AE194
	private void InitRedDotShowState() { }

	// RVA: 0x17ADFD0 Offset: 0x17ADFD0 VA: 0x17ADFD0
	private void InitShowCentreBtnState() { }

	// RVA: 0x17B5364 Offset: 0x17B5364 VA: 0x17B5364
	private void HideNpcUpgradeEffect() { }

	// RVA: 0x17B5570 Offset: 0x17B5570 VA: 0x17B5570
	private void ShowNpcUpgradeEffect() { }

	// RVA: 0x17AB394 Offset: 0x17AB394 VA: 0x17AB394
	private void PlayTwonPersonInTalkAnim(bool playSound = true) { }

	// RVA: 0x17B5164 Offset: 0x17B5164 VA: 0x17B5164
	private void PlayTwoPersonOutTalkAnim() { }

	// RVA: 0x17B0920 Offset: 0x17B0920 VA: 0x17B0920
	private bool CheckThisTurnFinished() { }

	// RVA: 0x17B2190 Offset: 0x17B2190 VA: 0x17B2190
	private bool CheckThisTurnPlayerIsWin() { }

	// RVA: 0x17B59AC Offset: 0x17B59AC VA: 0x17B59AC
	private bool CheckUserHaveToken() { }

	// RVA: 0x17AF8F8 Offset: 0x17AF8F8 VA: 0x17AF8F8
	private uint GetAddMaxTokenNum() { }

	// RVA: 0x17B5A7C Offset: 0x17B5A7C VA: 0x17B5A7C
	private uint PlayerCanAddTokenMaxCount() { }

	// RVA: 0x17B5428 Offset: 0x17B5428 VA: 0x17B5428
	private void ShowTurnFinishedBtn() { }

	// RVA: 0x17B56B8 Offset: 0x17B56B8 VA: 0x17B56B8
	private void ShowTokenAddBtn() { }

	// RVA: 0x17B5B88 Offset: 0x17B5B88 VA: 0x17B5B88
	private void RefresRightTotalProcessBar() { }

	// RVA: 0x17AFC80 Offset: 0x17AFC80 VA: 0x17AFC80
	private void RefreshPlayerAndNpcProcess(bool onlyRefreshNpc = false) { }

	// RVA: 0x17B5DA4 Offset: 0x17B5DA4 VA: 0x17B5DA4
	private void InitPlayerAndNpcProcessLabelText(UILabel playerLabel, UILabel npcLabel, UIProgressBar playerProcessBar, UIProgressBar npcProcessBar, bool onlyRefreshNpc = false) { }

	// RVA: 0x17AE42C Offset: 0x17AE42C VA: 0x17AE42C
	private void RefreshCloseBtnShowState() { }

	// RVA: 0x17B6110 Offset: 0x17B6110 VA: 0x17B6110
	private void CancelBtnAble() { }

	// RVA: 0x17B6254 Offset: 0x17B6254 VA: 0x17B6254
	private void EnableBtnClick() { }

	// RVA: 0x17B6398 Offset: 0x17B6398 VA: 0x17B6398
	private void RefreshAddTokenEffect() { }

	// RVA: 0x17B6540 Offset: 0x17B6540 VA: 0x17B6540
	private void InitEffectShowState() { }

	// RVA: 0x17B8644 Offset: 0x17B8644 VA: 0x17B8644
	private void InitNpcUpgradeEffect() { }

	// RVA: 0x17B8A04 Offset: 0x17B8A04 VA: 0x17B8A04
	private void InitEnvironmentWeakEffect() { }

	// RVA: 0x17B65E8 Offset: 0x17B65E8 VA: 0x17B65E8
	private void InitFirstComeInEffect() { }

	// RVA: 0x17B8548 Offset: 0x17B8548 VA: 0x17B8548
	private void InitTypeWriterVFX() { }

	// RVA: 0x17B66BC Offset: 0x17B66BC VA: 0x17B66BC
	private void InitFlyInEffectPositionTween() { }

	// RVA: 0x17B8C8C Offset: 0x17B8C8C VA: 0x17B8C8C
	private void InitDivideIconVFX() { }

	// RVA: 0x17B2744 Offset: 0x17B2744 VA: 0x17B2744
	private void PlayTurnFinishedNpcAndPlayerFlyInEffect() { }

	// RVA: 0x17B8FF8 Offset: 0x17B8FF8 VA: 0x17B8FF8
	private void PlayAddTokenEffectFlyInEffect() { }

	// RVA: 0x17B93D8 Offset: 0x17B93D8 VA: 0x17B93D8
	private void OnAddTokenFlyInEffectFinished() { }

	// RVA: 0x17B9558 Offset: 0x17B9558 VA: 0x17B9558
	private void OnTurnFinishedLFlyInEffectFinished() { }

	// RVA: 0x17B97D0 Offset: 0x17B97D0 VA: 0x17B97D0
	private void OnTurnFinishedRFlyInEffectFinished() { }

	// RVA: 0x17B7A68 Offset: 0x17B7A68 VA: 0x17B7A68
	private void InitTotalProcessUpEffect() { }

	// RVA: 0x17B75FC Offset: 0x17B75FC VA: 0x17B75FC
	private void InitAddTokenUpgradeEffect() { }

	// RVA: 0x17B8278 Offset: 0x17B8278 VA: 0x17B8278
	private void InitShowResultBtnEffect() { }

	// RVA: 0x17B7FA8 Offset: 0x17B7FA8 VA: 0x17B7FA8
	private void InitAddTokenBtnEffect() { }

	// RVA: 0x17B9668 Offset: 0x17B9668 VA: 0x17B9668
	private void PlayTotalProcessUpEffect() { }

	// RVA: 0x17B94AC Offset: 0x17B94AC VA: 0x17B94AC
	private void PlayAddTokenUpgradeEffect() { }

	[IteratorStateMachine]
	// RVA: 0x17B9968 Offset: 0x17B9968 VA: 0x17B9968
	private IEnumerator PlayerAddTokenProcessUpgradeEffectEnumrator() { }

	[IteratorStateMachine]
	// RVA: 0x17B98BC Offset: 0x17B98BC VA: 0x17B98BC
	private IEnumerator PlayerTurnFinishedProcessUpgradeEffectEnumrator() { }

	// RVA: 0x17AE888 Offset: 0x17AE888 VA: 0x17AE888
	private void RefreshRepeatRewardEffectState() { }

	// RVA: 0x17B9A14 Offset: 0x17B9A14 VA: 0x17B9A14
	private void RefreshRepeatRewardProcess() { }

	// RVA: 0x17B8F14 Offset: 0x17B8F14 VA: 0x17B8F14
	private void ResetEffectTweenPosition() { }

	// RVA: 0x17B9D5C Offset: 0x17B9D5C VA: 0x17B9D5C
	private GameObject GetMissionEntranceTips() { }

	// RVA: 0x17B9DDC Offset: 0x17B9DDC VA: 0x17B9DDC
	private GameObject GetTurnFinishedTips() { }

	// RVA: 0x17B9E60 Offset: 0x17B9E60 VA: 0x17B9E60
	private GameObject GetRepeatRewardTips() { }

	// RVA: 0x17AF1CC Offset: 0x17AF1CC VA: 0x17AF1CC
	private void RefreshCommonEntrancesTips() { }

	// RVA: 0x17AE634 Offset: 0x17AE634 VA: 0x17AE634
	private void RefreshMissionEntranceTips() { }

	// RVA: 0x17AE6FC Offset: 0x17AE6FC VA: 0x17AE6FC
	private void RefreshRightRewardTips() { }

	// RVA: 0x17B9EE0 Offset: 0x17B9EE0 VA: 0x17B9EE0
	private void RefreshRepeatRewardTips() { }

	// RVA: 0x17B58D4 Offset: 0x17B58D4 VA: 0x17B58D4
	private void RefreshTurnFinishedTips() { }

	// RVA: 0x17B9FB8 Offset: 0x17B9FB8 VA: 0x17B9FB8 Slot: 79
	public bool IsAvailable() { }

	// RVA: 0x17BA08C Offset: 0x17BA08C VA: 0x17BA08C Slot: 80
	public bool IsStepAvailable(string stepKey, out UIWidget targetWidget, out UIButton finishButton) { }

	// RVA: 0x17BA48C Offset: 0x17BA48C VA: 0x17BA48C Slot: 81
	public GameObject GetGuideMask() { }

	// RVA: 0x17BA4E4 Offset: 0x17BA4E4 VA: 0x17BA4E4 Slot: 82
	public UICommonGuideController OpenGuideController(string stepKey) { }

	// RVA: 0x17A9870 Offset: 0x17A9870 VA: 0x17A9870
	private void AddGuideQueueSteps() { }

	// RVA: 0x17AF750 Offset: 0x17AF750 VA: 0x17AF750
	private void StartDelayRunGuideQueueCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x17BA5D8 Offset: 0x17BA5D8 VA: 0x17BA5D8
	private IEnumerator DelayRunGuideQueueCoroutine() { }

	// RVA: 0x17BA684 Offset: 0x17BA684 VA: 0x17BA684
	private void CloseSkipBtn() { }

	// RVA: 0x17B1D1C Offset: 0x17B1D1C VA: 0x17B1D1C
	private void CloseSkipBtnDelayCall() { }

	// RVA: 0x17BA748 Offset: 0x17BA748 VA: 0x17BA748 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x17BAC80 Offset: 0x17BAC80 VA: 0x17BAC80 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x17AF394 Offset: 0x17AF394 VA: 0x17AF394
	private void OnGotoNavigation(uint entranceType) { }

	// RVA: 0x17BAD64 Offset: 0x17BAD64 VA: 0x17BAD64
	public void .ctor() { }

	// RVA: 0x17BAE20 Offset: 0x17BAE20 VA: 0x17BAE20
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x17BAE78 Offset: 0x17BAE78 VA: 0x17BAE78
	private void <RefreshNpcCountDownLabel>b__116_0() { }

	[CompilerGenerated]
	// RVA: 0x17BAE7C Offset: 0x17BAE7C VA: 0x17BAE7C
	private void <RefreshNpcCountDownLabel>b__116_1() { }

	[CompilerGenerated]
	// RVA: 0x17BAE80 Offset: 0x17BAE80 VA: 0x17BAE80
	private void <OnTPSpecialDialogNextBtnClick>b__163_0() { }

	[CompilerGenerated]
	// RVA: 0x17BAE9C Offset: 0x17BAE9C VA: 0x17BAE9C
	private void <PlayTwoPersonOutTalkAnim>b__169_0() { }

	[CompilerGenerated]
	// RVA: 0x17BAF3C Offset: 0x17BAF3C VA: 0x17BAF3C
	private void <InitFirstComeInEffect>b__187_0() { }

	// RVA: 0x17BAFC4 Offset: 0x17BAFC4 VA: 0x17BAFC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17BAFCC Offset: 0x17BAFCC VA: 0x17BAFCC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x17BAFD4 Offset: 0x17BAFD4 VA: 0x17BAFD4
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x17BAFDC Offset: 0x17BAFDC VA: 0x17BAFDC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x17BAFE4 Offset: 0x17BAFE4 VA: 0x17BAFE4
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRunGuideQueueCoroutine>d__221 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14935
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMatchNpc_MainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17D70F0 Offset: 0x17D70F0 VA: 0x17D70F0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17D711C Offset: 0x17D711C VA: 0x17D711C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17D7120 Offset: 0x17D7120 VA: 0x17D7120 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17D71FC Offset: 0x17D71FC VA: 0x17D71FC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17D7204 Offset: 0x17D7204 VA: 0x17D7204 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17D7244 Offset: 0x17D7244 VA: 0x17D7244 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayerAddTokenProcessUpgradeEffectEnumrator>d__202 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14936
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMatchNpc_MainController <>4__this; // 0x20
	private float <begin_value>5__2; // 0x28
	private float <end_value>5__3; // 0x2C
	private float <rollTime>5__4; // 0x30
	private float <lerpValue>5__5; // 0x34
	private float <speed>5__6; // 0x38
	private UIProgressBar <m_PlayerProcessBar>5__7; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17D724C Offset: 0x17D724C VA: 0x17D724C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17D7278 Offset: 0x17D7278 VA: 0x17D7278 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17D727C Offset: 0x17D727C VA: 0x17D727C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17D75B4 Offset: 0x17D75B4 VA: 0x17D75B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17D75BC Offset: 0x17D75BC VA: 0x17D75BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17D75FC Offset: 0x17D75FC VA: 0x17D75FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayerTurnFinishedProcessUpgradeEffectEnumrator>d__203 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14937
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMatchNpc_MainController <>4__this; // 0x20
	private float <begin_value>5__2; // 0x28
	private float <end_value>5__3; // 0x2C
	private float <rollTime>5__4; // 0x30
	private float <lerpValue>5__5; // 0x34
	private float <speed>5__6; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17D7604 Offset: 0x17D7604 VA: 0x17D7604
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17D7630 Offset: 0x17D7630 VA: 0x17D7630 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17D7634 Offset: 0x17D7634 VA: 0x17D7634 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17D794C Offset: 0x17D794C VA: 0x17D794C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17D7954 Offset: 0x17D7954 VA: 0x17D7954 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17D7994 Offset: 0x17D7994 VA: 0x17D7994 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
