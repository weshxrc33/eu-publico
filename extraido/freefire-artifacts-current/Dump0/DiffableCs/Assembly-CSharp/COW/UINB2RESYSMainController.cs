// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINB2RESYSMainController : UIBigEventMainBaseController // TypeDefIndex: 15096
{

	// Fields
	private const float WAIT_FOR_SUBTITLE = 2.5;
	private const float WAIT_FOR_FIRST_ANIM = 4;
	private const float WAIT_FOR_SPINE_JUMP = 0.6;
	private const float WAIT_BEFORE_SPINE_STEP1 = 0.15;
	private const float WAIT_BEFORE_SPINE_STEP2 = 0.8;
	private const float WAIT_BEFORE_SPINE_STEP3 = 1.5;
	private const float WAIT_BEFORE_SPINE_STEP4 = 0.5;
	private const float WAIT_AFTER_COMBAT_WIN = 0.3;
	private const string LOG_COMBAT_HISTORY_PRE = "Pre";
	private const string LOG_COMBAT_HISTORY_FIGHTING = "Fighting";
	private const string LOG_COMBAT_HISTORY_COMPLETE = "Complete";
	private const string LOG_COMBAT_HISTORY_CLICK = "CombatHistory/{0}/{1}";
	private readonly Color COLOR_TOKEN_ENOUGH; // 0x25C
	private readonly Color COLOR_TOKEN_LACK; // 0x26C
	private UINB2RESYSMainView m_View; // 0x280
	private uint m_ShareStatus; // 0x288
	private UINB2RESYSMainController.EMainViewStatus m_ViewStatus; // 0x28C
	private uint m_FirstInAnimDelayCall; // 0x290
	private uint m_FirstInCtrlDelayCall; // 0x294
	private uint m_AnimDelayKey; // 0x298
	private uint m_DelayAutoOpenPeakDay; // 0x29C
	private bool m_PeakDayAutoOpenPending; // 0x2A0
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0x2A8
	private UIModelNB2RESYSCollection m_ModelNB2RESYSCollection; // 0x2B0
	private bool m_SuccessShowOnce; // 0x2B8
	private bool m_PlayedFirstInAnim; // 0x2B9
	private bool m_GrandPrizeAutoOpenChecked; // 0x2BA
	private bool m_SettingReady; // 0x2BB
	private bool m_InfoReady; // 0x2BC
	private bool m_NavigationShown; // 0x2BD
	private bool m_MainHiddenForKeepsake; // 0x2BE
	private bool m_ShowTrailBanner; // 0x2BF
	private UINB2RESYSMainEggController m_MainEggController; // 0x2C0
	private UINB2RESYSCombatEggController m_CombatEggController; // 0x2C8
	private bool m_MainHiddenByEgg; // 0x2D0
	private bool m_EggRestoreAnimPlaying; // 0x2D1
	private bool m_CycleBGUIFXActiveBeforeEgg; // 0x2D2
	private uint m_EggRestoreDelayCall; // 0x2D4
	private Texture m_NormalBGTexture; // 0x2D8
	private Texture m_BGTextureAfterEgg; // 0x2E0
	private UINB2RESYSTopBtnController m_TopBtnCtrl; // 0x2E8
	private List<UINB2RESYSSpine.RoleSpineHelper> m_ListSpineHelpers; // 0x2F0
	private int m_CharaVoiceTicket; // 0x2F8
	private Dictionary<int, Transform> m_DictSpineRoot; // 0x300
	private Dictionary<int, VFXCreateHelper> m_DictSpineUIFX; // 0x308
	private UINB2RESYSMainController.EDelayShowSpineStep m_SpineStep; // 0x310
	private float m_WaitBeforeSpineStep1; // 0x314
	private float m_WaitBeforeSpineStep2; // 0x318
	private float m_WaitBeforeSpineStep3; // 0x31C
	private float m_WaitBeforeSpineStep4; // 0x320
	private DelayCallSequencer m_SpineSequencer; // 0x328
	private int m_PendingShowHistoryRoleID; // 0x330
	private UICommonGuideController m_ShowingGuideCtrl; // 0x338
	private const float TRAILING_DURATION = 0.3;
	private List<UIModelNB2RESYSCollection.EffectBaseGo> m_listEffectGos; // 0x340
	private uint[] m_PreloadResTickets; // 0x348
	private int m_PreloadResRole; // 0x350
	private List<GameObject> m_NeedHideUIFXList; // 0x358
	private List<bool> m_RestoredUIFXState; // 0x360
	private Dictionary<int, string> m_SkeletonAnimLastName; // 0x368
	private BaseItemInfo m_PurchaseItem; // 0x370
	private uint m_CurrentRealChooseId; // 0x378
	private UIModelNB2RESYSCollection.EffectGo m_FashionFlashEffectGo; // 0x380

	// Properties
	public bool isVaild { get; }
	protected override uint TokenId { get; }
	private UINB2RESYSGrandProgressItemView GrandPrizeBoxView { get; }
	protected override bool EnableTokenComplement { get; }
	public bool IsTokenComplementAnimating { get; }

	// Methods

	// RVA: 0x18465DC Offset: 0x18465DC VA: 0x18465DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1846688 Offset: 0x1846688 VA: 0x1846688
	public bool get_isVaild() { }

	// RVA: 0x1846704 Offset: 0x1846704 VA: 0x1846704 Slot: 98
	protected override uint get_TokenId() { }

	// RVA: 0x1846770 Offset: 0x1846770 VA: 0x1846770 Slot: 99
	protected override bool IsTokenEnough() { }

	// RVA: 0x1846874 Offset: 0x1846874 VA: 0x1846874 Slot: 101
	protected override void MissionRedDotVisible(bool redDot) { }

	// RVA: 0x1846AD0 Offset: 0x1846AD0 VA: 0x1846AD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1847AF4 Offset: 0x1847AF4 VA: 0x1847AF4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1847B80 Offset: 0x1847B80 VA: 0x1847B80 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1848350 Offset: 0x1848350 VA: 0x1848350
	private void OnClickMissionBtn() { }

	// RVA: 0x18485D8 Offset: 0x18485D8 VA: 0x18485D8
	private void OnClickConsumeTokenBtn() { }

	// RVA: 0x18489D0 Offset: 0x18489D0 VA: 0x18489D0
	private void OnClickSkipFirstAnim() { }

	// RVA: 0x1848D88 Offset: 0x1848D88 VA: 0x1848D88
	private void OnKeepsakeBtn() { }

	// RVA: 0x1848EB8 Offset: 0x1848EB8 VA: 0x1848EB8
	private void OnGameplayBtn() { }

	// RVA: 0x1848FF8 Offset: 0x1848FF8 VA: 0x1848FF8
	private void OnCollectionBtn() { }

	// RVA: 0x18490C4 Offset: 0x18490C4 VA: 0x18490C4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1849620 Offset: 0x1849620 VA: 0x1849620 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x18479CC Offset: 0x18479CC VA: 0x18479CC
	private void InitView() { }

	// RVA: 0x1849E00 Offset: 0x1849E00 VA: 0x1849E00
	private void InitTile() { }

	// RVA: 0x184A8F8 Offset: 0x184A8F8 VA: 0x184A8F8
	private void LoadCDNTextureMainView() { }

	// RVA: 0x18468D4 Offset: 0x18468D4 VA: 0x18468D4
	private void RefreshMission() { }

	// RVA: 0x184A228 Offset: 0x184A228 VA: 0x184A228
	private void InitEntrance() { }

	// RVA: 0x184A608 Offset: 0x184A608 VA: 0x184A608
	private void SetEntranceCdnAndBubbleView() { }

	// RVA: 0x184AD10 Offset: 0x184AD10 VA: 0x184AD10
	private bool LoadImageFromUrl(UINetworkTexture uINetworkTexture, int cdnId, Action onSuccuss) { }

	// RVA: 0x184AF30 Offset: 0x184AF30 VA: 0x184AF30
	private void OnClickRuleBtn() { }

	// RVA: 0x184B310 Offset: 0x184B310 VA: 0x184B310 Slot: 94
	protected override void OnGoToNavigation(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x184B390 Offset: 0x184B390 VA: 0x184B390 Slot: 79
	public override EActivity.SubType GetActivitySubType() { }

	// RVA: 0x184B3E8 Offset: 0x184B3E8 VA: 0x184B3E8 Slot: 78
	public override ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x184B440 Offset: 0x184B440 VA: 0x184B440 Slot: 85
	public override UIBigEventPeakDayWndBaseController GetPeakDayWndCtrl() { }

	// RVA: 0x184B674 Offset: 0x184B674 VA: 0x184B674 Slot: 90
	protected override void RefreshPeakDayBtnView() { }

	// RVA: 0x184B770 Offset: 0x184B770 VA: 0x184B770 Slot: 89
	protected override void OnBtnPeakDayClick() { }

	// RVA: 0x184B7DC Offset: 0x184B7DC VA: 0x184B7DC
	private bool TryOpenPendingPeakDayWnd() { }

	// RVA: 0x184BBD8 Offset: 0x184BBD8 VA: 0x184BBD8 Slot: 92
	protected override void OpenPeakDayWnd() { }

	// RVA: 0x184BD20 Offset: 0x184BD20 VA: 0x184BD20 Slot: 91
	protected override void AutoOpenPeakDayWnd(float time, bool autoOpenEnabled = true, bool needDelayShowPeakDay = true) { }

	// RVA: 0x184BA6C Offset: 0x184BA6C VA: 0x184BA6C
	private bool CanAutoOpenNB2REPeakDayWnd() { }

	// RVA: 0x184BE80 Offset: 0x184BE80 VA: 0x184BE80 Slot: 80
	public override UIModelBigEvent.EBigEventEntranceID GetEntranceId() { }

	// RVA: 0x184BED4 Offset: 0x184BED4 VA: 0x184BED4 Slot: 96
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x184D900 Offset: 0x184D900 VA: 0x184D900 Slot: 97
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x184D9FC Offset: 0x184D9FC VA: 0x184D9FC Slot: 88
	protected override void OnWebViewClose(int value) { }

	// RVA: 0x184C77C Offset: 0x184C77C VA: 0x184C77C
	private void RefreshCombatInfo() { }

	// RVA: 0x184DA64 Offset: 0x184DA64 VA: 0x184DA64
	private void RefreshWinRate() { }

	// RVA: 0x184C2A4 Offset: 0x184C2A4 VA: 0x184C2A4
	private void OnSettingCallback() { }

	// RVA: 0x184C3E0 Offset: 0x184C3E0 VA: 0x184C3E0
	private void OnInfoCallback() { }

	// RVA: 0x184DF40 Offset: 0x184DF40 VA: 0x184DF40 Slot: 102
	protected override void OnTokenChangedCallback() { }

	// RVA: 0x184C558 Offset: 0x184C558 VA: 0x184C558
	private void OnCombatCallback(object[] datas) { }

	// RVA: 0x184E0D0 Offset: 0x184E0D0 VA: 0x184E0D0
	private bool ShowCombatWnd() { }

	// RVA: 0x184DFA4 Offset: 0x184DFA4 VA: 0x184DFA4
	private bool IsCombatWndOpened() { }

	// RVA: 0x184C724 Offset: 0x184C724 VA: 0x184C724
	private void OnProgressStatusChangedCallback() { }

	// RVA: 0x184E394 Offset: 0x184E394 VA: 0x184E394
	private void AfterCombatWin() { }

	// RVA: 0x184E644 Offset: 0x184E644 VA: 0x184E644
	private void AfterCombatLose() { }

	// RVA: 0x184CE44 Offset: 0x184CE44 VA: 0x184CE44
	private void TryStartEgg() { }

	// RVA: 0x184ED90 Offset: 0x184ED90 VA: 0x184ED90
	private void OnEggClicked() { }

	// RVA: 0x184F134 Offset: 0x184F134 VA: 0x184F134
	private void OnEggArrived() { }

	// RVA: 0x184EF4C Offset: 0x184EF4C VA: 0x184EF4C
	private UINB2RESYSCombatEggController ShowEggWnd(Action afterClosed) { }

	// RVA: 0x184F514 Offset: 0x184F514 VA: 0x184F514
	private void OnEggReviewWndClosed() { }

	// RVA: 0x184D688 Offset: 0x184D688 VA: 0x184D688
	private void OnEggDataChanged() { }

	// RVA: 0x184F5E8 Offset: 0x184F5E8 VA: 0x184F5E8
	private void OnEggWndClosed() { }

	// RVA: 0x184ECAC Offset: 0x184ECAC VA: 0x184ECAC
	private void CloseEgg() { }

	// RVA: 0x184F364 Offset: 0x184F364 VA: 0x184F364
	private void HideMainPageForEgg() { }

	// RVA: 0x184F988 Offset: 0x184F988 VA: 0x184F988
	private void SetBGTexture(Texture texture) { }

	// RVA: 0x1849B94 Offset: 0x1849B94 VA: 0x1849B94
	private void RestoreMainPageAfterEgg() { }

	// RVA: 0x1849D80 Offset: 0x1849D80 VA: 0x1849D80
	private void FinishEggRestoreAnim() { }

	// RVA: 0x184FC1C Offset: 0x184FC1C VA: 0x184FC1C
	private void ApplyEggRestoredAnimState() { }

	// RVA: 0x184F8EC Offset: 0x184F8EC VA: 0x184F8EC
	private void SetEggSpineAlpha(float alpha) { }

	// RVA: 0x1849334 Offset: 0x1849334 VA: 0x1849334
	private void TryShowMainPage() { }

	// RVA: 0x184FEC4 Offset: 0x184FEC4 VA: 0x184FEC4
	private bool PlayMainFristInAnim() { }

	// RVA: 0x1850018 Offset: 0x1850018 VA: 0x1850018
	private bool PlayMainDailyFristInAnim() { }

	// RVA: 0x1850138 Offset: 0x1850138 VA: 0x1850138
	private float PlayZoomInAnim(string strAnim) { }

	// RVA: 0x1848BE0 Offset: 0x1848BE0 VA: 0x1848BE0
	private void OnViewZoomInCallback() { }

	// RVA: 0x1850A38 Offset: 0x1850A38 VA: 0x1850A38
	private void TryAutoOpenGrandPrizeChoose() { }

	// RVA: 0x1850F10 Offset: 0x1850F10 VA: 0x1850F10
	private bool PlayZoomOutAnim(Action callback) { }

	// RVA: 0x18510EC Offset: 0x18510EC VA: 0x18510EC
	private void OnViewZoomOutCallback() { }

	// RVA: 0x1851160 Offset: 0x1851160 VA: 0x1851160 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x184F714 Offset: 0x184F714 VA: 0x184F714
	private bool PlayAnimation(Animation ani, string strAnimation, out float aniLength) { }

	// RVA: 0x184FA34 Offset: 0x184FA34 VA: 0x184FA34
	private bool PlayAnimationReverse(Animation ani, string strAnimation, out float aniLength) { }

	// RVA: 0x1848B60 Offset: 0x1848B60 VA: 0x1848B60
	private void SmapleAnimationToEnd(Animation animation, string strClipName) { }

	// RVA: 0x184FD18 Offset: 0x184FD18 VA: 0x184FD18
	private void SampleAnimationByPercentage(Animation animation, string strClipName, float samplePercentage) { }

	// RVA: 0x184D1D4 Offset: 0x184D1D4 VA: 0x184D1D4
	private bool CheckCanShare(bool autoReq) { }

	// RVA: 0x184AAE4 Offset: 0x184AAE4 VA: 0x184AAE4
	private void InitShareView() { }

	// RVA: 0x1851258 Offset: 0x1851258 VA: 0x1851258 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x18512E8 Offset: 0x18512E8 VA: 0x18512E8
	private void SendBigEventShareLog(bool success, uint platform) { }

	// RVA: 0x1851398 Offset: 0x1851398 VA: 0x1851398 Slot: 52
	public override void OnCopyShareLink(bool success) { }

	// RVA: 0x1851410 Offset: 0x1851410 VA: 0x1851410 Slot: 51
	public override void OnSaveSharePhoto(bool success) { }

	// RVA: 0x1851488 Offset: 0x1851488 VA: 0x1851488
	private void SetShareView(bool visible) { }

	// RVA: 0x18516A4 Offset: 0x18516A4 VA: 0x18516A4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x185170C Offset: 0x185170C VA: 0x185170C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1851774 Offset: 0x1851774 VA: 0x1851774
	private void OnClickShareBtn() { }

	// RVA: 0x1851A1C Offset: 0x1851A1C VA: 0x1851A1C
	private void DoShare(string sharePageType) { }

	// RVA: 0x1849F74 Offset: 0x1849F74 VA: 0x1849F74
	private void InitTokenView() { }

	// RVA: 0x1851BD0 Offset: 0x1851BD0 VA: 0x1851BD0
	private UINB2RESYSGrandProgressItemView get_GrandPrizeBoxView() { }

	// RVA: 0x1851C30 Offset: 0x1851C30 VA: 0x1851C30
	private bool IsGrandPrizeProgress(uint progress) { }

	// RVA: 0x1851CB0 Offset: 0x1851CB0 VA: 0x1851CB0
	private void OnClickProgressBox(UIButton button, uint progress) { }

	// RVA: 0x1852A20 Offset: 0x1852A20 VA: 0x1852A20
	private void OnClickCycleBox(UIButton button) { }

	// RVA: 0x1851FA8 Offset: 0x1851FA8 VA: 0x1851FA8
	private void ShowCurrentGrandPrizePreview() { }

	// RVA: 0x1852AD0 Offset: 0x1852AD0 VA: 0x1852AD0
	private void OnClickGrandPrizeChoose() { }

	// RVA: 0x185214C Offset: 0x185214C VA: 0x185214C
	private void LogGrandPrizeEntranceClick() { }

	// RVA: 0x1847204 Offset: 0x1847204 VA: 0x1847204
	private void BindProgressClick() { }

	// RVA: 0x184CD48 Offset: 0x184CD48 VA: 0x184CD48
	private void RefreshProgressView() { }

	// RVA: 0x18531F8 Offset: 0x18531F8 VA: 0x18531F8
	private void RefreshGrandPrizeBoxView() { }

	// RVA: 0x1852BF0 Offset: 0x1852BF0 VA: 0x1852BF0
	private void RefreshSingleProgressView(UINB2RESYSMainProgressItemView view, uint bindProgress) { }

	// RVA: 0x18534E0 Offset: 0x18534E0 VA: 0x18534E0
	private void RefreshCycleBox() { }

	// RVA: 0x185223C Offset: 0x185223C VA: 0x185223C
	private void ShowPreviewByProgress(UIButton button, uint progress) { }

	// RVA: 0x1853700 Offset: 0x1853700 VA: 0x1853700
	private string GetKeepSakeIcon(uint role, bool big) { }

	// RVA: 0x1847C90 Offset: 0x1847C90 VA: 0x1847C90
	private void DestroySpines() { }

	// RVA: 0x18539C8 Offset: 0x18539C8 VA: 0x18539C8
	private void DestroySpine(int role, int display) { }

	// RVA: 0x184E4A0 Offset: 0x184E4A0 VA: 0x184E4A0
	private void DestroySpineByDisplay(int displayType) { }

	// RVA: 0x1853B68 Offset: 0x1853B68 VA: 0x1853B68
	private bool ShowBackSpineSkeletonAnim() { }

	// RVA: 0x1853C04 Offset: 0x1853C04 VA: 0x1853C04
	private void ShowBackSpines() { }

	// RVA: 0x1853FC4 Offset: 0x1853FC4 VA: 0x1853FC4
	private void PlayBackSpineTeleporting(int role) { }

	// RVA: 0x18542E0 Offset: 0x18542E0 VA: 0x18542E0
	private void ShowFrontSpine(int role) { }

	// RVA: 0x1854670 Offset: 0x1854670 VA: 0x1854670
	private void PlayVoice_RoleShow(int role) { }

	// RVA: 0x184E7F4 Offset: 0x184E7F4 VA: 0x184E7F4
	private void PlayVoice_CombatLose(int role) { }

	// RVA: 0x1849AEC Offset: 0x1849AEC VA: 0x1849AEC
	private void StopCharacterVoice() { }

	// RVA: 0x1854778 Offset: 0x1854778 VA: 0x1854778
	private void InitSpineRootTransformDict() { }

	// RVA: 0x1853ED4 Offset: 0x1853ED4 VA: 0x1853ED4
	private Transform GetSpineRootTransform(int role, int display) { }

	// RVA: 0x185499C Offset: 0x185499C VA: 0x185499C
	private void InitSpineUIFXDict() { }

	// RVA: 0x18541F0 Offset: 0x18541F0 VA: 0x18541F0
	private VFXCreateHelper GetJumpUIFX(int role, int display) { }

	// RVA: 0x1849858 Offset: 0x1849858 VA: 0x1849858
	private void HideJumpUIFX() { }

	// RVA: 0x1848198 Offset: 0x1848198 VA: 0x1848198
	private void CancelDelayCall(ref uint delayCall) { }

	// RVA: 0x1854C00 Offset: 0x1854C00 VA: 0x1854C00
	private void EnsureSpineSequencer() { }

	// RVA: 0x184812C Offset: 0x184812C VA: 0x184812C
	private void StopSpineSequencer() { }

	// RVA: 0x1854D68 Offset: 0x1854D68 VA: 0x1854D68
	private float GetSpineStepDuration(int step) { }

	// RVA: 0x1854E2C Offset: 0x1854E2C VA: 0x1854E2C
	private void ExecuteSpineStep(int step) { }

	// RVA: 0x1848D0C Offset: 0x1848D0C VA: 0x1848D0C
	private void ProcessByCurSpineStep() { }

	// RVA: 0x1855118 Offset: 0x1855118 VA: 0x1855118
	private void ShowSpineStep0() { }

	// RVA: 0x18551CC Offset: 0x18551CC VA: 0x18551CC
	private void ShowSpineStep1() { }

	// RVA: 0x18552CC Offset: 0x18552CC VA: 0x18552CC
	private void ShowSpineStep2() { }

	// RVA: 0x1855550 Offset: 0x1855550 VA: 0x1855550
	private void ShowSpineStep3() { }

	// RVA: 0x1855638 Offset: 0x1855638 VA: 0x1855638
	private void ShowSpineStep4() { }

	// RVA: 0x1854F3C Offset: 0x1854F3C VA: 0x1854F3C
	private void ShowOnCycleStage() { }

	// RVA: 0x184D294 Offset: 0x184D294 VA: 0x184D294
	private void OnCombatHistroyBtn(int role, Transform btnTransform, bool autoReq) { }

	// RVA: 0x18558E4 Offset: 0x18558E4 VA: 0x18558E4
	private void _ShowCombatHistory(UIModelNB2RESYS.CombatResult result) { }

	// RVA: 0x1850444 Offset: 0x1850444 VA: 0x1850444
	public bool OpenBigEventEntranceID(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x1855C98 Offset: 0x1855C98 VA: 0x1855C98 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x18568A4 Offset: 0x18568A4 VA: 0x18568A4 Slot: 61
	public override void OnCloseAllPopupWindows() { }

	// RVA: 0x1850318 Offset: 0x1850318 VA: 0x1850318
	private void RefreshMainVisibilityForKeepsake() { }

	// RVA: 0x184B984 Offset: 0x184B984 VA: 0x184B984
	private bool IsGuideShowingOrPending() { }

	// RVA: 0x1856908 Offset: 0x1856908 VA: 0x1856908
	private bool CanShowGuide_CombatBtn() { }

	// RVA: 0x18569A0 Offset: 0x18569A0 VA: 0x18569A0
	private bool CanShowGuide_ProbUp() { }

	// RVA: 0x1856A58 Offset: 0x1856A58 VA: 0x1856A58
	private bool CanShowGuide_ProgressReward() { }

	// RVA: 0x185573C Offset: 0x185573C VA: 0x185573C
	private void CheckShowGuide_CombatBtn() { }

	// RVA: 0x18562C4 Offset: 0x18562C4 VA: 0x18562C4
	private void CheckShowGuide_ProbUp() { }

	// RVA: 0x1856CB8 Offset: 0x1856CB8 VA: 0x1856CB8
	private void CheckShowGuide_ProgressReward() { }

	// RVA: 0x1856AF0 Offset: 0x1856AF0 VA: 0x1856AF0
	private void _ShowGuide_CombatBtn() { }

	// RVA: 0x1856BA8 Offset: 0x1856BA8 VA: 0x1856BA8
	private void _ShowGuide_ProbUp() { }

	// RVA: 0x1856D38 Offset: 0x1856D38 VA: 0x1856D38
	private void _ShowGuide_ProgressReward() { }

	// RVA: 0x1856DF0 Offset: 0x1856DF0 VA: 0x1856DF0
	private void ShowGuide(Transform parent, UIWidget bindWidget, string tipsKey, UIAnchor.Side anchorSide, bool clickToClose = false, Action afterClosed) { }

	// RVA: 0x18570D8 Offset: 0x18570D8 VA: 0x18570D8
	private void OnGuideClosed(UICommonGuideController ctrl, Action afterClosed) { }

	// RVA: 0x184AEB4 Offset: 0x184AEB4 VA: 0x184AEB4
	private void RefreshSuperEmoteCollectionReddot() { }

	// RVA: 0x184915C Offset: 0x184915C VA: 0x184915C
	private void RefreshCollectionTips() { }

	// RVA: 0x184D78C Offset: 0x184D78C VA: 0x184D78C
	private void RefreshKeepsakeTitleReddot() { }

	// RVA: 0x184E8FC Offset: 0x184E8FC VA: 0x184E8FC
	private void PlayFlyEffect(Transform endTransform, ResourceID hitEffectID) { }

	// RVA: 0x1847E50 Offset: 0x1847E50 VA: 0x1847E50
	private void DestroyFlyEffect() { }

	// RVA: 0x18571E0 Offset: 0x18571E0 VA: 0x18571E0
	private void Update() { }

	// RVA: 0x184DC44 Offset: 0x184DC44 VA: 0x184DC44
	private void PreDownloadCombatCdn() { }

	// RVA: 0x18557C0 Offset: 0x18557C0 VA: 0x18557C0
	private void AutoPreloadCombatRes() { }

	// RVA: 0x1857340 Offset: 0x1857340 VA: 0x1857340
	private void _PreloadRes(ResourceID[] resIDs) { }

	// RVA: 0x1857550 Offset: 0x1857550 VA: 0x1857550
	private void OnPreloadFinished(uint ticket, bool success, Object obj) { }

	// RVA: 0x1848260 Offset: 0x1848260 VA: 0x1848260
	private void CancelPreloadRes(ref uint[] tickets) { }

	// RVA: 0x18575C8 Offset: 0x18575C8 VA: 0x18575C8
	private void InitNeedHideUIFXList() { }

	// RVA: 0x1856348 Offset: 0x1856348 VA: 0x1856348
	private void RecordUIFXState() { }

	// RVA: 0x1855F1C Offset: 0x1855F1C VA: 0x1855F1C
	private void RestoreUIFXState() { }

	// RVA: 0x185665C Offset: 0x185665C VA: 0x185665C
	private void RecordSkeletonAnimState() { }

	// RVA: 0x18560E0 Offset: 0x18560E0 VA: 0x18560E0
	private void RestoreSkeletonAnimState() { }

	// RVA: 0x184A4C0 Offset: 0x184A4C0 VA: 0x184A4C0
	private void InitFashionSalesView() { }

	// RVA: 0x184DED8 Offset: 0x184DED8 VA: 0x184DED8
	private void InitFashionSalesData() { }

	// RVA: 0x1850AC4 Offset: 0x1850AC4 VA: 0x1850AC4
	private void RefreshFashionSales(bool anim) { }

	// RVA: 0x1857E14 Offset: 0x1857E14 VA: 0x1857E14
	private void RefreshFashionPrice() { }

	// RVA: 0x18580BC Offset: 0x18580BC VA: 0x18580BC
	private void RefreshFashionSalesLock(bool owned, bool anim) { }

	// RVA: 0x1857F34 Offset: 0x1857F34 VA: 0x1857F34
	private void PlayFashionChooseChangedAnim() { }

	// RVA: 0x1858534 Offset: 0x1858534 VA: 0x1858534
	private void PlayFashionSalesUIFX() { }

	// RVA: 0x1849A44 Offset: 0x1849A44 VA: 0x1849A44
	private void HideFashionSalesUIFX() { }

	// RVA: 0x18585BC Offset: 0x18585BC VA: 0x18585BC
	private void PlayFashionFlashEffect() { }

	// RVA: 0x1848010 Offset: 0x1848010 VA: 0x1848010
	private void DestroyFashionFlashEffect() { }

	// RVA: 0x18586F8 Offset: 0x18586F8 VA: 0x18586F8
	private bool IsAdditionalPrizeOwned(uint currentChooseId) { }

	// RVA: 0x1857D0C Offset: 0x1857D0C VA: 0x1857D0C
	private BaseItemInfo GetAdditionalPrizeItem() { }

	// RVA: 0x1858304 Offset: 0x1858304 VA: 0x1858304
	private string GetFashionDiscountTag(uint originalPrice, uint currentPrice) { }

	// RVA: 0x18587A4 Offset: 0x18587A4 VA: 0x18587A4
	private void OnClickFashionSalesBtn() { }

	// RVA: 0x185890C Offset: 0x185890C VA: 0x185890C
	private void ShowPreviewWnd() { }

	// RVA: 0x1858A70 Offset: 0x1858A70 VA: 0x1858A70
	private void ShowPurchaseWnd() { }

	// RVA: 0x1850D20 Offset: 0x1850D20 VA: 0x1850D20
	private UINB2RESYSGrandPrizeController ShowGrandPrizeWnd(UINB2RESYSGrandPrizeController.EDisplayMode displayMode) { }

	// RVA: 0x1858ACC Offset: 0x1858ACC VA: 0x1858ACC Slot: 104
	protected override bool get_EnableTokenComplement() { }

	// RVA: 0x1858B24 Offset: 0x1858B24 VA: 0x1858B24 Slot: 105
	protected override Type GetTokenComplementWndType() { }

	// RVA: 0x1858BE4 Offset: 0x1858BE4 VA: 0x1858BE4 Slot: 106
	protected override bool CanShowTokenComplementWnd() { }

	// RVA: 0x1858C94 Offset: 0x1858C94 VA: 0x1858C94
	public bool get_IsTokenComplementAnimating() { }

	// RVA: 0x184ABEC Offset: 0x184ABEC VA: 0x184ABEC
	private void InitTokenComplement() { }

	// RVA: 0x1858CF0 Offset: 0x1858CF0 VA: 0x1858CF0 Slot: 112
	protected override void OnTokenComplementFinished() { }

	// RVA: 0x1858D54 Offset: 0x1858D54 VA: 0x1858D54
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1858E90 Offset: 0x1858E90 VA: 0x1858E90
	private void <AutoOpenPeakDayWnd>b__68_0() { }

	[CompilerGenerated]
	// RVA: 0x1858EA4 Offset: 0x1858EA4 VA: 0x1858EA4
	private void <RestoreMainPageAfterEgg>b__103_0() { }

	[CompilerGenerated]
	// RVA: 0x1858F28 Offset: 0x1858F28 VA: 0x1858F28
	private void <PlayZoomInAnim>b__110_0() { }

	[CompilerGenerated]
	// RVA: 0x1858F30 Offset: 0x1858F30 VA: 0x1858F30
	private void <PlayZoomInAnim>b__110_1() { }

	[CompilerGenerated]
	// RVA: 0x1858F38 Offset: 0x1858F38 VA: 0x1858F38
	private void <BindProgressClick>b__141_0() { }

	[CompilerGenerated]
	// RVA: 0x1858F64 Offset: 0x1858F64 VA: 0x1858F64
	private void <BindProgressClick>b__141_1() { }

	[CompilerGenerated]
	// RVA: 0x1858F90 Offset: 0x1858F90 VA: 0x1858F90
	private void <BindProgressClick>b__141_2() { }

	[CompilerGenerated]
	// RVA: 0x1858FBC Offset: 0x1858FBC VA: 0x1858FBC
	private void <BindProgressClick>b__141_3() { }

	[CompilerGenerated]
	// RVA: 0x1858FE8 Offset: 0x1858FE8 VA: 0x1858FE8
	private void <BindProgressClick>b__141_4() { }

	[CompilerGenerated]
	// RVA: 0x1859014 Offset: 0x1859014 VA: 0x1859014
	private void <BindProgressClick>b__141_5() { }

	[CompilerGenerated]
	// RVA: 0x1859040 Offset: 0x1859040 VA: 0x1859040
	private void <BindProgressClick>b__141_6() { }

	[CompilerGenerated]
	// RVA: 0x1859090 Offset: 0x1859090 VA: 0x1859090
	private void <BindProgressClick>b__141_7() { }

	[CompilerGenerated]
	// RVA: 0x18590E0 Offset: 0x18590E0 VA: 0x18590E0
	private void <BindProgressClick>b__141_8() { }

	[CompilerGenerated]
	// RVA: 0x1859130 Offset: 0x1859130 VA: 0x1859130
	private void <BindProgressClick>b__141_9() { }

	[CompilerGenerated]
	// RVA: 0x1859180 Offset: 0x1859180 VA: 0x1859180
	private void <BindProgressClick>b__141_10() { }

	[CompilerGenerated]
	// RVA: 0x18591D0 Offset: 0x18591D0 VA: 0x18591D0
	private void <BindProgressClick>b__141_11() { }

	[CompilerGenerated]
	// RVA: 0x1859220 Offset: 0x1859220 VA: 0x1859220
	private void <BindProgressClick>b__141_12() { }

	// RVA: 0x1859248 Offset: 0x1859248 VA: 0x1859248
	public uint <>iFixBaseProxy_get_TokenId() { }

	// RVA: 0x1859250 Offset: 0x1859250 VA: 0x1859250
	public bool <>iFixBaseProxy_IsTokenEnough() { }

	// RVA: 0x1859258 Offset: 0x1859258 VA: 0x1859258
	public void <>iFixBaseProxy_MissionRedDotVisible(bool P0) { }

	// RVA: 0x1859260 Offset: 0x1859260 VA: 0x1859260
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1859268 Offset: 0x1859268 VA: 0x1859268
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1859270 Offset: 0x1859270 VA: 0x1859270
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1859278 Offset: 0x1859278 VA: 0x1859278
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1859280 Offset: 0x1859280 VA: 0x1859280
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1859288 Offset: 0x1859288 VA: 0x1859288
	public void <>iFixBaseProxy_OnGoToNavigation(UIModelBigEvent.EBigEventEntranceID P0) { }

	// RVA: 0x1859290 Offset: 0x1859290 VA: 0x1859290
	public EActivity.SubType <>iFixBaseProxy_GetActivitySubType() { }

	// RVA: 0x1859298 Offset: 0x1859298 VA: 0x1859298
	public ELimitedEvent.EventID <>iFixBaseProxy_GetBigEventId() { }

	// RVA: 0x18592A0 Offset: 0x18592A0 VA: 0x18592A0
	public UIBigEventPeakDayWndBaseController <>iFixBaseProxy_GetPeakDayWndCtrl() { }

	// RVA: 0x18592A8 Offset: 0x18592A8 VA: 0x18592A8
	public void <>iFixBaseProxy_RefreshPeakDayBtnView() { }

	// RVA: 0x18592B0 Offset: 0x18592B0 VA: 0x18592B0
	public void <>iFixBaseProxy_OnBtnPeakDayClick() { }

	// RVA: 0x18592B8 Offset: 0x18592B8 VA: 0x18592B8
	public void <>iFixBaseProxy_OpenPeakDayWnd() { }

	// RVA: 0x18592C0 Offset: 0x18592C0 VA: 0x18592C0
	public void <>iFixBaseProxy_AutoOpenPeakDayWnd(float P0, bool P1, bool P2) { }

	// RVA: 0x18592C8 Offset: 0x18592C8 VA: 0x18592C8
	public UIModelBigEvent.EBigEventEntranceID <>iFixBaseProxy_GetEntranceId() { }

	// RVA: 0x18592D0 Offset: 0x18592D0 VA: 0x18592D0
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x18592D8 Offset: 0x18592D8 VA: 0x18592D8
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x18592E0 Offset: 0x18592E0 VA: 0x18592E0
	public void <>iFixBaseProxy_OnWebViewClose(int P0) { }

	// RVA: 0x18592E8 Offset: 0x18592E8 VA: 0x18592E8
	public void <>iFixBaseProxy_OnTokenChangedCallback() { }

	// RVA: 0x18592F0 Offset: 0x18592F0 VA: 0x18592F0
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x18592F8 Offset: 0x18592F8 VA: 0x18592F8
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x1859300 Offset: 0x1859300 VA: 0x1859300
	public void <>iFixBaseProxy_OnCopyShareLink(bool P0) { }

	// RVA: 0x1859308 Offset: 0x1859308 VA: 0x1859308
	public void <>iFixBaseProxy_OnSaveSharePhoto(bool P0) { }

	// RVA: 0x1859310 Offset: 0x1859310 VA: 0x1859310
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1859318 Offset: 0x1859318 VA: 0x1859318
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x1859320 Offset: 0x1859320 VA: 0x1859320
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x1859328 Offset: 0x1859328 VA: 0x1859328
	public void <>iFixBaseProxy_OnCloseAllPopupWindows() { }

	// RVA: 0x1859330 Offset: 0x1859330 VA: 0x1859330
	public bool <>iFixBaseProxy_get_EnableTokenComplement() { }

	// RVA: 0x1859338 Offset: 0x1859338 VA: 0x1859338
	public Type <>iFixBaseProxy_GetTokenComplementWndType() { }

	// RVA: 0x1859340 Offset: 0x1859340 VA: 0x1859340
	public bool <>iFixBaseProxy_CanShowTokenComplementWnd() { }

	// RVA: 0x1859348 Offset: 0x1859348 VA: 0x1859348
	public void <>iFixBaseProxy_OnTokenComplementFinished() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EMainViewStatus // TypeDefIndex: 15086
{

	// Fields
	public int value__; // 0x0
	public const UINB2RESYSMainController.EMainViewStatus Null = 0;
	public const UINB2RESYSMainController.EMainViewStatus FirstIn = 1;
	public const UINB2RESYSMainController.EMainViewStatus ZoomIn = 2;
	public const UINB2RESYSMainController.EMainViewStatus Normal = 3;
	public const UINB2RESYSMainController.EMainViewStatus ZoomOut = 4;
	public const UINB2RESYSMainController.EMainViewStatus Close = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ShareStatus // TypeDefIndex: 15087
{

	// Fields
	public int value__; // 0x0
	public const UINB2RESYSMainController.ShareStatus Sharing = 1;
	public const UINB2RESYSMainController.ShareStatus Submit = 2;
	public const UINB2RESYSMainController.ShareStatus Receive = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EDelayShowSpineStep // TypeDefIndex: 15088
{

	// Fields
	public int value__; // 0x0
	public const UINB2RESYSMainController.EDelayShowSpineStep None = 0;
	public const UINB2RESYSMainController.EDelayShowSpineStep ShowBackSpines = 1;
	public const UINB2RESYSMainController.EDelayShowSpineStep ShowTrialBanner = 2;
	public const UINB2RESYSMainController.EDelayShowSpineStep ShowTeleporting = 3;
	public const UINB2RESYSMainController.EDelayShowSpineStep ShowFront = 4;
	public const UINB2RESYSMainController.EDelayShowSpineStep Complete = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15089
{

	// Fields
	public static readonly UINB2RESYSMainController.<>c <>9; // 0x0
	public static Converter<TreasureBoxShowData, BaseItemInfo> <>9__146_0; // 0x8
	public static Converter<AwardDesc, BaseItemInfo> <>9__146_1; // 0x10

	// Methods

	// RVA: 0x18603B0 Offset: 0x18603B0 VA: 0x18603B0
	private static void .cctor() { }

	// RVA: 0x1860414 Offset: 0x1860414 VA: 0x1860414
	public void .ctor() { }

	// RVA: 0x186041C Offset: 0x186041C VA: 0x186041C
	internal BaseItemInfo <ShowPreviewByProgress>b__146_0(TreasureBoxShowData temp) { }

	// RVA: 0x18604A4 Offset: 0x18604A4 VA: 0x18604A4
	internal BaseItemInfo <ShowPreviewByProgress>b__146_1(AwardDesc temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass113_0 // TypeDefIndex: 15090
{

	// Fields
	public UINB2RESYSMainController <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x186052C Offset: 0x186052C VA: 0x186052C
	public void .ctor() { }

	// RVA: 0x1860534 Offset: 0x1860534 VA: 0x1860534
	internal void <PlayZoomOutAnim>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass153_0 // TypeDefIndex: 15091
{

	// Fields
	public int spineID; // 0x10

	// Methods

	// RVA: 0x1860568 Offset: 0x1860568 VA: 0x1860568
	public void .ctor() { }

	// RVA: 0x1860570 Offset: 0x1860570 VA: 0x1860570
	internal bool <ShowBackSpines>b__0(UINB2RESYSSpine.RoleSpineHelper x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass154_0 // TypeDefIndex: 15092
{

	// Fields
	public int backSpineID; // 0x10

	// Methods

	// RVA: 0x1860594 Offset: 0x1860594 VA: 0x1860594
	public void .ctor() { }

	// RVA: 0x186059C Offset: 0x186059C VA: 0x186059C
	internal bool <PlayBackSpineTeleporting>b__0(UINB2RESYSSpine.RoleSpineHelper x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass155_0 // TypeDefIndex: 15093
{

	// Fields
	public int newSpineID; // 0x10

	// Methods

	// RVA: 0x18605C0 Offset: 0x18605C0 VA: 0x18605C0
	public void .ctor() { }

	// RVA: 0x18605C8 Offset: 0x18605C8 VA: 0x18605C8
	internal bool <ShowFrontSpine>b__0(UINB2RESYSSpine.RoleSpineHelper x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass204_0 // TypeDefIndex: 15094
{

	// Fields
	public UINB2RESYSMainController <>4__this; // 0x10
	public UICommonGuideController ctrl; // 0x18
	public Action afterClosed; // 0x20

	// Methods

	// RVA: 0x18605EC Offset: 0x18605EC VA: 0x18605EC
	public void .ctor() { }

	// RVA: 0x18605F4 Offset: 0x18605F4 VA: 0x18605F4
	internal void <ShowGuide>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 15095
{

	// Fields
	public UINB2RESYSMainController <>4__this; // 0x10
	public List<UINetworkTexture> loadTextures; // 0x18

	// Methods

	// RVA: 0x1860618 Offset: 0x1860618 VA: 0x1860618
	public void .ctor() { }

	// RVA: 0x1860620 Offset: 0x1860620 VA: 0x1860620
	internal void <LoadCDNTextureMainView>b__0() { }
}
