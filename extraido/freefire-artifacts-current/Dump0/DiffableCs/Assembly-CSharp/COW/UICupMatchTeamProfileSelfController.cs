// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamProfileSelfController : UICupMatchTeamProfileController, IUIModelDataChangeObserver // TypeDefIndex: 16388
{

	// Fields
	private UIModelCupMatch m_ModelCupMatch; // 0xD8
	private UICupMatchMemberReviewPopupController m_MemberReviewPopupCtrl; // 0xE0
	public Action SignUpPopupWndCancelAction; // 0xE8

	// Methods

	// RVA: 0x1D72880 Offset: 0x1D72880 VA: 0x1D72880
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D728C0 Offset: 0x1D728C0 VA: 0x1D728C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D72CD0 Offset: 0x1D72CD0 VA: 0x1D72CD0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D72D40 Offset: 0x1D72D40 VA: 0x1D72D40
	public void SetViewData(int cupMatchKey) { }

	// RVA: 0x1D72EEC Offset: 0x1D72EEC VA: 0x1D72EEC
	public void UpdateTeamInfoView() { }

	// RVA: 0x1D7354C Offset: 0x1D7354C VA: 0x1D7354C
	public void UpdateTeamMemberView() { }

	// RVA: 0x1D734CC Offset: 0x1D734CC VA: 0x1D734CC
	private void UpdateTicketInfo() { }

	// RVA: 0x1D738A4 Offset: 0x1D738A4 VA: 0x1D738A4
	private void ShowCreateTeamGuide() { }

	// RVA: 0x1D737E4 Offset: 0x1D737E4 VA: 0x1D737E4
	private void UpdateInvitationRedTips() { }

	// RVA: 0x1D7375C Offset: 0x1D7375C VA: 0x1D7375C
	private void UpdateApplicationRedTips() { }

	// RVA: 0x1D73AB0 Offset: 0x1D73AB0 VA: 0x1D73AB0
	private void OnExitTeam() { }

	// RVA: 0x1D73F64 Offset: 0x1D73F64 VA: 0x1D73F64
	private void OnCreateTeamClick() { }

	// RVA: 0x1D741E4 Offset: 0x1D741E4 VA: 0x1D741E4
	private void OnBtnChatRecruitClick() { }

	// RVA: 0x1D7429C Offset: 0x1D7429C VA: 0x1D7429C
	private void OnJoinTeamClick() { }

	// RVA: 0x1D744F4 Offset: 0x1D744F4 VA: 0x1D744F4
	private void OnRecruit() { }

	// RVA: 0x1D746A4 Offset: 0x1D746A4 VA: 0x1D746A4
	private void OnTeamInfoRefresh() { }

	// RVA: 0x1D72DC0 Offset: 0x1D72DC0 VA: 0x1D72DC0
	private void RequestData() { }

	// RVA: 0x1D74974 Offset: 0x1D74974 VA: 0x1D74974 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D75104 Offset: 0x1D75104 VA: 0x1D75104 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D7518C Offset: 0x1D7518C VA: 0x1D7518C
	public void ShowMembers() { }

	// RVA: 0x1D751E4 Offset: 0x1D751E4 VA: 0x1D751E4
	private void ShowInvite() { }

	// RVA: 0x1D753E8 Offset: 0x1D753E8 VA: 0x1D753E8
	private void ShowApplyAndInvite() { }

	// RVA: 0x1D755E8 Offset: 0x1D755E8 VA: 0x1D755E8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D75670 Offset: 0x1D75670 VA: 0x1D75670
	private void <OnExitTeam>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x1D756F4 Offset: 0x1D756F4 VA: 0x1D756F4
	private void <OnTeamInfoRefresh>b__18_0() { }

	// RVA: 0x1D75770 Offset: 0x1D75770 VA: 0x1D75770
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D75774 Offset: 0x1D75774 VA: 0x1D75774
	public void <>iFixBaseProxy_OnUIDestory() { }
}
