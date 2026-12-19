// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatNewRecruitItemController : UIEasyListItemController // TypeDefIndex: 19990
{

	// Fields
	private UIChatNewRecruitItemView m_View; // 0xC8
	private GroupRecruitTeamInfo m_teamInfoData; // 0xD0
	private const string BRRANK_BG = "FF_UI_chatbg_01";
	private const string CSRANK_BG = "FF_UI_chatbg_02";
	private const string CSPEAK_BG = "FF_UI_chatbg_CSPeakTournament_01";
	private const string NORMAL_BG = "FF_UI_chatbg_03";
	private const string HCRANK_BG = "FF_UI_chatbg_HC";
	private List<UIGroupRecruitHeadItemController> m_RecruitHeadItemList; // 0xD8
	private List<UIGroupRecruitTagItemController> m_TagItems; // 0xE0
	private UIModelGroup m_ModelGroup; // 0xE8
	private UIModelRecruit m_ModelRecruit; // 0xF0
	private UIBRRankIconController m_MaxBRRankIconController; // 0xF8
	private UIBRRankIconController m_MinBRRankIconController; // 0x100
	private UICSPeakTournamentRankIconController m_MaxCSPeakRankIconController; // 0x108
	private UICSPeakTournamentRankIconController m_MinCSPeakRankIconController; // 0x110
	private bool m_IsGroupRecruit; // 0x118
	private bool m_CanClick; // 0x119
	private RecruitRoomInfo m_RoomInfo; // 0x120

	// Methods

	// RVA: 0x2E9EF40 Offset: 0x2E9EF40 VA: 0x2E9EF40
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E9EFEC Offset: 0x2E9EFEC VA: 0x2E9EFEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E9F2B0 Offset: 0x2E9F2B0 VA: 0x2E9F2B0
	private void SetTagItemView(uint[] tagIds) { }

	// RVA: 0x2E9F7D8 Offset: 0x2E9F7D8 VA: 0x2E9F7D8
	private void SetHeadItemView(uint maxGroupNum, List<GroupRecruitTeamMemberInfo> members, EGameModeCategory gameModeCategory, ulong groupId, uint matchMode, string recruitCode, bool hasMapBonus) { }

	// RVA: 0x2E9FD54 Offset: 0x2E9FD54 VA: 0x2E9FD54 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2E9FF3C Offset: 0x2E9FF3C VA: 0x2E9FF3C
	private void SetGroupRecruitView(GroupRecruitTeamInfo groupRecruitTeamInfo) { }

	// RVA: 0x2EA0AD8 Offset: 0x2EA0AD8 VA: 0x2EA0AD8
	private bool ShowSocialBuff(List<GroupRecruitTeamMemberInfo> members) { }

	// RVA: 0x2EA0CDC Offset: 0x2EA0CDC VA: 0x2EA0CDC
	private void SetRankIconView() { }

	// RVA: 0x2E9EBA4 Offset: 0x2E9EBA4 VA: 0x2E9EBA4
	public GroupRecruitTeamInfo GetTeamInfo() { }

	// RVA: 0x2E9EC04 Offset: 0x2E9EC04 VA: 0x2E9EC04
	public RecruitRoomInfo GetRoomInfo() { }

	// RVA: 0x2E9EB44 Offset: 0x2E9EB44 VA: 0x2E9EB44
	public bool IsGroupRecruit() { }

	// RVA: 0x2EA08F8 Offset: 0x2EA08F8 VA: 0x2EA08F8
	private void SetRoomRecruitView(RecruitRoomInfo recruitRoomInfo) { }

	// RVA: 0x2EA1874 Offset: 0x2EA1874 VA: 0x2EA1874
	private void OnRoomJoinBtnClick() { }

	// RVA: 0x2EA1AF4 Offset: 0x2EA1AF4 VA: 0x2EA1AF4
	private void OnRoomJoinSecondConfirmSuccess() { }

	// RVA: 0x2EA1C70 Offset: 0x2EA1C70 VA: 0x2EA1C70
	public void .ctor() { }

	// RVA: 0x2EA1D58 Offset: 0x2EA1D58 VA: 0x2EA1D58
	public void <>iFixBaseProxy_OnUIInit() { }
}
