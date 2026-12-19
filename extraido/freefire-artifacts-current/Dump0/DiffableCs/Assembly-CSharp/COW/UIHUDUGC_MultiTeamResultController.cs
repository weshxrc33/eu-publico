// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHUDUGC_MultiTeamResultController : UIHudMatchResultBaseController, IEasyList, IUIHUDBaseController // TypeDefIndex: 19626
{

	// Fields
	private UIHUDUGC_MultiTeamResultView m_View; // 0x498
	private UGCMultiTeamMatchResultHudRepItem m_ViewData; // 0x4A0
	private string m_EntityID; // 0x4A8
	private const int MAX_COL = 5;
	protected Dictionary<UIPanel, int> m_PanelDepth; // 0x4B0
	private UGCInternalHudRepItem m_UGCInternalHudRepItem; // 0x4B8
	private List<string> EntityList; // 0x4C0
	private bool arrangedByFaction; // 0x4C8
	private List<Player> PlayerList; // 0x4D0
	private List<object> rankDisplayList; // 0x4D8
	private string mainScoreTitle; // 0x4E0
	private List<object> mainScoreList; // 0x4E8
	private List<object> winMVPList; // 0x4F0
	private List<object> loseMVPList; // 0x4F8
	private Dictionary<int, List<object>> scoreDic; // 0x500
	private List<object> titleList; // 0x508
	public static bool showReport; // 0x0
	private bool _showReplay; // 0x510
	public static bool showLike; // 0x1
	public static bool showAddFriend; // 0x2
	private List<UIHUDUGC_MultiTeamResultTeamItemController> teamItemList; // 0x518

	// Methods

	// RVA: 0x2C83704 Offset: 0x2C83704 VA: 0x2C83704
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C837B0 Offset: 0x2C837B0 VA: 0x2C837B0 Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x2C83B1C Offset: 0x2C83B1C VA: 0x2C83B1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C840E8 Offset: 0x2C840E8 VA: 0x2C840E8 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2C84258 Offset: 0x2C84258 VA: 0x2C84258 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C84384 Offset: 0x2C84384 VA: 0x2C84384 Slot: 95
	protected override bool NeedCountDown() { }

	// RVA: 0x2C842D8 Offset: 0x2C842D8 VA: 0x2C842D8 Slot: 139
	public void DestroyEntity() { }

	// RVA: 0x2C843E4 Offset: 0x2C843E4 VA: 0x2C843E4 Slot: 138
	public void SetEntityID(string entityID) { }

	// RVA: 0x2C84E30 Offset: 0x2C84E30 VA: 0x2C84E30
	private void OnTeamRankChanged(List<object> obj) { }

	// RVA: 0x2C857B8 Offset: 0x2C857B8 VA: 0x2C857B8
	private void OnPlayerChanged(List<object> obj) { }

	// RVA: 0x2C85AE8 Offset: 0x2C85AE8 VA: 0x2C85AE8
	private void OnDepthChanged(int cur) { }

	// RVA: 0x2C85D84 Offset: 0x2C85D84 VA: 0x2C85D84
	private bool IsInThisTeamOrFaction(Player p, string entityId) { }

	// RVA: 0x2C85174 Offset: 0x2C85174 VA: 0x2C85174
	private void RefreshPlayerList() { }

	// RVA: 0x2C839D8 Offset: 0x2C839D8 VA: 0x2C839D8
	private void RefreshAllItem() { }

	// RVA: 0x2C85F80 Offset: 0x2C85F80 VA: 0x2C85F80
	private ulong GetAccountIDByName(string nick) { }

	// RVA: 0x2C87354 Offset: 0x2C87354 VA: 0x2C87354
	private void OnRank4DisplayChanged(List<object> obj) { }

	// RVA: 0x2C86ADC Offset: 0x2C86ADC VA: 0x2C86ADC
	private void UpdateRankDisplay() { }

	// RVA: 0x2C873CC Offset: 0x2C873CC VA: 0x2C873CC
	private void OnResultChanged(int obj) { }

	// RVA: 0x2C87510 Offset: 0x2C87510 VA: 0x2C87510
	private void OnTitle2Changed(string obj) { }

	// RVA: 0x2C8758C Offset: 0x2C8758C VA: 0x2C8758C
	private void OnTitle1Changed(string obj) { }

	// RVA: 0x2C87608 Offset: 0x2C87608 VA: 0x2C87608
	private void OnMainScoreTitleChanged(string obj) { }

	// RVA: 0x2C87680 Offset: 0x2C87680 VA: 0x2C87680
	private void OnMainScoreListChanged(List<object> obj) { }

	// RVA: 0x2C876F8 Offset: 0x2C876F8 VA: 0x2C876F8
	private void OnWinMVPChanged(List<object> obj) { }

	// RVA: 0x2C87774 Offset: 0x2C87774 VA: 0x2C87774
	private void OnLoseMVPChanged(List<object> obj) { }

	// RVA: 0x2C877F0 Offset: 0x2C877F0 VA: 0x2C877F0
	private void OnScore5Changed(List<object> obj) { }

	// RVA: 0x2C878A8 Offset: 0x2C878A8 VA: 0x2C878A8
	private void OnScore4Changed(List<object> obj) { }

	// RVA: 0x2C87960 Offset: 0x2C87960 VA: 0x2C87960
	private void OnScore3Changed(List<object> obj) { }

	// RVA: 0x2C87A18 Offset: 0x2C87A18 VA: 0x2C87A18
	private void OnScore2Changed(List<object> obj) { }

	// RVA: 0x2C87AD0 Offset: 0x2C87AD0 VA: 0x2C87AD0
	private void OnScore1Changed(List<object> obj) { }

	// RVA: 0x2C87B88 Offset: 0x2C87B88 VA: 0x2C87B88
	private void OnTitleListChanged(List<object> obj) { }

	// RVA: 0x2C8611C Offset: 0x2C8611C VA: 0x2C8611C
	private void UpdateTitleList() { }

	// RVA: 0x2C86578 Offset: 0x2C86578 VA: 0x2C86578
	private void UpdateMainScoreList() { }

	// RVA: 0x2C86F24 Offset: 0x2C86F24 VA: 0x2C86F24
	private void UpdatePlayerScore(int scoreIndex) { }

	// RVA: 0x2C86764 Offset: 0x2C86764 VA: 0x2C86764
	private void UpdateMVPList(bool isWin) { }

	// RVA: 0x2C87C00 Offset: 0x2C87C00 VA: 0x2C87C00
	private void OnShowShareChanged(bool obj) { }

	// RVA: 0x2C87D18 Offset: 0x2C87D18 VA: 0x2C87D18
	private void OnShowReportChanged(bool obj) { }

	// RVA: 0x2C86E40 Offset: 0x2C86E40 VA: 0x2C86E40
	private void UpdateShowReport(bool flag) { }

	// RVA: 0x2C87DC4 Offset: 0x2C87DC4 VA: 0x2C87DC4
	private void OnShowReplayChanged(bool obj) { }

	// RVA: 0x2C87E74 Offset: 0x2C87E74 VA: 0x2C87E74 Slot: 93
	protected override bool IsShowReplayBtn() { }

	// RVA: 0x2C87EF4 Offset: 0x2C87EF4 VA: 0x2C87EF4
	private void OnShowLobbyChanged(bool obj) { }

	// RVA: 0x2C87F7C Offset: 0x2C87F7C VA: 0x2C87F7C
	private void OnShowLikeChanged(bool obj) { }

	// RVA: 0x2C86C78 Offset: 0x2C86C78 VA: 0x2C86C78
	private void UpdateShowLike(bool flag) { }

	// RVA: 0x2C87270 Offset: 0x2C87270 VA: 0x2C87270
	private void UpdateMatchStats(MatchStats stats) { }

	// RVA: 0x2C88028 Offset: 0x2C88028 VA: 0x2C88028
	private void OnShowEcconomyChanged(bool obj) { }

	// RVA: 0x2C8808C Offset: 0x2C8808C VA: 0x2C8808C
	private void OnShowFriendChanged(bool obj) { }

	// RVA: 0x2C86D5C Offset: 0x2C86D5C VA: 0x2C86D5C
	private void UpdateShowAddFriend(bool flag) { }

	// RVA: 0x2C88138 Offset: 0x2C88138 VA: 0x2C88138
	private void OnShowGiftChanged(bool obj) { }

	// RVA: 0x2C881C0 Offset: 0x2C881C0 VA: 0x2C881C0
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2C88230 Offset: 0x2C88230 VA: 0x2C88230
	private void OnShowMapEvaluateChanged(bool cur) { }

	// RVA: 0x2C88324 Offset: 0x2C88324 VA: 0x2C88324 Slot: 136
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2C88510 Offset: 0x2C88510 VA: 0x2C88510 Slot: 137
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2C8861C Offset: 0x2C8861C VA: 0x2C8861C Slot: 108
	protected override void OnClickNextBtn() { }

	// RVA: 0x2C88ABC Offset: 0x2C88ABC VA: 0x2C88ABC Slot: 98
	protected override void AdjustCountDownLabelPos() { }

	// RVA: 0x2C88BF8 Offset: 0x2C88BF8 VA: 0x2C88BF8
	public void Update() { }

	// RVA: 0x2C88D98 Offset: 0x2C88D98 VA: 0x2C88D98
	public void .ctor() { }

	// RVA: 0x2C88E24 Offset: 0x2C88E24 VA: 0x2C88E24
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x2C88E2C Offset: 0x2C88E2C VA: 0x2C88E2C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C88E34 Offset: 0x2C88E34 VA: 0x2C88E34
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x2C88E3C Offset: 0x2C88E3C VA: 0x2C88E3C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2C88E44 Offset: 0x2C88E44 VA: 0x2C88E44
	public bool <>iFixBaseProxy_NeedCountDown() { }

	// RVA: 0x2C88E4C Offset: 0x2C88E4C VA: 0x2C88E4C
	public bool <>iFixBaseProxy_IsShowReplayBtn() { }

	// RVA: 0x2C88E54 Offset: 0x2C88E54 VA: 0x2C88E54
	public void <>iFixBaseProxy_OnClickNextBtn() { }

	// RVA: 0x2C88E5C Offset: 0x2C88E5C VA: 0x2C88E5C
	public void <>iFixBaseProxy_AdjustCountDownLabelPos() { }
}
