// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamProfileOtherController : UIChampionshipTeamProfileController, IUIModelDataChangeObserver // TypeDefIndex: 16184
{

	// Fields
	private UIChampionshipTeamProfileView m_View; // 0xF0
	private ulong m_TeamID; // 0xF8
	private TeamInfo m_TeamInfo; // 0x100
	private TeamMemberListWithAccountInfo m_TeamMemberInfo; // 0x108
	private UIModelChampionship m_ModelChampionship; // 0x110
	private CSTeamMatchStatsHistoryRes m_TeamMatchStatsHisotryRes; // 0x118

	// Methods

	// RVA: 0x1C754F4 Offset: 0x1C754F4 VA: 0x1C754F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C75534 Offset: 0x1C75534 VA: 0x1C75534 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C757AC Offset: 0x1C757AC VA: 0x1C757AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C7581C Offset: 0x1C7581C VA: 0x1C7581C
	public void SetViewData(uint championshipType, uint teamID) { }

	// RVA: 0x1C75920 Offset: 0x1C75920 VA: 0x1C75920
	private void UpdateTeamInfoView() { }

	// RVA: 0x1C75988 Offset: 0x1C75988 VA: 0x1C75988
	private void UpdateTeamMemberView() { }

	// RVA: 0x1C75B88 Offset: 0x1C75B88 VA: 0x1C75B88
	public void SetBtnStatus() { }

	// RVA: 0x1C75C50 Offset: 0x1C75C50 VA: 0x1C75C50
	public void ShowMembers() { }

	// RVA: 0x1C75CD4 Offset: 0x1C75CD4 VA: 0x1C75CD4
	public void ShowRecord() { }

	// RVA: 0x1C75DBC Offset: 0x1C75DBC VA: 0x1C75DBC
	private void RecordDetail() { }

	// RVA: 0x1C7589C Offset: 0x1C7589C VA: 0x1C7589C
	private void RequestData() { }

	// RVA: 0x1C75EF0 Offset: 0x1C75EF0 VA: 0x1C75EF0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C761C8 Offset: 0x1C761C8 VA: 0x1C761C8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C76250 Offset: 0x1C76250 VA: 0x1C76250
	public void .ctor() { }

	// RVA: 0x1C76254 Offset: 0x1C76254 VA: 0x1C76254
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C76258 Offset: 0x1C76258 VA: 0x1C76258
	public void <>iFixBaseProxy_OnUIDestory() { }
}
