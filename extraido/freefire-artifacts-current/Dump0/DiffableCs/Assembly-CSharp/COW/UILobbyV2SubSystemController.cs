// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2SubSystemController : UIBaseController, ITipsDelegate // TypeDefIndex: 17583
{

	// Fields
	private UILobbyV2SubSystemView m_View; // 0xB0
	private UIModelUser m_ModelUser; // 0xB8
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0xC0
	private UIModelLadderMatch m_ModelLadderMatch; // 0xC8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xD0
	private UIModelPeriodicLadderMatch m_ModelPeriodicLadderMatch; // 0xD8
	private UIModelSeasonYear m_ModelSeasonYear; // 0xE0
	private UIModelLiveTv m_ModelLiveTv; // 0xE8
	private UIModelQRCode m_ModelQRCode; // 0xF0
	private UITipsNormalController m_LadderTipsCtrl; // 0xF8
	private UITipsNormalController m_LeaderBoardTipsCtrl; // 0x100
	private UITipsNormalController m_SurveyTipsCtrl; // 0x108
	private UITipsNormalController m_MileStoneTipsCtrl; // 0x110
	private UITipsNormalController m_AchievementCtrl; // 0x118
	private UITipsNormalController m_OnlineMatchTipCtrl; // 0x120
	private UITipsNormalController m_SeasonYearTipsCtrl; // 0x128
	private UITipsNormalController m_SeasonReplayTipsCtrl; // 0x130
	private UICommonGuideController m_CommonGuideCtrl; // 0x138
	private UIModelLobbyAds.AdInfo m_SurveyAnnouncementData; // 0x140
	private UILockController m_LadderMatchLockCtrl; // 0x148
	private UILockController m_LeadBoardLockCtrl; // 0x150
	private UILockController m_AchievementLockCtrl; // 0x158
	private UILockController m_AntiHackCenterLockCtrl; // 0x160
	private UILockController m_EsportsLockCtrl; // 0x168
	private UILockController m_ClanLockCtrl; // 0x170
	private UITipsNormalController m_AntiHackCenterTipCtrl; // 0x178
	private List<int> m_TipsTypeList; // 0x180

	// Properties
	public UIWidget LadderMatchGuildWidget { get; }

	// Methods

	// RVA: 0x235EA88 Offset: 0x235EA88 VA: 0x235EA88
	public UIWidget get_LadderMatchGuildWidget() { }

	// RVA: 0x235EAF0 Offset: 0x235EAF0 VA: 0x235EAF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x235EB9C Offset: 0x235EB9C VA: 0x235EB9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x235F7A0 Offset: 0x235F7A0 VA: 0x235F7A0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x235F804 Offset: 0x235F804 VA: 0x235F804 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x235F9C4 Offset: 0x235F9C4 VA: 0x235F9C4 Slot: 39
	public override void Show() { }

	// RVA: 0x235F684 Offset: 0x235F684 VA: 0x235F684
	private void RefreshEntranceGroup() { }

	// RVA: 0x235FA40 Offset: 0x235FA40 VA: 0x235FA40
	private void UpdateLevelEntrance(LevelEntranceDataManager.EntranceIdType entranceType) { }

	// RVA: 0x236101C Offset: 0x236101C VA: 0x236101C
	private void RefreshAntiHackRedPoint() { }

	// RVA: 0x2361518 Offset: 0x2361518 VA: 0x2361518
	private void RefreshSeasonReplayRedPoint() { }

	// RVA: 0x23605AC Offset: 0x23605AC VA: 0x23605AC
	public void UpdateSurveyView() { }

	// RVA: 0x2360758 Offset: 0x2360758 VA: 0x2360758
	private void RefreshSurveyTips() { }

	// RVA: 0x2360A44 Offset: 0x2360A44 VA: 0x2360A44
	private void RefreshAllLadderMatchTips() { }

	// RVA: 0x2360C0C Offset: 0x2360C0C VA: 0x2360C0C
	private void RefreshAchievementTips(string content) { }

	// RVA: 0x2361760 Offset: 0x2361760 VA: 0x2361760
	private void RefreshLadderMatchTips() { }

	// RVA: 0x2361234 Offset: 0x2361234 VA: 0x2361234
	private void RefreshLeaderBoardTips() { }

	// RVA: 0x235F4D4 Offset: 0x235F4D4 VA: 0x235F4D4
	private void TryInitTips() { }

	// RVA: 0x2361DAC Offset: 0x2361DAC VA: 0x2361DAC
	private void RefreshOnlineMatchBtnTip() { }

	// RVA: 0x2360AB4 Offset: 0x2360AB4 VA: 0x2360AB4
	private void RefreshLiveTvTips() { }

	// RVA: 0x236225C Offset: 0x236225C VA: 0x236225C Slot: 56
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x2361A58 Offset: 0x2361A58 VA: 0x2361A58
	private void RefreshSeasonYearRedPoint() { }

	// RVA: 0x236276C Offset: 0x236276C VA: 0x236276C
	private void OnClose() { }

	// RVA: 0x23627E0 Offset: 0x23627E0 VA: 0x23627E0
	private void OnLadderMatchBtnClick() { }

	// RVA: 0x23631BC Offset: 0x23631BC VA: 0x23631BC
	private void OnLeadBoardBtnClick() { }

	// RVA: 0x2363470 Offset: 0x2363470 VA: 0x2363470
	private void OnAchievementBtnClick() { }

	// RVA: 0x236355C Offset: 0x236355C VA: 0x236355C
	private void OnAntiHackCenterBtnClick() { }

	// RVA: 0x2363648 Offset: 0x2363648 VA: 0x2363648
	private void OnEsportsBtnClick() { }

	// RVA: 0x2363710 Offset: 0x2363710 VA: 0x2363710
	private void OnSurveyBtnClick() { }

	// RVA: 0x236391C Offset: 0x236391C VA: 0x236391C
	private void OnOnlineMatchBtnClick() { }

	// RVA: 0x2363A84 Offset: 0x2363A84 VA: 0x2363A84
	private void OnClickClanBtn() { }

	// RVA: 0x2363BE8 Offset: 0x2363BE8 VA: 0x2363BE8
	private void OnQRCodeScanBtnClick() { }

	// RVA: 0x2360414 Offset: 0x2360414 VA: 0x2360414
	private void UpdateTrainMapsView() { }

	// RVA: 0x2363D0C Offset: 0x2363D0C VA: 0x2363D0C
	private void OnTrainMapsBtnClick() { }

	// RVA: 0x23606C8 Offset: 0x23606C8 VA: 0x23606C8
	private void UpdateCustomerServiceView() { }

	// RVA: 0x2363F24 Offset: 0x2363F24 VA: 0x2363F24
	private bool ShouldShowCustomService() { }

	// RVA: 0x2364048 Offset: 0x2364048 VA: 0x2364048
	private void OnCustomerServiceBtnClick() { }

	// RVA: 0x2364100 Offset: 0x2364100 VA: 0x2364100 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x23630C4 Offset: 0x23630C4 VA: 0x23630C4
	private void OnBtnClickLog(string log) { }

	// RVA: 0x2364200 Offset: 0x2364200 VA: 0x2364200
	public void .ctor() { }

	// RVA: 0x2364604 Offset: 0x2364604 VA: 0x2364604
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x236460C Offset: 0x236460C VA: 0x236460C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2364614 Offset: 0x2364614 VA: 0x2364614
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x236461C Offset: 0x236461C VA: 0x236461C
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x2364624 Offset: 0x2364624 VA: 0x2364624
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
