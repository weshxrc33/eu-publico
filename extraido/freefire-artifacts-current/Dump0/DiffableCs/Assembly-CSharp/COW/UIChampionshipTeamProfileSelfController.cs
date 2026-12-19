// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamProfileSelfController : UIChampionshipTeamProfileController, IUIModelDataChangeObserver // TypeDefIndex: 16185
{

	// Fields
	private const string TabApply = "TabApply";
	private const string TabInvite = "TabInvite";
	private UIChampionshipTeamProfileView m_View; // 0xF0
	private UIModelChampionship m_ModelChampionship; // 0xF8
	private StandardTabItemViewData m_SelectedTab; // 0x100
	private UIChampionshipMemberReviewPopupController m_MemberReviewPopupCtrl; // 0x108
	public Action SignUpPopupWndCancelAction; // 0x110

	// Methods

	// RVA: 0x1C76260 Offset: 0x1C76260 VA: 0x1C76260
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C762A0 Offset: 0x1C762A0 VA: 0x1C762A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C76998 Offset: 0x1C76998 VA: 0x1C76998 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C76A08 Offset: 0x1C76A08 VA: 0x1C76A08
	public void SetViewData(uint championshipType) { }

	// RVA: 0x1C76A6C Offset: 0x1C76A6C VA: 0x1C76A6C
	public void UpdateTeamInfoView() { }

	// RVA: 0x1C770C0 Offset: 0x1C770C0 VA: 0x1C770C0
	public void UpdateTeamMemberView() { }

	// RVA: 0x1C772E4 Offset: 0x1C772E4 VA: 0x1C772E4
	private void OnExitTeam() { }

	// RVA: 0x1C775BC Offset: 0x1C775BC VA: 0x1C775BC
	private void OnCreateTeamClick() { }

	// RVA: 0x1C778B0 Offset: 0x1C778B0 VA: 0x1C778B0
	private void OnBtnChatRecruitClick() { }

	// RVA: 0x1C77968 Offset: 0x1C77968 VA: 0x1C77968
	private void OnJoinTeamOnlick() { }

	// RVA: 0x1C77C04 Offset: 0x1C77C04 VA: 0x1C77C04
	private void OnRecruit() { }

	// RVA: 0x1C77D14 Offset: 0x1C77D14 VA: 0x1C77D14
	private void OnRecourdDetail() { }

	// RVA: 0x1C77E68 Offset: 0x1C77E68 VA: 0x1C77E68
	private void OnTeamInfoRefresh() { }

	// RVA: 0x1C767EC Offset: 0x1C767EC VA: 0x1C767EC
	private void RequestData() { }

	// RVA: 0x1C78130 Offset: 0x1C78130 VA: 0x1C78130 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C78C38 Offset: 0x1C78C38 VA: 0x1C78C38 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C78CC0 Offset: 0x1C78CC0 VA: 0x1C78CC0
	public void ShowMembers() { }

	// RVA: 0x1C78D24 Offset: 0x1C78D24 VA: 0x1C78D24
	public void ShowRecord() { }

	// RVA: 0x1C78DA4 Offset: 0x1C78DA4 VA: 0x1C78DA4
	private void ShowInvite() { }

	// RVA: 0x1C78F90 Offset: 0x1C78F90 VA: 0x1C78F90
	private void ShowApplyAndInvite() { }

	// RVA: 0x1C79190 Offset: 0x1C79190 VA: 0x1C79190
	public void ShowCreateTeamWnd() { }

	// RVA: 0x1C7899C Offset: 0x1C7899C VA: 0x1C7899C
	private void ShowCreateTeamGuide() { }

	// RVA: 0x1C792A0 Offset: 0x1C792A0 VA: 0x1C792A0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1C792A4 Offset: 0x1C792A4 VA: 0x1C792A4
	private void <OnExitTeam>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x1C7931C Offset: 0x1C7931C VA: 0x1C7931C
	private void <OnTeamInfoRefresh>b__19_0() { }

	// RVA: 0x1C79398 Offset: 0x1C79398 VA: 0x1C79398
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C7939C Offset: 0x1C7939C VA: 0x1C7939C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
