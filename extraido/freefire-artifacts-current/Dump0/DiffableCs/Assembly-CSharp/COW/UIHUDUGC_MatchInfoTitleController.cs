// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_MatchInfoTitleController : UIHUDUGC_InternalHudController // TypeDefIndex: 19617
{

	// Fields
	private const int SHOW_MORE_TEAMITEM_COUNT = 2;
	private Color Blue; // 0xC8
	private Color Red; // 0xD8
	private UIHUDUGC_MatchInfoTitleView m_View; // 0xE8
	private UIHUDUGC_MatchInfoTitleController.MatchInfoTitleData m_ViewData; // 0xF0
	private Dictionary<uint, List<HMGPJFPFGNN>> m_TeammateDict; // 0xF8
	private List<UIHUDUGC_MatchInfoTitle_MoreTeamItemController> m_MoreTeamItemList; // 0x100
	private Dictionary<int, int> m_MoreTeamRankDict; // 0x108
	private Dictionary<int, UIHUDUGC_MatchInfoTitleController.TeamData_MoreTeam> m_MoreTeamDataDict; // 0x110
	private bool m_IsInit; // 0x118
	private int m_LastTime; // 0x11C
	private int m_PhaseCountDown; // 0x120
	private uint m_PlayerHostTeamIndex; // 0x124
	private bool m_HostTeamRankIsFirst; // 0x128
	private int m_MaxTargetScore; // 0x12C

	// Methods

	// RVA: 0x2C72F48 Offset: 0x2C72F48 VA: 0x2C72F48
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C72FF4 Offset: 0x2C72FF4 VA: 0x2C72FF4
	public void SetStateByParams(bool isShow, List<IEMOOOMKOBL> args) { }

	// RVA: 0x2C75510 Offset: 0x2C75510 VA: 0x2C75510 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C75A2C Offset: 0x2C75A2C VA: 0x2C75A2C
	private void InitView() { }

	// RVA: 0x2C75AE4 Offset: 0x2C75AE4 VA: 0x2C75AE4
	private void OnAddPlayer(GEvent param) { }

	// RVA: 0x2C76940 Offset: 0x2C76940 VA: 0x2C76940
	private void OnPlayerStatusChanged(uint playerID) { }

	// RVA: 0x2C76B54 Offset: 0x2C76B54 VA: 0x2C76B54
	private void OnLocalPlayerHPChanged(GEvent data) { }

	// RVA: 0x2C76C3C Offset: 0x2C76C3C VA: 0x2C76C3C
	private void OnPhaseEndTimeChanged(float value) { }

	// RVA: 0x2C76E0C Offset: 0x2C76E0C VA: 0x2C76E0C
	private void OnRoundChanged(uint id, uint id1) { }

	// RVA: 0x2C77008 Offset: 0x2C77008 VA: 0x2C77008
	private void OnTeamScoreChanged(UgcModuleTeamScoreChangedContext ctx) { }

	// RVA: 0x2C74684 Offset: 0x2C74684 VA: 0x2C74684
	private void UpdateView() { }

	// RVA: 0x2C73DA0 Offset: 0x2C73DA0 VA: 0x2C73DA0
	private void InitViewData() { }

	// RVA: 0x2C77128 Offset: 0x2C77128 VA: 0x2C77128
	private void SetTeamPlayer() { }

	// RVA: 0x2C75DAC Offset: 0x2C75DAC VA: 0x2C75DAC
	private void AddTeammateItem(Player player) { }

	// RVA: 0x2C769A8 Offset: 0x2C769A8 VA: 0x2C769A8
	private void UpdateAllTeammateStatus() { }

	// RVA: 0x2C77AAC Offset: 0x2C77AAC VA: 0x2C77AAC
	private bool IsLeftTeam(uint teamIndex) { }

	// RVA: 0x2C76D68 Offset: 0x2C76D68 VA: 0x2C76D68
	private void SetPhaseCountDown() { }

	// RVA: 0x2C77CC4 Offset: 0x2C77CC4 VA: 0x2C77CC4
	private void UpdatePhaseCountDown() { }

	// RVA: 0x2C761F8 Offset: 0x2C761F8 VA: 0x2C761F8
	private List<int> GetTeammateStates(List<HMGPJFPFGNN> playerIDs) { }

	// RVA: 0x2C76724 Offset: 0x2C76724 VA: 0x2C76724
	private void SetTeamPlayerStatus(uint teamIndex, List<int> teammateStates) { }

	// RVA: 0x2C778E0 Offset: 0x2C778E0 VA: 0x2C778E0
	private void SetTeammateFlagCount(uint teamIndex, int count) { }

	// RVA: 0x2C774E0 Offset: 0x2C774E0 VA: 0x2C774E0
	private void SetAliveNum() { }

	// RVA: 0x2C7755C Offset: 0x2C7755C VA: 0x2C7755C
	private void SetTeamScore() { }

	// RVA: 0x2C776CC Offset: 0x2C776CC VA: 0x2C776CC
	private void SetTargetScore() { }

	// RVA: 0x2C74778 Offset: 0x2C74778 VA: 0x2C74778
	private void UpdateMoreTeamItemList_ForRank(int teamIndex, int teamRank) { }

	// RVA: 0x2C74F48 Offset: 0x2C74F48 VA: 0x2C74F48
	private void UpdateMoreTeamItemList_ForFinishNum() { }

	// RVA: 0x2C75140 Offset: 0x2C75140 VA: 0x2C75140
	private void UpdateMoreTeamItemList_ForTargetScore() { }

	// RVA: 0x2C7533C Offset: 0x2C7533C VA: 0x2C7533C
	private void UpdateAliveTeammateCount() { }

	// RVA: 0x2C78040 Offset: 0x2C78040 VA: 0x2C78040
	private UIHUDUGC_MatchInfoTitle_MoreTeamItemController GetMoreTeamItemController(int index) { }

	// RVA: 0x2C78284 Offset: 0x2C78284 VA: 0x2C78284
	private UIHUDUGC_MatchInfoTitleController.TeamData_MoreTeam GetMoreTeamData(int teamIndex) { }

	// RVA: 0x2C739F4 Offset: 0x2C739F4 VA: 0x2C739F4
	private void NeedRoundNum(bool value) { }

	// RVA: 0x2C78B54 Offset: 0x2C78B54 VA: 0x2C78B54
	private void Update() { }

	// RVA: 0x2C78BD4 Offset: 0x2C78BD4 VA: 0x2C78BD4
	private void OnClickLeaderboardBtn() { }

	// RVA: 0x2C78CC4 Offset: 0x2C78CC4 VA: 0x2C78CC4 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C78D60 Offset: 0x2C78D60 VA: 0x2C78D60 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C78DF0 Offset: 0x2C78DF0 VA: 0x2C78DF0
	public void .ctor() { }

	// RVA: 0x2C78F98 Offset: 0x2C78F98 VA: 0x2C78F98
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C78FA0 Offset: 0x2C78FA0 VA: 0x2C78FA0
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C78FA8 Offset: 0x2C78FA8 VA: 0x2C78FA8
	public void <>iFixBaseProxy_DestroyEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MatchInfoTitleData : UIHUDUGCBaseViewData // TypeDefIndex: 19614
{

	// Fields
	public bool NeedPhaseCountDown; // 0x12
	public bool NeedRoundNum; // 0x13
	public bool NeedTeamPlayer; // 0x14
	public bool NeedTeamScore; // 0x15
	public bool NeedAliveNum; // 0x16
	public bool NeedTwoTeam; // 0x17
	public bool NeedTeammateFlag; // 0x18
	public int ATeamIndex; // 0x1C
	public int BTeamIndex; // 0x20
	public int ATeammateFinishedNum; // 0x24
	public int BTeammateFinishedNum; // 0x28
	public int TeamIndex; // 0x2C
	public int TeamTargetScore; // 0x30
	public bool ShowTargetScore; // 0x34
	public int TeamIndex_MoreTeam; // 0x38
	public int TeamRank_MoreTeam; // 0x3C
	public bool ShowTeammateFinishNum_MoreTeam; // 0x40
	public int TeammateFinishNum_MoreTeam; // 0x44
	public bool ShowTeamTargetScore_MoreTeam; // 0x48
	public int TeamTargetScore_MoreTeam; // 0x4C
	public int AliveTeammateCount_MoreTeam; // 0x50
	public int TeamCount_MoreTeam; // 0x54
	public float PhaseEndTime; // 0x58

	// Methods

	// RVA: 0x2C75A24 Offset: 0x2C75A24 VA: 0x2C75A24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TeamData_MoreTeam // TypeDefIndex: 19615
{

	// Fields
	public int TeamIndex; // 0x10
	public int TeamRank; // 0x14
	public int TeammateFinishNum; // 0x18
	public int TeamTargetScore; // 0x1C

	// Methods

	// RVA: 0x2C73D58 Offset: 0x2C73D58 VA: 0x2C73D58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19616
{

	// Fields
	public static readonly UIHUDUGC_MatchInfoTitleController.<>c <>9; // 0x0
	public static Comparison<int> <>9__35_0; // 0x8

	// Methods

	// RVA: 0x2C78FB0 Offset: 0x2C78FB0 VA: 0x2C78FB0
	private static void .cctor() { }

	// RVA: 0x2C79014 Offset: 0x2C79014 VA: 0x2C79014
	public void .ctor() { }

	// RVA: 0x2C7901C Offset: 0x2C7901C VA: 0x2C7901C
	internal int <GetTeammateStates>b__35_0(int a, int b) { }
}
