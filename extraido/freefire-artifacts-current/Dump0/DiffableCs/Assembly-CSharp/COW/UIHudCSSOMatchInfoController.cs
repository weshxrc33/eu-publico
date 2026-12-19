// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSSOMatchInfoController : UIBaseController // TypeDefIndex: 16329
{

	// Fields
	private UIHudCSSOMatchInfoView m_View; // 0xB0
	private int mSeconds; // 0xB8
	private StringBuilder m_Timer; // 0xC0
	private uint min; // 0xC8
	private uint sec; // 0xCC
	private List<UIHudCSPlayerStateInfoView> m_MyTeamViews; // 0xD0
	private List<UIHudCSPlayerStateInfoView> m_OppoTeamViews; // 0xD8
	private UIHudCSSOTeamInfoView m_MyTeam; // 0xE0
	private UIHudCSSOTeamInfoView m_OppoTeam; // 0xE8
	private OKENANNNPGD mGame; // 0xF0
	private UIModelMatch m_ModelMatch; // 0xF8
	private int m_TeamCount; // 0x100
	private List<int> m_states; // 0x108

	// Methods

	// RVA: 0x1D3E500 Offset: 0x1D3E500 VA: 0x1D3E500
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D3E5A4 Offset: 0x1D3E5A4 VA: 0x1D3E5A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D3EE90 Offset: 0x1D3EE90 VA: 0x1D3EE90 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D3F32C Offset: 0x1D3F32C VA: 0x1D3F32C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1D3F46C Offset: 0x1D3F46C VA: 0x1D3F46C
	private void OnBtnLeaderboardClick() { }

	// RVA: 0x1D3F3B0 Offset: 0x1D3F3B0 VA: 0x1D3F3B0
	private void SetUIData() { }

	// RVA: 0x1D40054 Offset: 0x1D40054 VA: 0x1D40054
	private void RefreshTeamStatesUI(HMGPJFPFGNN pId) { }

	// RVA: 0x1D3F704 Offset: 0x1D3F704 VA: 0x1D3F704
	private void SetTeamStatesUI(List<HMGPJFPFGNN> pids, List<UIHudCSPlayerStateInfoView> views, bool ascending = true) { }

	// RVA: 0x1D40194 Offset: 0x1D40194 VA: 0x1D40194
	private void Update() { }

	// RVA: 0x1D404C0 Offset: 0x1D404C0 VA: 0x1D404C0
	private void OnPlayerHPChanged(GEvent data) { }

	// RVA: 0x1D405C8 Offset: 0x1D405C8 VA: 0x1D405C8
	private void OnPlayerStateChanged(uint playerID) { }

	// RVA: 0x1D406A0 Offset: 0x1D406A0 VA: 0x1D406A0
	private void OnPlayerQuit(uint playerID) { }

	// RVA: 0x1D40778 Offset: 0x1D40778 VA: 0x1D40778
	private void OnNewPhaseEnter(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x1D40B00 Offset: 0x1D40B00 VA: 0x1D40B00
	private void OnNewMiniPhaseEnter(uint id) { }

	// RVA: 0x1D40B98 Offset: 0x1D40B98 VA: 0x1D40B98
	private void OnStartMatchEndShow() { }

	// RVA: 0x1D3F578 Offset: 0x1D3F578 VA: 0x1D3F578
	private void SetRoundInfoUI() { }

	// RVA: 0x1D3FDB4 Offset: 0x1D3FDB4 VA: 0x1D3FDB4
	private void SetUIColor() { }

	// RVA: 0x1D4096C Offset: 0x1D4096C VA: 0x1D4096C
	private int CalTeamCount() { }

	// RVA: 0x1D40BF4 Offset: 0x1D40BF4 VA: 0x1D40BF4
	public void .ctor() { }

	// RVA: 0x1D40D30 Offset: 0x1D40D30 VA: 0x1D40D30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D40D38 Offset: 0x1D40D38 VA: 0x1D40D38
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1D40D40 Offset: 0x1D40D40 VA: 0x1D40D40
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
