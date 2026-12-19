// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILadderMatchSeasonMiniInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17331
{

	// Fields
	private JAOINJHFCPM m_ChooseLadderMatchType; // 0xAC
	private UILadderMatchSeasonMiniInfoView m_View; // 0xB0
	private GameObject[] m_CSStarArray; // 0xB8
	private GameObject[] m_CSBlackStarArray; // 0xC0
	private Color32 m_LowPointColor; // 0xC8
	private Color32 m_HighPointColor; // 0xCC
	private bool m_hideToggleButton; // 0xD0
	private bool m_showToggle; // 0xD1
	private UIModelPeriodicLadderMatch m_ModelLadderPeriodic; // 0xD8
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xE0
	private UIModelLadderMatch m_ModelLadderBR; // 0xE8
	private UIModelHippoCrisisLadderMatch m_ModelHippoCrisis; // 0xF0
	private UIModelInventory m_ModelInventory; // 0xF8
	private UIModelMapOpeningInfo m_ModelOpeningInfo; // 0x100
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x108
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0x110
	private UIModelWeaponPower m_ModelWeaponPower; // 0x118
	private UICenterOnChild m_wrapCenter; // 0x120
	private int m_LastSelectedIndex; // 0x128
	private List<UILadderMatchSeasonInfoMissionItemController> m_MissionItems; // 0x130
	private List<UILadderMatchMissionDotController> m_MissionDotItems; // 0x138
	private uint m_AutoScrollDelayCallID; // 0x140
	private int m_ScrollMissionCount; // 0x144
	private int m_AllMissionCount; // 0x148
	private MapModeData m_SelectedMapModeData; // 0x150
	private bool m_NeedDot; // 0x158
	private const string AnimationName = "play";
	private RankCard m_SelectedRankCard; // 0x160
	private const string BRLADDERMATCHSEASONTIPS = "BRLADDERMATCHSEASONTIPS_";
	private const string CSLADDERMATCHSEASONTIPS = "CSLADDERMATCHSEASONTIPS_";
	private const string PERIODICLADDERMATCHSEASONTIPS = "PERIODICLADDERMATCHSEASONTIPS_";
	private string m_RankCardContent; // 0x168
	private string m_RankCardTitle; // 0x170
	private EShareLadderIconType m_ShareLadderIconType; // 0x178
	public UINewDownloadInfoController m_Downloader; // 0x180
	private List<Item> m_RankCardTipItemList; // 0x188
	private string m_ProtectPointsTipStr; // 0x190
	private UIProtectionPointCircleController m_ProtectionPointCircleController; // 0x198
	private UIBRRankIconController m_BRRankIconController; // 0x1A0
	private UICSRankIconController m_CSRankIconController; // 0x1A8
	private UIHippoCrisisRankIconController m_HippoCrisisRankIconController; // 0x1B0
	private UIBRRankIconController m_NextBRRankIconCtrl; // 0x1B8
	private UICSRankIconController m_NextCSRankIconCtrl; // 0x1C0
	private UIHippoCrisisRankIconController m_NextHippoCrisisRankIconController; // 0x1C8
	private int m_CSPeakRankScore; // 0x1D0
	private int m_BRPeakRankScore; // 0x1D4
	private UILeaderBoardTitleIconController m_TitleIconCtrl; // 0x1D8
	private GameObject m_NormalFlagUIFX; // 0x1E0
	private GameObject m_HippoCrisisFlagUIFX; // 0x1E8
	private ResourceID m_NormalFlagUIFXRes; // 0x1F0
	private ResourceID m_HippoCrisisFlagUIFXRes; // 0x1F4
	private List<UIHippoCrisisGameInfoItemController> m_HCGameInfoCtrlList; // 0x1F8
	private List<UILadderMatchSeasonMiniInfoController.HCGameInfo> m_HCGameInfoList; // 0x200
	private string m_ToggleRankKey; // 0x208
	private UICountDownController m_CountDownCtrl; // 0x210

	// Properties
	public EShareLadderIconType ShareLadderIconType { get; }

	// Methods

	// RVA: 0x21D8F44 Offset: 0x21D8F44 VA: 0x21D8F44
	public EShareLadderIconType get_ShareLadderIconType() { }

	// RVA: 0x21D8FA4 Offset: 0x21D8FA4 VA: 0x21D8FA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x21D9050 Offset: 0x21D9050 VA: 0x21D9050 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21D9E2C Offset: 0x21D9E2C VA: 0x21D9E2C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x21D9F34 Offset: 0x21D9F34 VA: 0x21D9F34
	private void OnTweenFinish() { }

	// RVA: 0x21DA00C Offset: 0x21DA00C VA: 0x21DA00C
	public void SetViewData(JAOINJHFCPM ladderMatchType) { }

	// RVA: 0x21DBA38 Offset: 0x21DBA38 VA: 0x21DBA38
	private void RefreshCrossMatchModeView() { }

	// RVA: 0x21DBC74 Offset: 0x21DBC74 VA: 0x21DBC74
	public void ShowLadderRankGuide() { }

	// RVA: 0x21DBE78 Offset: 0x21DBE78 VA: 0x21DBE78
	private void ShowLadderStartGameGuide() { }

	// RVA: 0x21DC004 Offset: 0x21DC004 VA: 0x21DC004
	private void SetWeaponPowerIconVisible(bool isVisible) { }

	// RVA: 0x21DB46C Offset: 0x21DB46C VA: 0x21DB46C
	private void UpdateWeaponPowerIconController() { }

	// RVA: 0x21DC138 Offset: 0x21DC138 VA: 0x21DC138
	private void RefreshCSData(object[] data) { }

	// RVA: 0x21DC738 Offset: 0x21DC738 VA: 0x21DC738
	private void RefreshProtectPointIcon(uint rank, uint protectPoint, uint gamemode) { }

	// RVA: 0x21DC44C Offset: 0x21DC44C VA: 0x21DC44C
	private void RefreshCSRankIconView(CSLadderRankInfo rankInfo) { }

	// RVA: 0x21DD87C Offset: 0x21DD87C VA: 0x21DD87C
	private void TryRefreshCSCrossModeView() { }

	// RVA: 0x21DC8F4 Offset: 0x21DC8F4 VA: 0x21DC8F4
	private void RefreshCSAboveHeroicRank(CSLadderRankInfo userRankInfo) { }

	// RVA: 0x21DC960 Offset: 0x21DC960 VA: 0x21DC960
	private void RefreshCSUnderHeroicRank(CSLadderRankInfo userRankInfo, CSRankData ldata) { }

	// RVA: 0x21DD9B0 Offset: 0x21DD9B0 VA: 0x21DD9B0
	private void RefreshMaxRankTxt(CSLadderRankInfo userRankInfo) { }

	// RVA: 0x21DD05C Offset: 0x21DD05C VA: 0x21DD05C
	private void RefreshCSTopTips(bool isSeasonClosed, uint rankStage, CSLadderRankInfo userRankInfo) { }

	[IDTag(1)]
	// RVA: 0x21DDBC0 Offset: 0x21DDBC0 VA: 0x21DDBC0
	private void RefreshPeriodicData() { }

	[IDTag(0)]
	// RVA: 0x21DDC24 Offset: 0x21DDC24 VA: 0x21DDC24
	private void RefreshPeriodicData(bool refreshTable) { }

	// RVA: 0x21DB34C Offset: 0x21DB34C VA: 0x21DB34C
	private void HidePeriodicDownloader() { }

	// RVA: 0x21DE524 Offset: 0x21DE524 VA: 0x21DE524
	private void RefreshPeriodicTipsTop(bool isSeasonClosed, CSPlayerPeriodicRankingInfoRes userRankInfo) { }

	// RVA: 0x21DE0D4 Offset: 0x21DE0D4 VA: 0x21DE0D4
	private void RefreshPeriodicUnderHeroicRank(CSPlayerPeriodicRankingInfoRes userRankInfo, PeriodicRankData ldata) { }

	// RVA: 0x21DE8C0 Offset: 0x21DE8C0 VA: 0x21DE8C0
	private void RefreshBRData(bool playAni = true) { }

	// RVA: 0x21DEA08 Offset: 0x21DEA08 VA: 0x21DEA08
	private void RefreshBRSeasonOpeningView(bool isReachPeakRank, LadderLevelData curLadderData) { }

	// RVA: 0x21DEAD4 Offset: 0x21DEAD4 VA: 0x21DEAD4
	private void RefreshBRSeasonClosedView(bool isReachPeakRank, LadderLevelData curLadderData) { }

	// RVA: 0x21DEC78 Offset: 0x21DEC78 VA: 0x21DEC78
	private void RefreshBRTopTips(bool isSeasonClosed, bool isReachPeakRank, LadderLevelData curLadderData) { }

	// RVA: 0x21DF2A4 Offset: 0x21DF2A4 VA: 0x21DF2A4
	private void RefreshBRSeasonOpeningRankIconView(bool isReachPeakRank, LadderLevelData curLadderData) { }

	// RVA: 0x21DF908 Offset: 0x21DF908 VA: 0x21DF908
	private void SetCurBRRankIconView() { }

	// RVA: 0x21DFB8C Offset: 0x21DFB8C VA: 0x21DFB8C
	private void TryRefreshBRCrossModeView() { }

	// RVA: 0x21DF474 Offset: 0x21DF474 VA: 0x21DF474
	private void RefreshBRSeasonOpeningScoreAndStarView(bool isReachPeakRank, LadderLevelData curLadderData) { }

	// RVA: 0x21DFDA4 Offset: 0x21DFDA4 VA: 0x21DFDA4
	private void RefreshHippoCrisisData(bool playAni = true) { }

	// RVA: 0x21DFEB4 Offset: 0x21DFEB4 VA: 0x21DFEB4
	private void RefreshHippoCrisisRankInfo(CSPlayerHippoRankingInfoRes hcRankInfo) { }

	// RVA: 0x21E016C Offset: 0x21E016C VA: 0x21E016C
	private void RefreshHippoCrisisScoreView(CSPlayerHippoRankingInfoRes hcRankInfo) { }

	// RVA: 0x21E0E00 Offset: 0x21E0E00 VA: 0x21E0E00
	private void RefreshHippoCrisisTopTips(bool isSeasonClosed) { }

	// RVA: 0x21E04D0 Offset: 0x21E04D0 VA: 0x21E04D0
	private void RefreshHippoCrisisGameInfoView() { }

	// RVA: 0x21DFCC0 Offset: 0x21DFCC0 VA: 0x21DFCC0
	private void ResetScoreView() { }

	// RVA: 0x21DDACC Offset: 0x21DDACC VA: 0x21DDACC
	private void ResetTipRootState() { }

	// RVA: 0x21DADA4 Offset: 0x21DADA4 VA: 0x21DADA4
	private void SetFlagBG() { }

	// RVA: 0x21DB1C8 Offset: 0x21DB1C8 VA: 0x21DB1C8
	private void SetScoreIcon() { }

	// RVA: 0x21D8018 Offset: 0x21D8018 VA: 0x21D8018
	public void RefreshSeasonOpeningDailyMissionData() { }

	// RVA: 0x21D8738 Offset: 0x21D8738 VA: 0x21D8738
	public void RefreshCSSeasonOpeningDailyMissionData() { }

	// RVA: 0x21E11BC Offset: 0x21E11BC VA: 0x21E11BC
	private void RefreshDailyMissionAllFinished() { }

	// RVA: 0x21E159C Offset: 0x21E159C VA: 0x21E159C
	private void GenerateMissionItems() { }

	// RVA: 0x21E1B58 Offset: 0x21E1B58 VA: 0x21E1B58
	private void SetAutoScrollMission() { }

	// RVA: 0x21DCDB0 Offset: 0x21DCDB0 VA: 0x21DCDB0
	private void RefreshSeasonClosedDailyMissionData() { }

	// RVA: 0x21E1DF4 Offset: 0x21E1DF4 VA: 0x21E1DF4
	private void OnAutoScrollMissionItem() { }

	// RVA: 0x21E1F3C Offset: 0x21E1F3C VA: 0x21E1F3C
	private void GetCenterItem(GameObject centerGo) { }

	// RVA: 0x21DCE24 Offset: 0x21DCE24 VA: 0x21DCE24
	private void RefreshStartBtnView(bool isSeasonClosed) { }

	// RVA: 0x21DA24C Offset: 0x21DA24C VA: 0x21DA24C
	public void RefreshRankCardState() { }

	// RVA: 0x21E21E4 Offset: 0x21E21E4 VA: 0x21E21E4
	private void SetRankCardContent() { }

	// RVA: 0x21E2AB0 Offset: 0x21E2AB0 VA: 0x21E2AB0
	private void OnRankCardSelectedChange(int reSelectCardId) { }

	// RVA: 0x21E2D38 Offset: 0x21E2D38 VA: 0x21E2D38
	private void OnRankCardTipsButtonClick() { }

	// RVA: 0x21E3000 Offset: 0x21E3000 VA: 0x21E3000
	private void OnQuickStartBtn() { }

	// RVA: 0x21DE5F0 Offset: 0x21DE5F0 VA: 0x21DE5F0
	public void UpdatePeriodicDownloaderInfo() { }

	// RVA: 0x21E39A0 Offset: 0x21E39A0 VA: 0x21E39A0
	public void UpdateRoomMapItemDownloadStatus(List<ResourceID> needDownloadRes, MapModeData mapModeData) { }

	// RVA: 0x21E3D34 Offset: 0x21E3D34 VA: 0x21E3D34
	private void OnShareBtnClick() { }

	// RVA: 0x21E3DF4 Offset: 0x21E3DF4 VA: 0x21E3DF4
	private void OnBtnClickRankMasterRuleBtnClick() { }

	// RVA: 0x21E4444 Offset: 0x21E4444 VA: 0x21E4444
	private void OnBtnClickProtectTip() { }

	// RVA: 0x21E4570 Offset: 0x21E4570 VA: 0x21E4570
	private void OnCrossMatchModeBtnClick() { }

	// RVA: 0x21E49F0 Offset: 0x21E49F0 VA: 0x21E49F0
	private void OnBtnClickCSPoint() { }

	// RVA: 0x21E4AC4 Offset: 0x21E4AC4 VA: 0x21E4AC4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x21E4E2C Offset: 0x21E4E2C VA: 0x21E4E2C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x21E5118 Offset: 0x21E5118 VA: 0x21E5118
	public void RefreshCurPage() { }

	// RVA: 0x21E20D8 Offset: 0x21E20D8 VA: 0x21E20D8
	public void RefreshToggleAndStartBtnView(bool hideToggleButton) { }

	// RVA: 0x21E5248 Offset: 0x21E5248 VA: 0x21E5248
	public void RefreshToggleRankGroup() { }

	// RVA: 0x21DCF80 Offset: 0x21DCF80 VA: 0x21DCF80
	private void RefreshToggleView(bool isSeasonClosed) { }

	// RVA: 0x21E5330 Offset: 0x21E5330 VA: 0x21E5330
	private void OnToggleRankClick() { }

	// RVA: 0x21E544C Offset: 0x21E544C VA: 0x21E544C
	public void RefreshToggleRank() { }

	// RVA: 0x21DD65C Offset: 0x21DD65C VA: 0x21DD65C
	public void DelayRefreshTableUI() { }

	// RVA: 0x21E5528 Offset: 0x21E5528 VA: 0x21E5528 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21E5B00 Offset: 0x21E5B00 VA: 0x21E5B00 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21E5C4C Offset: 0x21E5C4C VA: 0x21E5C4C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x21E5E8C Offset: 0x21E5E8C VA: 0x21E5E8C
	private void <OnUIInit>b__59_0() { }

	[CompilerGenerated]
	// RVA: 0x21E5EB8 Offset: 0x21E5EB8 VA: 0x21E5EB8
	private void <ShowLadderRankGuide>b__64_0() { }

	[CompilerGenerated]
	// RVA: 0x21E5EBC Offset: 0x21E5EBC VA: 0x21E5EBC
	private void <RefreshDailyMissionAllFinished>b__100_0() { }

	// RVA: 0x21E5EF4 Offset: 0x21E5EF4 VA: 0x21E5EF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21E5EFC Offset: 0x21E5EFC VA: 0x21E5EFC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x21E5F04 Offset: 0x21E5F04 VA: 0x21E5F04
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x21E5F0C Offset: 0x21E5F0C VA: 0x21E5F0C
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HCGameInfo // TypeDefIndex: 17329
{

	// Fields
	public string Title; // 0x10
	public string Value; // 0x18

	// Methods

	// RVA: 0x21E5F14 Offset: 0x21E5F14 VA: 0x21E5F14
	public void .ctor(string title, string value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass113_0 // TypeDefIndex: 17330
{

	// Fields
	public UILadderMatchSeasonMiniInfoController <>4__this; // 0x10
	public MapModeData mapModeData; // 0x18
	public List<ResourceID> needDownloadRes; // 0x20

	// Methods

	// RVA: 0x21E5F64 Offset: 0x21E5F64 VA: 0x21E5F64
	public void .ctor() { }

	// RVA: 0x21E5F6C Offset: 0x21E5F6C VA: 0x21E5F6C
	internal void <UpdateRoomMapItemDownloadStatus>b__0() { }
}
