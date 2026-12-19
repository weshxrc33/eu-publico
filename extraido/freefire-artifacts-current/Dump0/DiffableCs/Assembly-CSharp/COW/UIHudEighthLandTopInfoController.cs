// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudEighthLandTopInfoController : UIBaseController // TypeDefIndex: 16600
{

	// Fields
	public const uint VISIBILITY_AfterLandWelcomeOrGetReward = 268435456;
	public const uint VISIBILITY_STATE_Hide_All = 268435456;
	public const uint VISIBILITY_STATE_MatchEnd_Hide = 268435456;
	private int Const_MaxMemberCount; // 0xAC
	private int m_CurTeamMemberCount; // 0xB0
	private UIHudEighthLandTopInfoView m_View; // 0xB8
	private List<UIHudCSPlayerStateInfoView> m_MyTeamViews; // 0xC0
	private List<UIHudCSPlayerStateInfoView> m_OppoTeamViews; // 0xC8
	private Dictionary<HMGPJFPFGNN, int> m_JoinPlayerStateMap; // 0xD0
	private UITimeLabelHelper m_PhaseTimeLabelHelper; // 0xD8
	private ENLAIONNGCN m_CurPhase; // 0xE0
	private List<int> m_MyTeamStates; // 0xE8
	private List<int> m_OppoTeamStates; // 0xF0

	// Methods

	// RVA: 0x1E5113C Offset: 0x1E5113C VA: 0x1E5113C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E511E8 Offset: 0x1E511E8 VA: 0x1E511E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E51420 Offset: 0x1E51420 VA: 0x1E51420
	private void RegistEvent() { }

	// RVA: 0x1E5169C Offset: 0x1E5169C VA: 0x1E5169C
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x1E51F50 Offset: 0x1E51F50 VA: 0x1E51F50
	private void OnPlayerQuit(uint playerID) { }

	// RVA: 0x1E52058 Offset: 0x1E52058 VA: 0x1E52058
	private void OnPlayerKnockDown(uint playerID) { }

	// RVA: 0x1E52160 Offset: 0x1E52160 VA: 0x1E52160
	public void InitShowData(uint infiniteItem, int oneSideMemberMaxCount) { }

	// RVA: 0x1E522E8 Offset: 0x1E522E8 VA: 0x1E522E8
	private void OnPlayerJoin(UiEighthSubGamePlayerJoinContext ctx) { }

	// RVA: 0x1E517E8 Offset: 0x1E517E8 VA: 0x1E517E8
	private void RefreshPlayerStateView() { }

	// RVA: 0x1E52444 Offset: 0x1E52444 VA: 0x1E52444
	private void SetLeftStatesUI(List<UIHudCSPlayerStateInfoView> views, List<int> states) { }

	// RVA: 0x1E525D0 Offset: 0x1E525D0 VA: 0x1E525D0
	private void SetRightStatesUI(List<UIHudCSPlayerStateInfoView> views, List<int> states) { }

	// RVA: 0x1E5275C Offset: 0x1E5275C VA: 0x1E5275C
	private void OnPhaseChange(UiEighthSubGamePhaseChangeContext ctx) { }

	// RVA: 0x1E52A9C Offset: 0x1E52A9C VA: 0x1E52A9C
	private void Update() { }

	// RVA: 0x1E52BB0 Offset: 0x1E52BB0 VA: 0x1E52BB0 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x1E52CC8 Offset: 0x1E52CC8 VA: 0x1E52CC8
	public void .ctor() { }

	// RVA: 0x1E52E78 Offset: 0x1E52E78 VA: 0x1E52E78
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E52E80 Offset: 0x1E52E80 VA: 0x1E52E80
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }
}
