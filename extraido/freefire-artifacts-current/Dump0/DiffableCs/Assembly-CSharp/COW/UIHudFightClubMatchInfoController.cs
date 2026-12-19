// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudFightClubMatchInfoController : UIBaseController // TypeDefIndex: 16291
{

	// Fields
	private UIHudFightClubMatchInfoView m_View; // 0xB0
	private int mSeconds; // 0xB8
	private StringBuilder m_Timer; // 0xC0
	private uint min; // 0xC8
	private uint sec; // 0xCC
	private List<UIHudCSPlayerStateInfoView> m_MyTeamViews; // 0xD0
	private List<UIHudCSPlayerStateInfoView> m_OppoTeamViews; // 0xD8
	private List<HMGPJFPFGNN> m_ReplayLocalTeamPlayerIDs; // 0xE0
	private List<HMGPJFPFGNN> m_ReplayOppoTeamPlayerIDs; // 0xE8
	private HAGOLHAANIE mGame; // 0xF0
	private uint m_TutorialLeadboardDelayCall; // 0xF8
	private UIModelMatch m_ModelMatch; // 0x100
	private int m_TeamCount; // 0x108
	private bool m_IsLobbyLWObserveMode; // 0x10C
	private HMGPJFPFGNN m_LobbyLWObserveLeftPlayerID; // 0x110
	private HMGPJFPFGNN m_LobbyLWObserveRightPlayerID; // 0x128
	private int m_LobbyLWObservePhaseEndTime; // 0x140
	private int m_LobbyLWObserveWinGoal; // 0x144
	private List<int> m_states; // 0x148

	// Methods

	// RVA: 0x1D04A30 Offset: 0x1D04A30 VA: 0x1D04A30
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D04AD4 Offset: 0x1D04AD4 VA: 0x1D04AD4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D05394 Offset: 0x1D05394 VA: 0x1D05394 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D0588C Offset: 0x1D0588C VA: 0x1D0588C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1D05A24 Offset: 0x1D05A24 VA: 0x1D05A24
	public void SetLobbyLWObservePlayers(uint leftPlayerID, uint rightPlayerID, uint currentPhase, byte maxRound) { }

	// RVA: 0x1D05B64 Offset: 0x1D05B64 VA: 0x1D05B64
	private void OnBtnLeaderboardClick() { }

	// RVA: 0x1D05910 Offset: 0x1D05910 VA: 0x1D05910
	private void SetUIData() { }

	// RVA: 0x1D06C38 Offset: 0x1D06C38 VA: 0x1D06C38
	private void RefreshTeamStatesUI(HMGPJFPFGNN pId) { }

	// RVA: 0x1D061D8 Offset: 0x1D061D8 VA: 0x1D061D8
	private bool TryGetReplayTeamPlayerIDs(out List<HMGPJFPFGNN> localTeamPlayerIDs, out List<HMGPJFPFGNN> oppoTeamPlayerIDs) { }

	// RVA: 0x1D06DAC Offset: 0x1D06DAC VA: 0x1D06DAC
	private void AddReplayTeamPlayerIDs(List<HMGPJFPFGNN> playerIDs, int replayTeamId) { }

	// RVA: 0x1D06F48 Offset: 0x1D06F48 VA: 0x1D06F48
	private void AddReplayTeamPlayerID(HMGPJFPFGNN playerID, int replayTeamId) { }

	// RVA: 0x1D064F8 Offset: 0x1D064F8 VA: 0x1D064F8
	private void SetTeamStatesUI(List<HMGPJFPFGNN> pids, List<UIHudCSPlayerStateInfoView> views, bool ascending = true) { }

	// RVA: 0x1D07170 Offset: 0x1D07170 VA: 0x1D07170
	private void Update() { }

	// RVA: 0x1D07588 Offset: 0x1D07588 VA: 0x1D07588
	private void UpdateTime(int seconds) { }

	// RVA: 0x1D07788 Offset: 0x1D07788 VA: 0x1D07788
	private void OnPlayerHPChanged(GEvent data) { }

	// RVA: 0x1D07890 Offset: 0x1D07890 VA: 0x1D07890
	private void OnPlayerStateChanged(uint playerID) { }

	// RVA: 0x1D07968 Offset: 0x1D07968 VA: 0x1D07968
	private void OnPlayerQuit(uint playerID) { }

	// RVA: 0x1D07A40 Offset: 0x1D07A40 VA: 0x1D07A40
	private void OnScoreChanged(uint playerId, int score) { }

	// RVA: 0x1D08134 Offset: 0x1D08134 VA: 0x1D08134
	private bool IsTeamOnLeft(HMGPJFPFGNN pId) { }

	// RVA: 0x1D08344 Offset: 0x1D08344 VA: 0x1D08344
	private void OnNewPhaseEnter(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x1D08420 Offset: 0x1D08420 VA: 0x1D08420
	private void OnStartMatchEndShow() { }

	// RVA: 0x1D0847C Offset: 0x1D0847C VA: 0x1D0847C
	private void OnTeamCountChanged(int count) { }

	// RVA: 0x1D05C80 Offset: 0x1D05C80 VA: 0x1D05C80
	private void SetRoundInfoUI() { }

	// RVA: 0x1D05E94 Offset: 0x1D05E94 VA: 0x1D05E94
	private void HideLobbySocialAreaTeamStates() { }

	// RVA: 0x1D084E0 Offset: 0x1D084E0 VA: 0x1D084E0
	private void HideTeamStates(List<UIHudCSPlayerStateInfoView> views) { }

	// RVA: 0x1D05F58 Offset: 0x1D05F58 VA: 0x1D05F58
	private void RefreshLobbyLWObserveScoreUI() { }

	// RVA: 0x1D07C4C Offset: 0x1D07C4C VA: 0x1D07C4C
	private void ApplyLobbyLWObserveScore(HMGPJFPFGNN playerID, int score) { }

	// RVA: 0x1D085BC Offset: 0x1D085BC VA: 0x1D085BC
	public void .ctor() { }

	// RVA: 0x1D087C4 Offset: 0x1D087C4 VA: 0x1D087C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D087CC Offset: 0x1D087CC VA: 0x1D087CC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1D087D4 Offset: 0x1D087D4 VA: 0x1D087D4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
