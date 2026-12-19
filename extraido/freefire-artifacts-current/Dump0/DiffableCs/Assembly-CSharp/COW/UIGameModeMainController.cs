// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGameModeMainController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20987
{

	// Fields
	private UIGameModeMainView m_View; // 0xF0
	private UIModelMapOpeningInfo m_ModelMap; // 0xF8
	private UIModelVeteran m_ModelVeteran; // 0x100
	private UIModelSceneEdit m_ModelSceneEdit; // 0x108
	private UIModelUser m_ModelUser; // 0x110
	private UIPeriodicRankMapSelectController m_PeriodicRankMapSelectController; // 0x118
	private UIGameModePeriodicRankInfoController m_PeriodicRankInfoCtrl; // 0x120
	private UIHippoCrisisGameModeController m_HippoCrisisGameModeCtrl; // 0x128
	private UIVeteranFirstGameRewardController m_VeteranRewardCtrl; // 0x130
	private bool m_IsGuest; // 0x138
	private string TRAINING_GUIDE; // 0x140
	private string SOCIAL_GUIDE; // 0x148
	private string FREE_CUSTOM_ROOM; // 0x150
	private string CRAFTLAND_GAME_MODE; // 0x158
	private string m_UGCTipTransify; // 0x160
	private string m_UGCTipPlayerPrefKey; // 0x168
	private bool m_isEnoughLevel; // 0x170
	private bool m_isCsRankEnoughLevel; // 0x171
	private bool m_isBrRankEnoughLevel; // 0x172
	private bool m_ShowNewModeGuide; // 0x173
	private UIModelPeriodicLadderMatch m_ModelPeriodicLadderMatch; // 0x178
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x180
	private UIModelOptionalDownload m_ModelDownload; // 0x188
	private UIModelLobbyEventBubble m_ModelLobbyEventBubble; // 0x190
	private UITable2.Item m_NewModeTable2Item; // 0x198
	private UINewDownloadInfoController m_trainDownloadCtrl; // 0x1A0
	private UINewDownloadInfoController m_socialDownloadCtrl; // 0x1A8
	private UINewDownloadInfoController m_UGCDownloadCtrl; // 0x1B0
	public int CSGuideItemIndex; // 0x1B8
	private int m_BRRankItemIndex; // 0x1BC
	private uint m_CloseDelayCall; // 0x1C0
	private UICommonGuideController m_CSGuideCtrl; // 0x1C8
	private Dictionary<ResourceID, Transform> m_AsynLoadEffectDict; // 0x1D0
	private Dictionary<uint, Transform> m_AsnyLoadEffectDict2; // 0x1D8
	private bool m_DataInit; // 0x1E0
	private bool m_IsInGame; // 0x1E1
	private int m_RefreshUGCMapsCountDown; // 0x1E4
	private uint m_RefreshUGCMapsDelayCall; // 0x1E8
	private uint m_UGCOfflineTipDelayCall; // 0x1EC
	private uint m_UGCEnterBtnAnimDelayCall; // 0x1F0
	private Vector3 m_StartTweenFromRight; // 0x1F4
	private Vector3 m_StartTweenToRight; // 0x200
	private Vector3 m_StartTweenFromLeft; // 0x20C
	private Vector3 m_StartTweenToLeft; // 0x218
	private float m_TweenPosDeltaLimit; // 0x224
	private bool m_SwipeTriggered; // 0x228
	private uint m_SwipeDelayCall; // 0x22C
	private bool m_IsUGCWorkshopEnterWndShowing; // 0x230
	private UIGameModeMainController.E_ViewState m_ViewState; // 0x234
	private Coroutine m_CSGuideCoroutine; // 0x238
	private bool m_bIsCSGuideCloseAni; // 0x240
	public bool IsShowCSGuide; // 0x241
	public bool hasTriggerCsGuide; // 0x242
	private Coroutine m_DelayRefreshLeftHippoCrisisModeView; // 0x248

	// Methods

	// RVA: 0x334F478 Offset: 0x334F478 VA: 0x334F478
	public static ResourceID GetResourceID() { }

	// RVA: 0x334F524 Offset: 0x334F524 VA: 0x334F524 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3351F6C Offset: 0x3351F6C VA: 0x3351F6C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3351FD0 Offset: 0x3351FD0 VA: 0x3351FD0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3352148 Offset: 0x3352148 VA: 0x3352148 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x33508A8 Offset: 0x33508A8 VA: 0x33508A8
	private void AddAynsLoadVFX(ResourceID resourceID, Transform parent) { }

	// RVA: 0x33521A8 Offset: 0x33521A8 VA: 0x33521A8
	private void OnAsyncLoadResFinished(uint ticket, bool success, Object obj) { }

	[IteratorStateMachine]
	// RVA: 0x3352310 Offset: 0x3352310 VA: 0x3352310
	private IEnumerator LoadVFX() { }

	// RVA: 0x3351728 Offset: 0x3351728 VA: 0x3351728
	private void InitTable2Template() { }

	// RVA: 0x33519AC Offset: 0x33519AC VA: 0x33519AC
	private void InitUGCTalbeTemplate() { }

	// RVA: 0x3350BC8 Offset: 0x3350BC8 VA: 0x3350BC8
	private void SetCraftlandEntryIcon() { }

	// RVA: 0x3350D54 Offset: 0x3350D54 VA: 0x3350D54
	private void SetTrainingGuide() { }

	// RVA: 0x3350FF8 Offset: 0x3350FF8 VA: 0x3350FF8
	private void SetSocialGuide() { }

	// RVA: 0x33523C4 Offset: 0x33523C4 VA: 0x33523C4
	private void OnEnable() { }

	// RVA: 0x33524AC Offset: 0x33524AC VA: 0x33524AC
	private void OnDisable() { }

	// RVA: 0x3352528 Offset: 0x3352528 VA: 0x3352528
	public void ShowCSGuide() { }

	[IteratorStateMachine]
	// RVA: 0x33525CC Offset: 0x33525CC VA: 0x33525CC
	private IEnumerator CorShowCSGuide() { }

	// RVA: 0x3352678 Offset: 0x3352678 VA: 0x3352678
	public void CreateCSGuide(UIWidget widget) { }

	// RVA: 0x3352A50 Offset: 0x3352A50 VA: 0x3352A50
	private void OnClickCSGameGuide() { }

	// RVA: 0x3352C28 Offset: 0x3352C28 VA: 0x3352C28
	public void SetUIData() { }

	// RVA: 0x3354EB8 Offset: 0x3354EB8 VA: 0x3354EB8
	private bool IsPresetRoomMode(MapModeData mapModeData) { }

	// RVA: 0x3354F3C Offset: 0x3354F3C VA: 0x3354F3C
	private UIModelMapOpeningInfo.GameModeSortData CreateGameModeSortData(uint sortId, List<MapModeData> mapModeList) { }

	// RVA: 0x3355004 Offset: 0x3355004 VA: 0x3355004
	private UIModelMapOpeningInfo.GameModeSortData CreateSingleMapGameModeSortData(uint sortId, MapModeData mapModeData) { }

	// RVA: 0x3352E4C Offset: 0x3352E4C VA: 0x3352E4C
	private void ProcessGameModeList(List<UIModelMapOpeningInfo.GameModeSortData> gameModeList) { }

	// RVA: 0x33539D8 Offset: 0x33539D8 VA: 0x33539D8
	private void BuildGameModeTable(List<UIModelMapOpeningInfo.GameModeSortData> gameModeList) { }

	// RVA: 0x33551E0 Offset: 0x33551E0 VA: 0x33551E0
	private void OnFinishBuild() { }

	// RVA: 0x335452C Offset: 0x335452C VA: 0x335452C
	private void BuildUGCGameModeTable(List<WorkshopCraftlandRecommendationInfo> info) { }

	// RVA: 0x3354850 Offset: 0x3354850 VA: 0x3354850
	private void ScrollForNotEnoughLevel() { }

	// RVA: 0x3354A60 Offset: 0x3354A60 VA: 0x3354A60
	private void RefreshPeriodicRankMode() { }

	[IteratorStateMachine]
	// RVA: 0x3354C80 Offset: 0x3354C80 VA: 0x3354C80
	private IEnumerator DelayRefreshLeftHippoCrisisModeView() { }

	// RVA: 0x33553B8 Offset: 0x33553B8 VA: 0x33553B8
	private void RefreshLeftHippoCrisisModeView() { }

	// RVA: 0x3354D2C Offset: 0x3354D2C VA: 0x3354D2C
	private void RefreshVeteran() { }

	// RVA: 0x33552C4 Offset: 0x33552C4 VA: 0x33552C4
	private bool ShowLeftHippoCrisisAtLeftBottom() { }

	// RVA: 0x335152C Offset: 0x335152C VA: 0x335152C
	private void RefreshScrollPos() { }

	// RVA: 0x33557E0 Offset: 0x33557E0 VA: 0x33557E0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3355DE0 Offset: 0x3355DE0 VA: 0x3355DE0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3356228 Offset: 0x3356228 VA: 0x3356228
	private void OnCustomRoomClick() { }

	// RVA: 0x33566F8 Offset: 0x33566F8 VA: 0x33566F8
	private void OnTrainingClick2() { }

	// RVA: 0x3356838 Offset: 0x3356838 VA: 0x3356838
	private void OnTrainingClick() { }

	// RVA: 0x3356B6C Offset: 0x3356B6C VA: 0x3356B6C
	private void OnSocialClick2() { }

	// RVA: 0x3357778 Offset: 0x3357778 VA: 0x3357778
	private void OnSocialClick() { }

	// RVA: 0x3357AAC Offset: 0x3357AAC VA: 0x3357AAC
	public void OnUGCEnterBtnClick() { }

	// RVA: 0x3357B0C Offset: 0x3357B0C VA: 0x3357B0C
	private void OnEnterUGC() { }

	// RVA: 0x33581CC Offset: 0x33581CC VA: 0x33581CC
	private void OnOldEnterUGC() { }

	// RVA: 0x33588A0 Offset: 0x33588A0 VA: 0x33588A0
	private void OnUGCRoomBtnClick() { }

	// RVA: 0x3358AA8 Offset: 0x3358AA8 VA: 0x3358AA8
	private void OnNormalBtnClick() { }

	// RVA: 0x3358B0C Offset: 0x3358B0C VA: 0x3358B0C
	private UIUGCWorkshopEnterWndController GetUGCWorkshopEnterWnd() { }

	// RVA: 0x3358C80 Offset: 0x3358C80 VA: 0x3358C80
	private void OnStateShowUIUGCWorkshopEnterWnd() { }

	// RVA: 0x3358D2C Offset: 0x3358D2C VA: 0x3358D2C
	private void OnStateCloseUIUGCWorkshopEnterWnd() { }

	// RVA: 0x3354DFC Offset: 0x3354DFC VA: 0x3354DFC
	public void SelectUGCTab() { }

	// RVA: 0x3358DC0 Offset: 0x3358DC0 VA: 0x3358DC0
	private void CheckCraftlandOfflineGuide2() { }

	// RVA: 0x3359234 Offset: 0x3359234 VA: 0x3359234
	private void ScrollToMapItem() { }

	// RVA: 0x3359420 Offset: 0x3359420 VA: 0x3359420
	private void OnUGCBtnClick() { }

	// RVA: 0x3359A58 Offset: 0x3359A58 VA: 0x3359A58
	private void OnUGCRefreshBtnClick() { }

	// RVA: 0x3359B20 Offset: 0x3359B20 VA: 0x3359B20
	private void UpdateRefreshButtonCountdown() { }

	// RVA: 0x3359CE4 Offset: 0x3359CE4 VA: 0x3359CE4
	private void OnGiftBtnClick() { }

	// RVA: 0x3359EEC Offset: 0x3359EEC VA: 0x3359EEC
	private void OnFullScreenBtnClick(GameObject go) { }

	// RVA: 0x335A00C Offset: 0x335A00C VA: 0x335A00C
	private void OnFullScreenBtnDragStart(GameObject go) { }

	// RVA: 0x335A240 Offset: 0x335A240 VA: 0x335A240
	private void OnFullScreenBtnDrag(GameObject go, Vector2 delta) { }

	// RVA: 0x335A43C Offset: 0x335A43C VA: 0x335A43C
	private void OnFullScreenBtnDragEnd(GameObject go) { }

	// RVA: 0x335A628 Offset: 0x335A628 VA: 0x335A628
	private void OnSceneEditHelpClick() { }

	// RVA: 0x335A72C Offset: 0x335A72C VA: 0x335A72C
	private void OnLeaveBtnClick() { }

	// RVA: 0x335A94C Offset: 0x335A94C VA: 0x335A94C Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x335A9B4 Offset: 0x335A9B4 VA: 0x335A9B4 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x335AA44 Offset: 0x335AA44 VA: 0x335AA44 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x335AB60 Offset: 0x335AB60 VA: 0x335AB60 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x335B084 Offset: 0x335B084 VA: 0x335B084
	private void RefreshSocialAreaWithUGCMapResDownloader() { }

	// RVA: 0x335B4D0 Offset: 0x335B4D0 VA: 0x335B4D0
	private void RefreshSocialAreaOptionalMapResDownloader() { }

	// RVA: 0x335B7BC Offset: 0x335B7BC VA: 0x335B7BC
	private void CorShowItem(UiUgcGoposMapmodeCorshowContext ctx) { }

	// RVA: 0x335BA64 Offset: 0x335BA64 VA: 0x335BA64
	public bool IsInGameModeItemData(MapModeData data, GameModeItemData itemData) { }

	// RVA: 0x335BBC0 Offset: 0x335BBC0 VA: 0x335BBC0
	public void ScrollToMap(MapModeData scrollMapData) { }

	// RVA: 0x335BC70 Offset: 0x335BC70 VA: 0x335BC70
	public int GetScrollViewPanelDepth() { }

	// RVA: 0x335BCE8 Offset: 0x335BCE8 VA: 0x335BCE8
	private void OnOpenPeriodicRankMapSelector(bool flag) { }

	// RVA: 0x335BED0 Offset: 0x335BED0 VA: 0x335BED0
	private void Update() { }

	// RVA: 0x335C09C Offset: 0x335C09C VA: 0x335C09C Slot: 67
	public override bool NeedSetLobbyObjectVisibleState() { }

	// RVA: 0x335C0FC Offset: 0x335C0FC VA: 0x335C0FC
	private float GetScrollViewRightDelta(UIScrollView scrollView) { }

	// RVA: 0x335C224 Offset: 0x335C224 VA: 0x335C224
	private float GetScrollViewLeftDelta(UIScrollView scrollView) { }

	// RVA: 0x335095C Offset: 0x335095C VA: 0x335095C
	private void BindScrollView() { }

	// RVA: 0x335C34C Offset: 0x335C34C VA: 0x335C34C
	private void RefreshNextTweenPos(float deltaX) { }

	// RVA: 0x335C3F8 Offset: 0x335C3F8 VA: 0x335C3F8
	private void RefreshPreviousTweenPos(float deltaX) { }

	// RVA: 0x335C4A4 Offset: 0x335C4A4 VA: 0x335C4A4
	private void RefreshNextBtnAlpha(float deltaX) { }

	// RVA: 0x335C55C Offset: 0x335C55C VA: 0x335C55C
	private void RefreshPreviousBtnAlpha(float deltaX) { }

	// RVA: 0x3351E64 Offset: 0x3351E64 VA: 0x3351E64
	private void RefreshNextTween(float offset) { }

	// RVA: 0x3351EE8 Offset: 0x3351EE8 VA: 0x3351EE8
	private void RefreshPreviousTween(float offset) { }

	// RVA: 0x3351A8C Offset: 0x3351A8C VA: 0x3351A8C
	private void RefreshState(UIGameModeMainController.E_ViewState E_ViewState) { }

	// RVA: 0x335616C Offset: 0x335616C VA: 0x335616C
	private void CancelSwipeDelayCall() { }

	// RVA: 0x335129C Offset: 0x335129C VA: 0x335129C
	private void SetCraftlandGuide() { }

	// RVA: 0x3355CD8 Offset: 0x3355CD8 VA: 0x3355CD8
	private void CheckSocialAreaUGCMapAvailable() { }

	// RVA: 0x3359838 Offset: 0x3359838 VA: 0x3359838
	private bool CheckCraftlandOfflineGuide1() { }

	// RVA: 0x335C614 Offset: 0x335C614 VA: 0x335C614
	private string GetUGCTipTransifyKey() { }

	// RVA: 0x335C6E8 Offset: 0x335C6E8 VA: 0x335C6E8 Slot: 39
	public override void Show() { }

	// RVA: 0x335C7E4 Offset: 0x335C7E4 VA: 0x335C7E4 Slot: 40
	public override void Hide() { }

	// RVA: 0x335C92C Offset: 0x335C92C VA: 0x335C92C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x335CAFC Offset: 0x335CAFC VA: 0x335CAFC
	private UITable2.IUITable2Item <InitTable2Template>b__58_0() { }

	[CompilerGenerated]
	// RVA: 0x335CBB0 Offset: 0x335CBB0 VA: 0x335CBB0
	private UITable2.IUITable2Item <InitTable2Template>b__58_1() { }

	[CompilerGenerated]
	// RVA: 0x335CC64 Offset: 0x335CC64 VA: 0x335CC64
	private UITable2.IUITable2Item <InitTable2Template>b__58_2() { }

	[CompilerGenerated]
	// RVA: 0x335CD18 Offset: 0x335CD18 VA: 0x335CD18
	private UITable2.IUITable2Item <InitTable2Template>b__58_3() { }

	[CompilerGenerated]
	// RVA: 0x335CDCC Offset: 0x335CDCC VA: 0x335CDCC
	private UITable2.IUITable2Item <InitTable2Template>b__58_4() { }

	[CompilerGenerated]
	// RVA: 0x335CE80 Offset: 0x335CE80 VA: 0x335CE80
	private UITable2.IUITable2Item <InitTable2Template>b__58_5() { }

	[CompilerGenerated]
	// RVA: 0x335CF34 Offset: 0x335CF34 VA: 0x335CF34
	private UITable2.IUITable2Item <InitUGCTalbeTemplate>b__59_0() { }

	[CompilerGenerated]
	// RVA: 0x335D068 Offset: 0x335D068 VA: 0x335D068
	private void <BuildUGCGameModeTable>b__80_0() { }

	[CompilerGenerated]
	// RVA: 0x335D07C Offset: 0x335D07C VA: 0x335D07C
	private void <UpdateRefreshButtonCountdown>b__109_0() { }

	[CompilerGenerated]
	// RVA: 0x335D080 Offset: 0x335D080 VA: 0x335D080
	private void <OnDataChanged>b__120_0() { }

	[CompilerGenerated]
	// RVA: 0x335D130 Offset: 0x335D130 VA: 0x335D130
	private void <RefreshSocialAreaOptionalMapResDownloader>b__122_0() { }

	[CompilerGenerated]
	// RVA: 0x335D1E0 Offset: 0x335D1E0 VA: 0x335D1E0
	private void <BindScrollView>b__132_0() { }

	[CompilerGenerated]
	// RVA: 0x335D1E4 Offset: 0x335D1E4 VA: 0x335D1E4
	private void <BindScrollView>b__132_1() { }

	[CompilerGenerated]
	// RVA: 0x335D1E8 Offset: 0x335D1E8 VA: 0x335D1E8
	private void <BindScrollView>b__132_2() { }

	[CompilerGenerated]
	// RVA: 0x335D360 Offset: 0x335D360 VA: 0x335D360
	private void <BindScrollView>b__132_3() { }

	[CompilerGenerated]
	// RVA: 0x335D4E4 Offset: 0x335D4E4 VA: 0x335D4E4
	private void <BindScrollView>b__132_4() { }

	[CompilerGenerated]
	// RVA: 0x335D734 Offset: 0x335D734 VA: 0x335D734
	private void <BindScrollView>b__132_6() { }

	[CompilerGenerated]
	// RVA: 0x335D818 Offset: 0x335D818 VA: 0x335D818
	private void <BindScrollView>b__132_5() { }

	[CompilerGenerated]
	// RVA: 0x335DA68 Offset: 0x335DA68 VA: 0x335DA68
	private void <BindScrollView>b__132_7() { }

	// RVA: 0x335DB4C Offset: 0x335DB4C VA: 0x335DB4C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x335DB54 Offset: 0x335DB54 VA: 0x335DB54
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x335DB5C Offset: 0x335DB5C VA: 0x335DB5C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x335DB64 Offset: 0x335DB64 VA: 0x335DB64
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x335DB6C Offset: 0x335DB6C VA: 0x335DB6C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x335DB74 Offset: 0x335DB74 VA: 0x335DB74
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x335DB7C Offset: 0x335DB7C VA: 0x335DB7C
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x335DB84 Offset: 0x335DB84 VA: 0x335DB84
	public bool <>iFixBaseProxy_IgnoreEsc() { }

	// RVA: 0x335DB8C Offset: 0x335DB8C VA: 0x335DB8C
	public bool <>iFixBaseProxy_NeedSetLobbyObjectVisibleState() { }

	// RVA: 0x335DB94 Offset: 0x335DB94 VA: 0x335DB94
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x335DB9C Offset: 0x335DB9C VA: 0x335DB9C
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum E_ViewState // TypeDefIndex: 20979
{

	// Fields
	public int value__; // 0x0
	public const UIGameModeMainController.E_ViewState Official = 0;
	public const UIGameModeMainController.E_ViewState UGC = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20980
{

	// Fields
	public static readonly UIGameModeMainController.<>c <>9; // 0x0
	public static Predicate<WorkshopCraftlandRecommendationInfo> <>9__143_0; // 0x8

	// Methods

	// RVA: 0x335DBA4 Offset: 0x335DBA4 VA: 0x335DBA4
	private static void .cctor() { }

	// RVA: 0x335DC08 Offset: 0x335DC08 VA: 0x335DC08
	public void .ctor() { }

	// RVA: 0x335DC10 Offset: 0x335DC10 VA: 0x335DC10
	internal bool <CheckCraftlandOfflineGuide1>b__143_0(WorkshopCraftlandRecommendationInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 20981
{

	// Fields
	public UIGameModeMainController <>4__this; // 0x10
	public UIUGCMapItemController offlineMapItem; // 0x18

	// Methods

	// RVA: 0x335DC48 Offset: 0x335DC48 VA: 0x335DC48
	public void .ctor() { }

	// RVA: 0x335DC50 Offset: 0x335DC50 VA: 0x335DC50
	internal void <CheckCraftlandOfflineGuide2>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass121_0 // TypeDefIndex: 20982
{

	// Fields
	public UIGameModeMainController <>4__this; // 0x10
	public UGCSimpleDownloadTask resDownloadTask; // 0x18

	// Methods

	// RVA: 0x335DD10 Offset: 0x335DD10 VA: 0x335DD10
	public void .ctor() { }

	// RVA: 0x335DD18 Offset: 0x335DD18 VA: 0x335DD18
	internal void <RefreshSocialAreaWithUGCMapResDownloader>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 20983
{

	// Fields
	public UIGameModeMainController <>4__this; // 0x10
	public UGCSimpleDownloadTask resDownloadTask; // 0x18
	public uint mainTagID; // 0x20

	// Methods

	// RVA: 0x335DD4C Offset: 0x335DD4C VA: 0x335DD4C
	public void .ctor() { }

	// RVA: 0x335DD54 Offset: 0x335DD54 VA: 0x335DD54
	internal void <OnSocialClick2>b__0() { }

	// RVA: 0x335DE3C Offset: 0x335DE3C VA: 0x335DE3C
	internal void <OnSocialClick2>b__1() { }

	// RVA: 0x335DECC Offset: 0x335DECC VA: 0x335DECC
	internal void <OnSocialClick2>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CorShowCSGuide>d__70 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20984
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeMainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x335DFB4 Offset: 0x335DFB4 VA: 0x335DFB4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x335DFE0 Offset: 0x335DFE0 VA: 0x335DFE0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x335DFE4 Offset: 0x335DFE4 VA: 0x335DFE4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x335E1B8 Offset: 0x335E1B8 VA: 0x335E1B8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x335E1C0 Offset: 0x335E1C0 VA: 0x335E1C0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x335E200 Offset: 0x335E200 VA: 0x335E200 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshLeftHippoCrisisModeView>d__84 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20985
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeMainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x335E208 Offset: 0x335E208 VA: 0x335E208
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x335E234 Offset: 0x335E234 VA: 0x335E234 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x335E238 Offset: 0x335E238 VA: 0x335E238 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x335E2BC Offset: 0x335E2BC VA: 0x335E2BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x335E2C4 Offset: 0x335E2C4 VA: 0x335E2C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x335E304 Offset: 0x335E304 VA: 0x335E304 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadVFX>d__57 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20986
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeMainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x335E30C Offset: 0x335E30C VA: 0x335E30C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x335E338 Offset: 0x335E338 VA: 0x335E338 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x335E33C Offset: 0x335E33C VA: 0x335E33C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x335E71C Offset: 0x335E71C VA: 0x335E71C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x335E724 Offset: 0x335E724 VA: 0x335E724 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x335E764 Offset: 0x335E764 VA: 0x335E764 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
