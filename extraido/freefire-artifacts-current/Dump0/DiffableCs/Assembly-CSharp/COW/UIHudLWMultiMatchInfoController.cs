// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudLWMultiMatchInfoController : UIBaseController // TypeDefIndex: 17598
{

	// Fields
	private UIHudLWMultiMatchInfoView m_View; // 0xB0
	private MKFIGJCPPEJ mGame; // 0xB8
	private UIModelMatch m_ModelMatch; // 0xC0
	private StringBuilder m_Timer; // 0xC8
	private int mSeconds; // 0xD0
	private uint min; // 0xD4
	private uint sec; // 0xD8
	private uint m_TutorialLeadboardDelayCall; // 0xDC
	private int m_TeamPlayerCount; // 0xE0
	private List<UIHudCSPlayerStateInfoView>[] m_TeamViews; // 0xE8
	private Dictionary<byte, UILabel> m_TeamId2ScoreLabel; // 0xF0
	private Dictionary<byte, List<UIHudCSPlayerStateInfoView>> m_TeamId2Views; // 0xF8
	private UILabel[] m_TeamLable; // 0x100
	private int m_SelfTeamId; // 0x108
	private List<int> m_states; // 0x110

	// Methods

	// RVA: 0x2376E08 Offset: 0x2376E08 VA: 0x2376E08
	public static ResourceID GetResourceID() { }

	// RVA: 0x2376EB4 Offset: 0x2376EB4 VA: 0x2376EB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2377AE4 Offset: 0x2377AE4 VA: 0x2377AE4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2377BAC Offset: 0x2377BAC VA: 0x2377BAC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2377CEC Offset: 0x2377CEC VA: 0x2377CEC
	private void Update() { }

	// RVA: 0x23780B4 Offset: 0x23780B4 VA: 0x23780B4
	private void OnBtnLeaderboardClick() { }

	// RVA: 0x237768C Offset: 0x237768C VA: 0x237768C
	private void InitUIView() { }

	// RVA: 0x23781A4 Offset: 0x23781A4 VA: 0x23781A4
	private List<UIHudCSPlayerStateInfoView> GetPlayerViewList(int index, bool isSingle) { }

	// RVA: 0x2378434 Offset: 0x2378434 VA: 0x2378434
	private void SetTeamStateView(List<UIHudCSPlayerStateInfoView> views) { }

	// RVA: 0x2377C70 Offset: 0x2377C70 VA: 0x2377C70
	private void SetUIData() { }

	// RVA: 0x23785CC Offset: 0x23785CC VA: 0x23785CC
	private void SetRoundInfoUI() { }

	// RVA: 0x23787C4 Offset: 0x23787C4 VA: 0x23787C4
	private void InitTeamStateOnStart() { }

	// RVA: 0x2379184 Offset: 0x2379184 VA: 0x2379184
	private void RefreshTeamStatesUI(HMGPJFPFGNN pId) { }

	// RVA: 0x23789E0 Offset: 0x23789E0 VA: 0x23789E0
	private void SetTeamViewForId(byte teamId) { }

	// RVA: 0x2379324 Offset: 0x2379324 VA: 0x2379324
	private int GetFactionIdByTeamId(byte teamId) { }

	// RVA: 0x2378B34 Offset: 0x2378B34 VA: 0x2378B34
	private void SetTeamStatesUI(List<HMGPJFPFGNN> pids, List<UIHudCSPlayerStateInfoView> views) { }

	// RVA: 0x237938C Offset: 0x237938C VA: 0x237938C
	private void ShowTutorial() { }

	// RVA: 0x23794AC Offset: 0x23794AC VA: 0x23794AC
	private void OnPlayerJoin(uint playerID) { }

	// RVA: 0x23799E4 Offset: 0x23799E4 VA: 0x23799E4
	private void OnPlayerStateChanged(uint playerID) { }

	// RVA: 0x2379AC4 Offset: 0x2379AC4 VA: 0x2379AC4
	private void OnPlayerQuit(uint playerID) { }

	// RVA: 0x2379BA4 Offset: 0x2379BA4 VA: 0x2379BA4
	private void OnPlayerHPChanged(GEvent data) { }

	// RVA: 0x2379CB4 Offset: 0x2379CB4 VA: 0x2379CB4
	private void OnNewPhaseEnter(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x2379D2C Offset: 0x2379D2C VA: 0x2379D2C
	private void OnScoreChanged() { }

	// RVA: 0x2379F18 Offset: 0x2379F18 VA: 0x2379F18
	private void OnStartMatchEndShow() { }

	// RVA: 0x2379F7C Offset: 0x2379F7C VA: 0x2379F7C
	private void OnShowMatchStartVFX() { }

	// RVA: 0x237970C Offset: 0x237970C VA: 0x237970C
	private void ShowSelfView(int selfTeamId) { }

	// RVA: 0x2379FF0 Offset: 0x2379FF0 VA: 0x2379FF0
	public void ShowMatchStart() { }

	// RVA: 0x237A108 Offset: 0x237A108 VA: 0x237A108
	public void .ctor() { }

	// RVA: 0x237A1C8 Offset: 0x237A1C8 VA: 0x237A1C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x237A1D0 Offset: 0x237A1D0 VA: 0x237A1D0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x237A1D8 Offset: 0x237A1D8 VA: 0x237A1D8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
