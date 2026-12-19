// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHUDMultiTeamScoreBoardPlayerItemController : UIBaseController // TypeDefIndex: 18988
{

	// Fields
	private UIHUDMultiTeamLeaderboard_TeammateItemView m_View; // 0xB0
	private UIHUDTeamBattleScoreBoardSkillController m_KDAPanelSkillCtrl; // 0xB8
	protected OOADMBAGAPO m_ActiveSkill; // 0xC0
	protected AvatarSkillData m_SamoActiveSkillData; // 0xC8
	private TeamScoreBoardData m_Data; // 0xD0
	private List<int> m_ScoreTypes; // 0xD8
	private Dictionary<int, UILabel> m_LabelDict; // 0xE0
	protected Player m_Player; // 0xE8
	private bool hasReported; // 0xF0
	private bool m_IsSelf; // 0xF1
	private UIPrivilegeIconController m_PrivilegeIconController; // 0xF8
	private GameObject m_PrimeAvatarFrame; // 0x100
	private ResourceID m_AvatarFrameRes; // 0x108

	// Properties
	public TeamScoreBoardData DataInfo { get; }

	// Methods

	// RVA: 0x29B4C4C Offset: 0x29B4C4C VA: 0x29B4C4C
	public TeamScoreBoardData get_DataInfo() { }

	// RVA: 0x29B4CAC Offset: 0x29B4CAC VA: 0x29B4CAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x29B4D58 Offset: 0x29B4D58 VA: 0x29B4D58 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29B51D8 Offset: 0x29B51D8 VA: 0x29B51D8
	protected void OnClickReportBtn() { }

	// RVA: 0x29B5384 Offset: 0x29B5384 VA: 0x29B5384
	public void SetViewData(List<int> scoreTypes) { }

	// RVA: 0x29B5474 Offset: 0x29B5474 VA: 0x29B5474
	private void SetScoreTypeLabels(List<int> scoreTypes, Transform labelRoot, GameObject LabelTemp, Dictionary<int, UILabel> uilabels) { }

	// RVA: 0x29B57BC Offset: 0x29B57BC VA: 0x29B57BC Slot: 56
	protected virtual void ShowProfileInfo(BaseProfileInfo profileInfo) { }

	// RVA: 0x29B654C Offset: 0x29B654C VA: 0x29B654C
	public void SetPlayer(Player player) { }

	// RVA: 0x29B6A94 Offset: 0x29B6A94 VA: 0x29B6A94 Slot: 57
	protected virtual void SetSelf(bool isSelf) { }

	// RVA: 0x29B6C88 Offset: 0x29B6C88 VA: 0x29B6C88
	public void ShowReportButton(bool show) { }

	// RVA: 0x29B6E6C Offset: 0x29B6E6C VA: 0x29B6E6C
	private void OnReportCheatSent(UiReportCheatSentContext ctx) { }

	// RVA: 0x29B6F68 Offset: 0x29B6F68 VA: 0x29B6F68
	public void RefreshData(Player player, int infoType) { }

	// RVA: 0x29B713C Offset: 0x29B713C VA: 0x29B713C
	private void UpdateInfoData(UILabel infoTxt, Player player, int index) { }

	// RVA: 0x29B78F0 Offset: 0x29B78F0 VA: 0x29B78F0
	private void OnKDChange(int kill, int dead) { }

	// RVA: 0x29B7880 Offset: 0x29B7880 VA: 0x29B7880
	private void OnAssistCountChange(int assistCount) { }

	// RVA: 0x29B7974 Offset: 0x29B7974 VA: 0x29B7974 Slot: 58
	protected virtual void OnKillChange(int kill) { }

	// RVA: 0x29B79E4 Offset: 0x29B79E4 VA: 0x29B79E4 Slot: 59
	protected virtual void OnDeadChange(int dead) { }

	// RVA: 0x29B7A54 Offset: 0x29B7A54 VA: 0x29B7A54 Slot: 60
	protected virtual void OnDamageChange(uint damage) { }

	// RVA: 0x29B7AC4 Offset: 0x29B7AC4 VA: 0x29B7AC4 Slot: 61
	protected virtual void OnFootballScoreChange(int goal) { }

	// RVA: 0x29B7B28 Offset: 0x29B7B28 VA: 0x29B7B28
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x29B50E4 Offset: 0x29B50E4 VA: 0x29B50E4
	private void InitSkill() { }

	// RVA: 0x29B6858 Offset: 0x29B6858 VA: 0x29B6858
	protected void SetSkillData(Player player) { }

	// RVA: 0x29B66E4 Offset: 0x29B66E4 VA: 0x29B66E4
	protected void UpdatePlayerActiveSkillData(Player player) { }

	// RVA: 0x29B61BC Offset: 0x29B61BC VA: 0x29B61BC
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x29B7D2C Offset: 0x29B7D2C VA: 0x29B7D2C
	public void .ctor() { }

	// RVA: 0x29B7DB4 Offset: 0x29B7DB4 VA: 0x29B7DB4
	public void <>iFixBaseProxy_OnUIInit() { }
}
