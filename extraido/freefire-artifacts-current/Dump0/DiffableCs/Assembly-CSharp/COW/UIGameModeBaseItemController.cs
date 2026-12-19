// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameModeBaseItemController : UIBaseController, IUIModelDataChangeObserver, UITable2.IUITable2Item // TypeDefIndex: 20966
{

	// Fields
	protected List<MapModeData> m_MapDataList; // 0xB0
	protected MapModeData m_SelectedMapData; // 0xB8
	protected UIModelMapOpeningInfo m_ModelMap; // 0xC0
	protected UIModelLobbyEventBubble m_LobbyEventBubble; // 0xC8
	protected UIGameModeBaseItemView m_View; // 0xD0
	protected EGameModeUIType m_UIType; // 0xD8
	protected UINewDownloadInfoController m_Downloader; // 0xE0
	protected bool m_CanOpenMode; // 0xE8
	protected int m_depth; // 0xEC
	protected List<ResourceID> m_NeedDownloadRes; // 0xF0
	protected uint m_DelayCall; // 0xF8
	protected int m_CurSelectedIndex; // 0xFC
	protected bool m_NeedCheckDuoVersion; // 0x100
	protected bool m_DuoVersionNodeActive; // 0x101
	protected bool m_IsBeBanMatch; // 0x102
	private UICountDownController m_BanMatchCDCtrl; // 0x108
	protected UIGameModeOpenDetailsController m_DetailController; // 0x110
	protected UIModelOptionalDownload m_ModelDownload; // 0x118
	private ModePageLiveEffectsData m_LoadedLiveEffectsData; // 0x120
	private GameObject m_LoadedLiveEffectObj; // 0x128
	protected int m_Table2ItemIndex; // 0x130
	private GameObject m_SelectVFX; // 0x138
	private GameObject m_ClickVFX; // 0x140
	private uint m_LiveEffectTicket; // 0x148
	public ResDownloadType m_ResType; // 0x14C
	private Coroutine m_LiveEffectCoroutine; // 0x150
	private static Vector3 DOWNLOADICONPOS; // 0x0
	private GameObject m_PickHighLightEffect; // 0x158
	private ResourceID m_InstantiatedTipsBtnResID; // 0x160
	private GameObject m_TopRightTipsBtnContent; // 0x168
	protected UIModelMapOpeningInfo.PGCMapInfo m_PGCMapInfo; // 0x170
	protected UGCSimpleDownloadTask m_PGCMapDownloadTask; // 0x178
	protected UIModelUser m_ModelUser; // 0x180
	private GameObject m_CSPeakTournamentBgEffect; // 0x188
	protected const uint GOTOBIND_TIPSCHANGELEVEL = 5;

	// Methods

	// RVA: 0x331D6E0 Offset: 0x331D6E0 VA: 0x331D6E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x330E960 Offset: 0x330E960 VA: 0x330E960
	public UIWidget GetWidget() { }

	// RVA: 0x330E9C8 Offset: 0x330E9C8 VA: 0x330E9C8
	public UIButton GetGuideButton() { }

	// RVA: 0x3309870 Offset: 0x3309870 VA: 0x3309870 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x330B390 Offset: 0x330B390 VA: 0x330B390 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3318FF8 Offset: 0x3318FF8 VA: 0x3318FF8 Slot: 61
	public virtual void SetUIData(uint matchMode, List<MapModeData> dataList, EGameModeUIType gameModeUiType) { }

	// RVA: 0x3311618 Offset: 0x3311618 VA: 0x3311618 Slot: 62
	protected virtual ResourceID ClickEffectResID() { }

	// RVA: 0x3311560 Offset: 0x3311560 VA: 0x3311560 Slot: 63
	protected virtual ResourceID SelectEffectResID() { }

	// RVA: 0x331B12C Offset: 0x331B12C VA: 0x331B12C
	protected void InitSelectedState() { }

	// RVA: 0x331DD0C Offset: 0x331DD0C VA: 0x331DD0C Slot: 64
	public virtual void HideNewModeFX() { }

	// RVA: 0x330C7F4 Offset: 0x330C7F4 VA: 0x330C7F4 Slot: 65
	public virtual void SetPickHighLight(bool state) { }

	// RVA: 0x331DD68 Offset: 0x331DD68 VA: 0x331DD68 Slot: 66
	public virtual void SetSelectedObjActive(bool show) { }

	// RVA: 0x331D8B0 Offset: 0x331D8B0 VA: 0x331D8B0
	protected void RefreshAvailableMap() { }

	// RVA: 0x330EE8C Offset: 0x330EE8C VA: 0x330EE8C Slot: 67
	protected virtual void SetItemUIData(List<MapModeData> dataList) { }

	// RVA: 0x33174D0 Offset: 0x33174D0 VA: 0x33174D0
	protected bool IsPresetRoomMode(MapModeData mapModeData) { }

	// RVA: 0x331B41C Offset: 0x331B41C VA: 0x331B41C
	protected void updateDownloadList() { }

	// RVA: 0x331172C Offset: 0x331172C VA: 0x331172C Slot: 68
	protected virtual bool GamemodeInActivityStyle() { }

	// RVA: 0x331B2D4 Offset: 0x331B2D4 VA: 0x331B2D4
	protected void SetDownLoadViewVisiable(bool flag) { }

	// RVA: 0x331A43C Offset: 0x331A43C VA: 0x331A43C Slot: 69
	protected virtual void OnDownLoadStateChange(bool flag) { }

	// RVA: 0x330B6A8 Offset: 0x330B6A8 VA: 0x330B6A8 Slot: 70
	protected virtual void SetMapModeUI(MapModeData mapModeData) { }

	// RVA: 0x331183C Offset: 0x331183C VA: 0x331183C Slot: 71
	protected virtual bool TryGetNetworkTextureSuperiorToMapMode(out string url) { }

	// RVA: 0x331A374 Offset: 0x331A374 VA: 0x331A374 Slot: 72
	protected virtual void SetInfoCtrlHelperBtnActive(bool active) { }

	// RVA: 0x33119BC Offset: 0x33119BC VA: 0x33119BC Slot: 73
	protected virtual bool IsTopRightTakenByInfoCtrl() { }

	// RVA: 0x3311A8C Offset: 0x3311A8C VA: 0x3311A8C Slot: 74
	public virtual int GetDropdownLikePanelBaseDepth() { }

	// RVA: 0x331EB90 Offset: 0x331EB90 VA: 0x331EB90
	protected void ClipCDNTexture() { }

	// RVA: 0x331E6E4 Offset: 0x331E6E4 VA: 0x331E6E4
	protected void SetOpenDetailsUI() { }

	// RVA: 0x331EDE0 Offset: 0x331EDE0 VA: 0x331EDE0
	private uint GetServerCDNLiveEffectsID(MapModeData mapModeData) { }

	// RVA: 0x331DFC4 Offset: 0x331DFC4 VA: 0x331DFC4
	protected bool LoadLiveEffects(MapModeData mapModeData) { }

	// RVA: 0x331E334 Offset: 0x331E334 VA: 0x331E334
	private void AdjustOverLivePanelDepth() { }

	// RVA: 0x331F3C0 Offset: 0x331F3C0 VA: 0x331F3C0
	private void OnAsyncLoadLiveEffectFinish(uint ticket, bool success, Object obj) { }

	// RVA: 0x331EF04 Offset: 0x331EF04 VA: 0x331EF04
	private bool LoadLiveEffectRes() { }

	// RVA: 0x331F5A8 Offset: 0x331F5A8 VA: 0x331F5A8
	public void OnDuoVersionBtnClick() { }

	// RVA: 0x331F740 Offset: 0x331F740 VA: 0x331F740
	private void OnBanMatchBtnClick() { }

	// RVA: 0x330F3C4 Offset: 0x330F3C4 VA: 0x330F3C4 Slot: 75
	protected virtual void OnPanelOverLiveEffectsDepthChange(int overLifeEffectPanelDepth) { }

	// RVA: 0x330D500 Offset: 0x330D500 VA: 0x330D500 Slot: 76
	public virtual void OnModeBtnClick() { }

	// RVA: 0x331F828 Offset: 0x331F828 VA: 0x331F828
	private bool CheckMapCanPick(MapModeData mapData) { }

	// RVA: 0x331FA18 Offset: 0x331FA18 VA: 0x331FA18
	protected void OnMapPickWndConfirm(uint gameMode, uint matchMode) { }

	// RVA: 0x330EAD0 Offset: 0x330EAD0 VA: 0x330EAD0 Slot: 77
	protected virtual void OnGameModeVisiableChange(bool data) { }

	// RVA: 0x331FAD8 Offset: 0x331FAD8 VA: 0x331FAD8
	protected void OnHLDefaultMap(MapModeData ctx) { }

	// RVA: 0x331FC04 Offset: 0x331FC04 VA: 0x331FC04
	private void OnMapModeChooseSuccess(MapModeData ctx) { }

	// RVA: 0x3314A48 Offset: 0x3314A48 VA: 0x3314A48 Slot: 78
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x331FD30 Offset: 0x331FD30 VA: 0x331FD30 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x331A4FC Offset: 0x331A4FC VA: 0x331A4FC Slot: 79
	protected virtual void OnRoomCreateRuleUpdated() { }

	// RVA: 0x331A1E8 Offset: 0x331A1E8 VA: 0x331A1E8 Slot: 80
	protected virtual void OnGroupModeStateChanged() { }

	// RVA: 0x331E65C Offset: 0x331E65C VA: 0x331E65C
	protected bool IsPinnedClassicMode(MapModeData mapModeData) { }

	// RVA: 0x331FE84 Offset: 0x331FE84 VA: 0x331FE84
	public void SetSelectedMapDataByIndex(int index) { }

	// RVA: 0x331942C Offset: 0x331942C VA: 0x331942C
	public void SetCSGuideTip() { }

	// RVA: 0x331FF94 Offset: 0x331FF94 VA: 0x331FF94 Slot: 58
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x33200D8 Offset: 0x33200D8 VA: 0x33200D8 Slot: 59
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3320170 Offset: 0x3320170 VA: 0x3320170 Slot: 60
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x331D78C Offset: 0x331D78C VA: 0x331D78C
	public void RefreshDuoVersionNode() { }

	// RVA: 0x3311BC0 Offset: 0x3311BC0 VA: 0x3311BC0 Slot: 81
	protected virtual bool CheckDuoVersionState() { }

	// RVA: 0x330AAD8 Offset: 0x330AAD8 VA: 0x330AAD8
	public void RefreshBanMatchView() { }

	// RVA: 0x3311C80 Offset: 0x3311C80 VA: 0x3311C80 Slot: 82
	protected virtual bool CheckBanMatchState(ref long punishUntil) { }

	// RVA: 0x3311D40 Offset: 0x3311D40 VA: 0x3311D40 Slot: 83
	protected virtual bool IsBeforeCurrentRankSeasonInfoStartTime() { }

	// RVA: 0x3311DF8 Offset: 0x3311DF8 VA: 0x3311DF8 Slot: 84
	protected virtual bool IsCoveredRankGuideAvailable() { }

	// RVA: 0x33201EC Offset: 0x33201EC VA: 0x33201EC
	public void HideSeasonSwitchNode() { }

	// RVA: 0x3310130 Offset: 0x3310130 VA: 0x3310130
	protected EGameModeRankItemDisplayState GetRankItemTargetDisplayState(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x33202E4 Offset: 0x33202E4 VA: 0x33202E4
	private void OnGameplayAffixTipsBtnClick() { }

	// RVA: 0x33206A0 Offset: 0x33206A0 VA: 0x33206A0
	private void ShowGameplayAffixDetailsContent(uint gameMode, uint matchMode) { }

	// RVA: 0x33204EC Offset: 0x33204EC VA: 0x33204EC
	private void ShowNewPlayerUnlockFeatureDetailPop(uint gameMode, uint matchMode) { }

	// RVA: 0x33209B0 Offset: 0x33209B0 VA: 0x33209B0
	private static bool IsGameplayAffixTipsBtnVisible(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x33203E8 Offset: 0x33203E8 VA: 0x33203E8
	public static bool IsNewPlayerUnlockFeatureTipsBtnVisible(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x3320AB4 Offset: 0x3320AB4 VA: 0x3320AB4
	private void RefreshTipsBtnByResID(ResourceID btnRes) { }

	// RVA: 0x331E840 Offset: 0x331E840 VA: 0x331E840
	private void TryCreateTipsBtn() { }

	// RVA: 0x33112B8 Offset: 0x33112B8 VA: 0x33112B8
	public void .ctor() { }

	// RVA: 0x3320CBC Offset: 0x3320CBC VA: 0x3320CBC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3320D14 Offset: 0x3320D14 VA: 0x3320D14
	private bool <InitSelectedState>b__43_0(MapModeData a) { }

	[CompilerGenerated]
	// RVA: 0x3320D60 Offset: 0x3320D60 VA: 0x3320D60
	private void <SetMapModeUI>b__54_0() { }

	[CompilerGenerated]
	// RVA: 0x3320E64 Offset: 0x3320E64 VA: 0x3320E64
	private void <OnModeBtnClick>b__69_0() { }

	[CompilerGenerated]
	// RVA: 0x3320F20 Offset: 0x3320F20 VA: 0x3320F20
	private void <RefreshBanMatchView>b__87_0() { }

	// RVA: 0x3320F24 Offset: 0x3320F24 VA: 0x3320F24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3320F2C Offset: 0x3320F2C VA: 0x3320F2C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
