// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewbieRecruitPanelController : UIBaseController // TypeDefIndex: 17596
{

	// Fields
	private const string CLICK_KEY_NEWBIE_RECRUIT_RECOMMEND_JOIN_CLICK = "NewbieRecruitRecommendJoinClick";
	private const string CLICK_KEY_NEWBIE_RECRUIT_ONE_KEY_SEND_CLICK = "NewbieRecruitOneKeySendClick";
	private UINewbieRecruitPanelView m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private bool m_HasRecommendTeam; // 0xC0
	private GroupRecruitTeamInfo m_RecommendTeamInfo; // 0xC8
	private bool m_IsWaitingRecommendJoinResult; // 0xD0
	private bool m_HasTriggeredQuickJoinFallback; // 0xD1

	// Methods

	// RVA: 0x2373784 Offset: 0x2373784 VA: 0x2373784
	public static ResourceID GetResourceID() { }

	// RVA: 0x2373838 Offset: 0x2373838 VA: 0x2373838 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2373CC4 Offset: 0x2373CC4 VA: 0x2373CC4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2373D28 Offset: 0x2373D28 VA: 0x2373D28
	public void ShowPanel(bool show) { }

	// RVA: 0x2373E2C Offset: 0x2373E2C VA: 0x2373E2C
	public void RefreshRecommendInfo(GroupNewbieRecruitTeamNtf ntf) { }

	// RVA: 0x2374174 Offset: 0x2374174 VA: 0x2374174
	private void RefreshMemberCountLabel(GroupRecruitTeamInfo teamInfo) { }

	// RVA: 0x2374338 Offset: 0x2374338 VA: 0x2374338
	private RecruitTeamMemberHighLight GetLeaderHighlight(GroupRecruitTeamInfo teamInfo) { }

	// RVA: 0x23744B4 Offset: 0x23744B4 VA: 0x23744B4
	private List<int> SelectTags(float kd, uint streak, float winRate, float headShot) { }

	// RVA: 0x23747BC Offset: 0x23747BC VA: 0x23747BC
	private void ApplyTags(List<int> selectedTags, float kd, uint streak, float winRate, float headShot) { }

	// RVA: 0x2374A88 Offset: 0x2374A88 VA: 0x2374A88
	private void ApplyStreakTag(uint streak) { }

	// RVA: 0x2374C90 Offset: 0x2374C90 VA: 0x2374C90
	private void ApplyStatTag(int slotIndex, int tag, float kd, float winRate, float headShot) { }

	// RVA: 0x237517C Offset: 0x237517C VA: 0x237517C
	private void OnJoinGroupBtnClick() { }

	// RVA: 0x237531C Offset: 0x237531C VA: 0x237531C
	private void OnGroupJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x237544C Offset: 0x237544C VA: 0x237544C
	private void OnGroupJoinFail(GroupJoinFailContext data) { }

	// RVA: 0x2375520 Offset: 0x2375520 VA: 0x2375520
	private void OnRecruitBtnClick() { }

	// RVA: 0x2375A5C Offset: 0x2375A5C VA: 0x2375A5C
	public void .ctor() { }

	// RVA: 0x2375AF4 Offset: 0x2375AF4 VA: 0x2375AF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2375AFC Offset: 0x2375AFC VA: 0x2375AFC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum RecruitTag // TypeDefIndex: 17595
{

	// Fields
	public int value__; // 0x0
	public const UINewbieRecruitPanelController.RecruitTag KD = 0;
	public const UINewbieRecruitPanelController.RecruitTag Streak = 1;
	public const UINewbieRecruitPanelController.RecruitTag WinRate = 2;
	public const UINewbieRecruitPanelController.RecruitTag HeadShot = 3;
}
