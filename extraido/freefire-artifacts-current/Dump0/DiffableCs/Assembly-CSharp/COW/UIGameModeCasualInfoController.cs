// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameModeCasualInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20970
{

	// Fields
	public UIGameModeBaseItemController m_ParentController; // 0xB0
	private UIGameModeCasualInfoView m_View; // 0xB8
	private List<MapModeData> m_Data; // 0xC0
	private UIModelMapOpeningInfo m_ModelMap; // 0xC8
	private UIModelLadderMatch m_ladderModel; // 0xD0
	private UIModelClanWarV2 m_ModelClanWarV2; // 0xD8
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0xE0
	private UIModelNewPlayerUnlockFeature m_ModelUnlockFeature; // 0xE8
	private MapModeData m_SelectedMapModeData; // 0xF0
	private CSGetPlayerModeStatsRes m_CurPlayerModeStatsData; // 0xF8
	private UIGameModeNewPlayerUnlockFeatureMediumPreviewController m_GameModePreviewCtrl; // 0x100
	private ResourceID m_LimitedTimeRankNewSeasonUIFX; // 0x108
	private GameObject m_LimitedTimeRankNewSeasonGameObject; // 0x110
	private string m_LimitedTimeRankSeasonKey; // 0x118
	private int m_CurModeStatsSeasonID; // 0x120
	private bool m_CurNeedDownLoad; // 0x124
	private int m_PanelDepth; // 0x128
	private UICountDownController m_LimitedTimeRankCDCtrl; // 0x130
	private int m_CurrentSelectedIndex; // 0x138

	// Properties
	public int CurrentSelectedIndex { get; }

	// Methods

	// RVA: 0x333E744 Offset: 0x333E744 VA: 0x333E744
	public int get_CurrentSelectedIndex() { }

	// RVA: 0x333E7A4 Offset: 0x333E7A4 VA: 0x333E7A4 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x333E800 Offset: 0x333E800 VA: 0x333E800
	public static ResourceID GetResourceID() { }

	// RVA: 0x333E8AC Offset: 0x333E8AC VA: 0x333E8AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x333EF58 Offset: 0x333EF58 VA: 0x333EF58 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x333EFBC Offset: 0x333EFBC VA: 0x333EFBC
	public void SetParentController(UIGameModeBaseItemController controller) { }

	// RVA: 0x333F02C Offset: 0x333F02C VA: 0x333F02C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3340748 Offset: 0x3340748 VA: 0x3340748 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3340864 Offset: 0x3340864 VA: 0x3340864 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x333F134 Offset: 0x333F134 VA: 0x333F134
	private void RefreshCurrentSelectedIndex() { }

	// RVA: 0x3341A50 Offset: 0x3341A50 VA: 0x3341A50
	public void SetUIData(List<MapModeData> dataList) { }

	// RVA: 0x3341B4C Offset: 0x3341B4C VA: 0x3341B4C
	private void OnHelpBtnCLick() { }

	// RVA: 0x3341D6C Offset: 0x3341D6C VA: 0x3341D6C
	public void SetHelperBtnActive(bool active) { }

	// RVA: 0x3341DF4 Offset: 0x3341DF4 VA: 0x3341DF4
	private void ShowHelpBtn(MapModeData data) { }

	// RVA: 0x334141C Offset: 0x334141C VA: 0x334141C
	private void ShowModeStatsBtn(MapModeData data) { }

	// RVA: 0x334152C Offset: 0x334152C VA: 0x334152C
	private void ShowLimitedTimeRank(MapModeData data) { }

	// RVA: 0x3341F20 Offset: 0x3341F20 VA: 0x3341F20
	public void OnDownLoadStateChange(bool hasDownLoad) { }

	// RVA: 0x3342660 Offset: 0x3342660 VA: 0x3342660
	public void AdjustPanelDepthWithBase(int depth) { }

	// RVA: 0x3341F8C Offset: 0x3341F8C VA: 0x3341F8C
	private void RefreshLimitedTimeRankView() { }

	// RVA: 0x3342758 Offset: 0x3342758 VA: 0x3342758
	private bool NeedShowLimitedTimeRankNewSeasonUIFX() { }

	// RVA: 0x3340FA8 Offset: 0x3340FA8 VA: 0x3340FA8
	private bool IsPresetRoomMode(MapModeData data) { }

	// RVA: 0x334284C Offset: 0x334284C VA: 0x334284C
	private string GetGameModeName(MapModeData data) { }

	// RVA: 0x333F34C Offset: 0x333F34C VA: 0x333F34C
	private void SetSelectedMapUIData(MapModeData data) { }

	// RVA: 0x33429B0 Offset: 0x33429B0 VA: 0x33429B0
	public void PlayNewPlayerUnlockFeatureSequence() { }

	// RVA: 0x3342E50 Offset: 0x3342E50 VA: 0x3342E50
	public void OnNewPlayerUnlockFeaturePreviewEnd() { }

	// RVA: 0x3341864 Offset: 0x3341864 VA: 0x3341864
	private void UpdateGamePatternUI() { }

	// RVA: 0x3342D34 Offset: 0x3342D34 VA: 0x3342D34
	private void SetTagVfxState() { }

	// RVA: 0x3342ED0 Offset: 0x3342ED0 VA: 0x3342ED0
	public bool IsTagActive() { }

	// RVA: 0x3341034 Offset: 0x3341034 VA: 0x3341034
	private List<MapModeData> GetSelectedPickableMaps(uint gameMode, uint matchMode) { }

	// RVA: 0x3340340 Offset: 0x3340340 VA: 0x3340340
	private void RefreshOpeningUI() { }

	// RVA: 0x3342F54 Offset: 0x3342F54 VA: 0x3342F54
	private void SetClanWarLevelLimit(bool levelSatisfy) { }

	// RVA: 0x3343138 Offset: 0x3343138 VA: 0x3343138
	private void OnSwitchMapModeClick() { }

	// RVA: 0x33435B8 Offset: 0x33435B8 VA: 0x33435B8
	private void OnLimitedTimeRankBtnClick() { }

	// RVA: 0x3343810 Offset: 0x3343810 VA: 0x3343810
	private void OnLimitedTimeRankNewSeasonBtnClick() { }

	// RVA: 0x33439FC Offset: 0x33439FC VA: 0x33439FC
	private void OnModeStatsBtnClick() { }

	// RVA: 0x33416FC Offset: 0x33416FC VA: 0x33416FC
	private void OnPlayerModeStatsGet(object[] param) { }

	// RVA: 0x3344020 Offset: 0x3344020 VA: 0x3344020
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x33440FC Offset: 0x33440FC VA: 0x33440FC
	private void <RefreshLimitedTimeRankView>b__38_0() { }

	// RVA: 0x3344104 Offset: 0x3344104 VA: 0x3344104
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3344180 Offset: 0x3344180 VA: 0x3344180
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3344188 Offset: 0x3344188 VA: 0x3344188
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3344190 Offset: 0x3344190 VA: 0x3344190
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass48_0 // TypeDefIndex: 20968
{

	// Fields
	public MapModeData map; // 0x10

	// Methods

	// RVA: 0x3342F4C Offset: 0x3342F4C VA: 0x3342F4C
	public void .ctor() { }

	// RVA: 0x3344198 Offset: 0x3344198 VA: 0x3344198
	internal bool <GetSelectedPickableMaps>b__0(MapModeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 20969
{

	// Fields
	public UIGameModeCasualInfoController <>4__this; // 0x10
	public GameModeStatsConfigManager.GameModeStatsConfig config; // 0x18

	// Methods

	// RVA: 0x3344018 Offset: 0x3344018 VA: 0x3344018
	public void .ctor() { }

	// RVA: 0x33441CC Offset: 0x33441CC VA: 0x33441CC
	internal void <OnModeStatsBtnClick>b__0() { }
}
