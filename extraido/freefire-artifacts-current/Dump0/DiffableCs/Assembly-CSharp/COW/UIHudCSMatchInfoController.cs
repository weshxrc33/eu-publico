// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSMatchInfoController : UIBaseController // TypeDefIndex: 16266
{

	// Fields
	private UIHudCSMatchInfoView m_View; // 0xB0
	private int mSeconds; // 0xB8
	private StringBuilder m_Timer; // 0xC0
	private uint min; // 0xC8
	private uint sec; // 0xCC
	private List<UIHudCSPlayerStateInfoView> m_MyTeamViews; // 0xD0
	private List<UIHudCSPlayerStateInfoView> m_OppoTeamViews; // 0xD8
	private List<UIhudCSTechPointView> m_MyTechPointViews; // 0xE0
	private List<UIhudCSTechPointView> m_OppoTechPointViews; // 0xE8
	private List<HMGPJFPFGNN> m_ReplayLocalTeamPlayerIDs; // 0xF0
	private List<HMGPJFPFGNN> m_ReplayOppoTeamPlayerIDs; // 0xF8
	private HNKEFHNAKNL mGame; // 0x100
	private uint m_TutorialLeadboardDelayCall; // 0x108
	private UIModelMatch m_ModelMatch; // 0x110
	private uint m_BaseTeamCount; // 0x118
	private uint m_BaseItemSize; // 0x11C
	private uint m_DelayId; // 0x120
	private bool m_LockScore; // 0x124
	private uint m_UnlockTeamId; // 0x128
	private static Color m_TechPointGlowLeftDefaultColor; // 0x0
	private static Color m_TechPointGlowRightDefaultColor; // 0x10
	private List<int> m_states; // 0x130
	private bool m_IsGetTechPointByTechAirdrop; // 0x138

	// Methods

	// RVA: 0x1CC0CD4 Offset: 0x1CC0CD4 VA: 0x1CC0CD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CC0D78 Offset: 0x1CC0D78 VA: 0x1CC0D78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CC36C0 Offset: 0x1CC36C0 VA: 0x1CC36C0
	private void OnShowCSGuideEnemyScore(int value) { }

	// RVA: 0x1CC37B8 Offset: 0x1CC37B8 VA: 0x1CC37B8
	private void OnShowCSGuideGameBallLabel(int value) { }

	// RVA: 0x1CC2CE0 Offset: 0x1CC2CE0 VA: 0x1CC2CE0
	private void CheckTutorialCSPaused() { }

	// RVA: 0x1CC38B0 Offset: 0x1CC38B0 VA: 0x1CC38B0
	private void OnShowCSGuideFriendScore(int value) { }

	// RVA: 0x1CC39A8 Offset: 0x1CC39A8 VA: 0x1CC39A8
	private void OnShowCSGuideScore(int value) { }

	// RVA: 0x1CC3AA0 Offset: 0x1CC3AA0 VA: 0x1CC3AA0
	private void OnShowCSGuideHelloKetty(int value) { }

	// RVA: 0x1CC3B98 Offset: 0x1CC3B98 VA: 0x1CC3B98 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1CC4700 Offset: 0x1CC4700 VA: 0x1CC4700 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1CC4870 Offset: 0x1CC4870 VA: 0x1CC4870
	private void OnBtnLeaderboardClick() { }

	// RVA: 0x1CC4784 Offset: 0x1CC4784 VA: 0x1CC4784
	private void SetUIData() { }

	// RVA: 0x1CC546C Offset: 0x1CC546C VA: 0x1CC546C
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x1CC5514 Offset: 0x1CC5514 VA: 0x1CC5514
	private void RefreshTeamStatesUI(HMGPJFPFGNN pId) { }

	// RVA: 0x1CC56AC Offset: 0x1CC56AC VA: 0x1CC56AC
	private bool TryGetReplayHUDTeamId(out int teamId) { }

	// RVA: 0x1CC4AEC Offset: 0x1CC4AEC VA: 0x1CC4AEC
	private bool TryGetReplayTeamPlayerIDs(out List<HMGPJFPFGNN> localTeamPlayerIDs, out List<HMGPJFPFGNN> oppoTeamPlayerIDs) { }

	// RVA: 0x1CC58C0 Offset: 0x1CC58C0 VA: 0x1CC58C0
	private void AddReplayTeamPlayerIDs(List<HMGPJFPFGNN> playerIDs, int replayTeamId) { }

	// RVA: 0x1CC5A5C Offset: 0x1CC5A5C VA: 0x1CC5A5C
	private void AddReplayTeamPlayerID(HMGPJFPFGNN playerID, int replayTeamId) { }

	// RVA: 0x1CC4DD4 Offset: 0x1CC4DD4 VA: 0x1CC4DD4
	private void SetTeamStatesUI(List<HMGPJFPFGNN> pids, List<UIHudCSPlayerStateInfoView> views, bool isRightSideTeam = true) { }

	// RVA: 0x1CC5C84 Offset: 0x1CC5C84 VA: 0x1CC5C84
	private void Update() { }

	// RVA: 0x1CC33F0 Offset: 0x1CC33F0 VA: 0x1CC33F0
	private void RefreshRemainTimeLabel(int seconds) { }

	// RVA: 0x1CC5EE4 Offset: 0x1CC5EE4 VA: 0x1CC5EE4
	private void OnPlayerRescuredStateChange(uint playerID, uint rescuredState) { }

	// RVA: 0x1CC5FC4 Offset: 0x1CC5FC4 VA: 0x1CC5FC4
	private void OnPlayerHPChanged(GEvent data) { }

	// RVA: 0x1CC60CC Offset: 0x1CC60CC VA: 0x1CC60CC
	private void OnPlayerStateChanged(uint playerID) { }

	// RVA: 0x1CC61A4 Offset: 0x1CC61A4 VA: 0x1CC61A4
	private void OnPlayerQuit(uint playerID) { }

	// RVA: 0x1CC627C Offset: 0x1CC627C VA: 0x1CC627C
	private void OnShowTutorialLeaderBoard(int data) { }

	// RVA: 0x1CC6374 Offset: 0x1CC6374 VA: 0x1CC6374
	private void OnScoreChanged(uint playerId, int score) { }

	// RVA: 0x1CC6538 Offset: 0x1CC6538 VA: 0x1CC6538
	private bool IsTeamOnLeft(HMGPJFPFGNN pId) { }

	// RVA: 0x1CC6728 Offset: 0x1CC6728 VA: 0x1CC6728
	private void OnNewPhaseEnter(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x1CC6804 Offset: 0x1CC6804 VA: 0x1CC6804
	private void OnStartMatchEndShow() { }

	// RVA: 0x1CC49BC Offset: 0x1CC49BC VA: 0x1CC49BC
	private void SetRoundInfoUI() { }

	// RVA: 0x1CC6860 Offset: 0x1CC6860 VA: 0x1CC6860
	private void UpdateRandomAreaEventStyle() { }

	// RVA: 0x1CC2DA0 Offset: 0x1CC2DA0 VA: 0x1CC2DA0
	private void SetupRandomAreaEventState(bool active) { }

	// RVA: 0x1CC6B34 Offset: 0x1CC6B34 VA: 0x1CC6B34
	private void AdjustRandomAreaEventBgHeight(int height) { }

	// RVA: 0x1CC6BC4 Offset: 0x1CC6BC4 VA: 0x1CC6BC4
	private void OnGetTechPointByTechAirdrop() { }

	// RVA: 0x1CC6C20 Offset: 0x1CC6C20 VA: 0x1CC6C20
	private void OnShowCSMatchScore(uint teamId) { }

	// RVA: 0x1CC6DCC Offset: 0x1CC6DCC VA: 0x1CC6DCC
	private void ShowTechPoint() { }

	// RVA: 0x1CC74DC Offset: 0x1CC74DC VA: 0x1CC74DC
	private bool IsLocalPlayerWin() { }

	// RVA: 0x1CC78C0 Offset: 0x1CC78C0 VA: 0x1CC78C0
	private void OnShowCsTechAirdrop(uint teamId) { }

	// RVA: 0x1CC7A3C Offset: 0x1CC7A3C VA: 0x1CC7A3C
	private void ShowUnlockTip(uint teamId) { }

	// RVA: 0x1CC7F50 Offset: 0x1CC7F50 VA: 0x1CC7F50
	private void OnHideTweenTipsWithIcon(int id) { }

	// RVA: 0x1CC7770 Offset: 0x1CC7770 VA: 0x1CC7770
	private void OnShowFinished() { }

	// RVA: 0x1CC7FB8 Offset: 0x1CC7FB8 VA: 0x1CC7FB8
	private void OnShowFinishedDelay() { }

	// RVA: 0x1CC464C Offset: 0x1CC464C VA: 0x1CC464C
	private void CancelScoreDelay() { }

	// RVA: 0x1CC6D74 Offset: 0x1CC6D74 VA: 0x1CC6D74
	private void ForceShowScore() { }

	// RVA: 0x1CC8014 Offset: 0x1CC8014 VA: 0x1CC8014
	private void RefreshTechPoint() { }

	// RVA: 0x1CC23C4 Offset: 0x1CC23C4 VA: 0x1CC23C4
	private void RecordTechPointSkinInfo() { }

	// RVA: 0x1CC2558 Offset: 0x1CC2558 VA: 0x1CC2558
	private void SetTechPointSkin() { }

	// RVA: 0x1CC428C Offset: 0x1CC428C VA: 0x1CC428C
	private void ResetTechPointSkin() { }

	// RVA: 0x1CC2B58 Offset: 0x1CC2B58 VA: 0x1CC2B58
	private void SetTechPoint(int value, bool isleft) { }

	// RVA: 0x1CC2EC0 Offset: 0x1CC2EC0 VA: 0x1CC2EC0
	private void RefreshUISkinChange() { }

	// RVA: 0x1CC8180 Offset: 0x1CC8180 VA: 0x1CC8180
	private void OnPlayerFFWSFlagChange(Player ctx) { }

	// RVA: 0x1CC8490 Offset: 0x1CC8490 VA: 0x1CC8490
	public void .ctor() { }

	// RVA: 0x1CC86B8 Offset: 0x1CC86B8 VA: 0x1CC86B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CC86C0 Offset: 0x1CC86C0 VA: 0x1CC86C0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1CC86C8 Offset: 0x1CC86C8 VA: 0x1CC86C8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct CSPlayerState // TypeDefIndex: 16265
{

	// Fields
	public UIHudCSPlayerStateInfoView view; // 0x0
	public ETeammateState state; // 0x8
}
