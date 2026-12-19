// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGroupRecruitHeadItemController : UIBaseController // TypeDefIndex: 21027
{

	// Fields
	private UIGroupRecruitHeadItemView m_View; // 0xB0
	private GroupRecruitTeamMemberInfo m_MemInfo; // 0xB8
	private ulong m_GroupId; // 0xC0
	private ulong m_LeaderAccountId; // 0xC8
	private string m_RecruitCode; // 0xD0
	private uint m_MatchMode; // 0xD8
	private bool m_HasMapBonus; // 0xDC
	private float m_GrandMasterRankScale; // 0xE0
	private Vector3 m_DefaultRankScale; // 0xE4
	private UIBRRankIconController m_BRRankIconController; // 0xF0
	private UIPrivilegeIconController m_PrivilegeIconController; // 0xF8
	private GameObject m_PrimeAvatarFrame; // 0x100
	private ResourceID m_AvatarFrameRes; // 0x108
	private UICSPeakTournamentRankIconController m_CSPeakTournamentRankIconController; // 0x110

	// Methods

	// RVA: 0x338B41C Offset: 0x338B41C VA: 0x338B41C
	public static ResourceID GetResourceID() { }

	// RVA: 0x338B4C8 Offset: 0x338B4C8 VA: 0x338B4C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x338B788 Offset: 0x338B788 VA: 0x338B788
	private void OnHeadBtnClick() { }

	// RVA: 0x338B934 Offset: 0x338B934 VA: 0x338B934
	private void OnJoinBtnClick() { }

	// RVA: 0x338BF50 Offset: 0x338BF50 VA: 0x338BF50
	public void SetView(GroupRecruitTeamMemberInfo memberInfo, EGameModeCategory gameModeCategory = 1, ulong groupId = 0, uint matchMode = 0, string recruitCode = "", bool needShrink = false, bool hasMapBonus = false, ulong leaderAccountId = 0) { }

	// RVA: 0x338CBF0 Offset: 0x338CBF0 VA: 0x338CBF0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x338CC54 Offset: 0x338CC54 VA: 0x338CC54
	private void SetBRRankIcon(int rank, int peakRankPos) { }

	// RVA: 0x338CF20 Offset: 0x338CF20 VA: 0x338CF20
	private void SetCSRankIcon(int rank, int peakRankPos) { }

	// RVA: 0x338D138 Offset: 0x338D138 VA: 0x338D138
	private void SetCSPeakTournamentRankIcon(GroupRecruitTeamMemberInfo memberInfo) { }

	// RVA: 0x338C2E8 Offset: 0x338C2E8 VA: 0x338C2E8
	private void SetHeadView(EGameModeCategory gameModeCategory = 1) { }

	// RVA: 0x338BDA0 Offset: 0x338BDA0 VA: 0x338BDA0
	private bool CheckMapBonus() { }

	// RVA: 0x338D41C Offset: 0x338D41C VA: 0x338D41C
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x338C974 Offset: 0x338C974 VA: 0x338C974
	private void TrySetPrivilegeIcon(GroupRecruitTeamMemberInfo memberInfo) { }

	// RVA: 0x338D7AC Offset: 0x338D7AC VA: 0x338D7AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x338D874 Offset: 0x338D874 VA: 0x338D874
	private void <OnJoinBtnClick>b__17_0() { }

	// RVA: 0x338D968 Offset: 0x338D968 VA: 0x338D968
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x338D970 Offset: 0x338D970 VA: 0x338D970
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 21026
{

	// Fields
	public UIPopupMessageBoxController mesBoxCtrl; // 0x10

	// Methods

	// RVA: 0x338BD98 Offset: 0x338BD98 VA: 0x338BD98
	public void .ctor() { }

	// RVA: 0x338D978 Offset: 0x338D978 VA: 0x338D978
	internal void <OnJoinBtnClick>b__1() { }
}
