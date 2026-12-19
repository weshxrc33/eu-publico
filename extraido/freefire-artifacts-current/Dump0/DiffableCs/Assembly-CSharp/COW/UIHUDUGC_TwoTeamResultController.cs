// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHUDUGC_TwoTeamResultController : UIHudUGCTeamBattleMatchResultController, IUIHUDBaseController // TypeDefIndex: 19694
{

	// Fields
	private UGCTwoTeamMatchResultHudRepItem m_ViewData; // 0x510
	private string m_EntityID; // 0x518
	protected Dictionary<UIPanel, int> m_PanelDepth; // 0x520
	private UGCInternalHudRepItem m_UGCInternalHudRepItem; // 0x528
	private bool m_MatchEnd; // 0x530
	private bool needRefreshPlayerList; // 0x531
	private uint rightTeamIndex; // 0x534
	private string rightFactionID; // 0x538
	private uint leftTeamIndex; // 0x540
	private string leftFactionID; // 0x548
	private List<Player> playerList; // 0x550
	private List<object> winMVPList; // 0x558
	private List<object> loseMVPList; // 0x560
	private List<object> score3List; // 0x568
	private List<object> score2List; // 0x570
	private List<object> score1List; // 0x578
	public static bool SHOW_REPORT; // 0x0
	private bool _showReplay; // 0x580
	public static bool SHOW_LIKE; // 0x1
	public static bool SHOW_ADD_FRIEND; // 0x2

	// Methods

	// RVA: 0x2CF0374 Offset: 0x2CF0374 VA: 0x2CF0374
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CF0420 Offset: 0x2CF0420 VA: 0x2CF0420 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CF0820 Offset: 0x2CF0820 VA: 0x2CF0820 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2CF08A0 Offset: 0x2CF08A0 VA: 0x2CF08A0 Slot: 146
	public void DestroyEntity() { }

	// RVA: 0x2CF094C Offset: 0x2CF094C VA: 0x2CF094C Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x2CF0C78 Offset: 0x2CF0C78 VA: 0x2CF0C78 Slot: 145
	public void SetEntityID(string entityID) { }

	// RVA: 0x2CF1634 Offset: 0x2CF1634 VA: 0x2CF1634
	private void OnDepthChanged(int cur) { }

	// RVA: 0x2CF18D0 Offset: 0x2CF18D0 VA: 0x2CF18D0
	private void OnResultChanged(int obj) { }

	// RVA: 0x2CF1A74 Offset: 0x2CF1A74 VA: 0x2CF1A74 Slot: 136
	protected override bool UseLongTeamList() { }

	// RVA: 0x2CF1AD4 Offset: 0x2CF1AD4 VA: 0x2CF1AD4 Slot: 129
	protected override void OnUpdate(float delta) { }

	// RVA: 0x2CF22D0 Offset: 0x2CF22D0 VA: 0x2CF22D0
	private void OnRightTeamChanged(string obj) { }

	// RVA: 0x2CF243C Offset: 0x2CF243C VA: 0x2CF243C
	private void OnLeftTeamChanged(string obj) { }

	// RVA: 0x2CF25A8 Offset: 0x2CF25A8 VA: 0x2CF25A8
	private void OnPlayerChanged(List<object> obj) { }

	// RVA: 0x2CF28E4 Offset: 0x2CF28E4 VA: 0x2CF28E4
	private bool IsOnLeftSide(Player p) { }

	// RVA: 0x2CF1B68 Offset: 0x2CF1B68 VA: 0x2CF1B68
	private void RefreshPlayerList() { }

	// RVA: 0x2CF3530 Offset: 0x2CF3530 VA: 0x2CF3530
	private void OnWinMVPChanged(List<object> obj) { }

	// RVA: 0x2CF3760 Offset: 0x2CF3760 VA: 0x2CF3760
	private void OnLoseMVPChanged(List<object> obj) { }

	// RVA: 0x2CF322C Offset: 0x2CF322C VA: 0x2CF322C
	private bool IsMVP(HMGPJFPFGNN playerID, out bool isWin) { }

	// RVA: 0x2CF3990 Offset: 0x2CF3990 VA: 0x2CF3990
	private void OnScore3Changed(List<object> obj) { }

	// RVA: 0x2CF3A0C Offset: 0x2CF3A0C VA: 0x2CF3A0C
	private void OnScore2Changed(List<object> obj) { }

	// RVA: 0x2CF3A88 Offset: 0x2CF3A88 VA: 0x2CF3A88
	private void OnScore1Changed(List<object> obj) { }

	// RVA: 0x2CF3B04 Offset: 0x2CF3B04 VA: 0x2CF3B04
	private void OnTitleListChanged(List<object> obj) { }

	// RVA: 0x2CF3E74 Offset: 0x2CF3E74 VA: 0x2CF3E74
	private void OnRightTeamScoreChanged(string obj) { }

	// RVA: 0x2CF3EF0 Offset: 0x2CF3EF0 VA: 0x2CF3EF0
	private void OnLeftTeamScoreChanged(string obj) { }

	// RVA: 0x2CF3F6C Offset: 0x2CF3F6C VA: 0x2CF3F6C
	private void OnRightTeamNameChanged(string obj) { }

	// RVA: 0x2CF3FE8 Offset: 0x2CF3FE8 VA: 0x2CF3FE8
	private void OnLeftTeamNameChanged(string obj) { }

	// RVA: 0x2CF4064 Offset: 0x2CF4064 VA: 0x2CF4064
	private void OnShowShareChanged(bool obj) { }

	// RVA: 0x2CF417C Offset: 0x2CF417C VA: 0x2CF417C
	private void OnShowReportChanged(bool obj) { }

	// RVA: 0x2CF4210 Offset: 0x2CF4210 VA: 0x2CF4210
	private void OnShowReplayChanged(bool obj) { }

	// RVA: 0x2CF42C0 Offset: 0x2CF42C0 VA: 0x2CF42C0 Slot: 93
	protected override bool IsShowReplayBtn() { }

	// RVA: 0x2CF4340 Offset: 0x2CF4340 VA: 0x2CF4340
	private void OnShowLobbyChanged(bool obj) { }

	// RVA: 0x2CF43C8 Offset: 0x2CF43C8 VA: 0x2CF43C8
	private void OnShowLikeChanged(bool obj) { }

	// RVA: 0x2CF445C Offset: 0x2CF445C VA: 0x2CF445C
	private void OnShowEcconomyChanged(bool obj) { }

	// RVA: 0x2CF44C0 Offset: 0x2CF44C0 VA: 0x2CF44C0
	private void OnShowFriendChanged(bool obj) { }

	// RVA: 0x2CF4554 Offset: 0x2CF4554 VA: 0x2CF4554
	private void OnShowGiftChanged(bool obj) { }

	// RVA: 0x2CF45E8 Offset: 0x2CF45E8 VA: 0x2CF45E8
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2CF4658 Offset: 0x2CF4658 VA: 0x2CF4658 Slot: 126
	protected override void OnShowDetailUI(bool show) { }

	// RVA: 0x2CF4738 Offset: 0x2CF4738 VA: 0x2CF4738
	private void OnShowMapEvaluateChanged(bool cur) { }

	// RVA: 0x2CF482C Offset: 0x2CF482C VA: 0x2CF482C Slot: 108
	protected override void OnClickNextBtn() { }

	// RVA: 0x2CF4CCC Offset: 0x2CF4CCC VA: 0x2CF4CCC Slot: 116
	protected override void RefreshBtnState() { }

	// RVA: 0x2CF4DE0 Offset: 0x2CF4DE0 VA: 0x2CF4DE0 Slot: 95
	protected override bool NeedCountDown() { }

	// RVA: 0x2CF4E40 Offset: 0x2CF4E40 VA: 0x2CF4E40
	public void .ctor() { }

	// RVA: 0x2CF4EBC Offset: 0x2CF4EBC VA: 0x2CF4EBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2CF4EC4 Offset: 0x2CF4EC4 VA: 0x2CF4EC4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2CF4ECC Offset: 0x2CF4ECC VA: 0x2CF4ECC
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x2CF4ED4 Offset: 0x2CF4ED4 VA: 0x2CF4ED4
	public bool <>iFixBaseProxy_UseLongTeamList() { }

	// RVA: 0x2CF4EDC Offset: 0x2CF4EDC VA: 0x2CF4EDC
	public void <>iFixBaseProxy_OnUpdate(float P0) { }

	// RVA: 0x2CF4EE4 Offset: 0x2CF4EE4 VA: 0x2CF4EE4
	public bool <>iFixBaseProxy_IsShowReplayBtn() { }

	// RVA: 0x2CF4EEC Offset: 0x2CF4EEC VA: 0x2CF4EEC
	public void <>iFixBaseProxy_OnShowDetailUI(bool P0) { }

	// RVA: 0x2CF4EF4 Offset: 0x2CF4EF4 VA: 0x2CF4EF4
	public void <>iFixBaseProxy_OnClickNextBtn() { }

	// RVA: 0x2CF4EFC Offset: 0x2CF4EFC VA: 0x2CF4EFC
	public void <>iFixBaseProxy_RefreshBtnState() { }

	// RVA: 0x2CF4F04 Offset: 0x2CF4F04 VA: 0x2CF4F04
	public bool <>iFixBaseProxy_NeedCountDown() { }
}
