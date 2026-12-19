// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_SingleLeaderboard_ItemController : UIHUDUGC_BaseLeaderboard_TeammateItemController // TypeDefIndex: 19670
{

	// Fields
	private UIHUDUGC_SingleLeaderboard_ItemView m_View; // 0xD0
	private List<int> m_ScoreTypes; // 0xD8
	private Dictionary<int, UILabel> m_LabelDict; // 0xE0

	// Methods

	// RVA: 0x2CB32D8 Offset: 0x2CB32D8 VA: 0x2CB32D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CB3384 Offset: 0x2CB3384 VA: 0x2CB3384 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CB353C Offset: 0x2CB353C VA: 0x2CB353C
	public void SetScoreType(List<int> scoreTypes) { }

	// RVA: 0x2CB3838 Offset: 0x2CB3838 VA: 0x2CB3838 Slot: 65
	protected override void ShowProfileInfo(BaseProfileInfo profileInfo) { }

	// RVA: 0x2CB3BA0 Offset: 0x2CB3BA0 VA: 0x2CB3BA0 Slot: 67
	public override void RefreshAllInfo() { }

	// RVA: 0x2CB3D78 Offset: 0x2CB3D78 VA: 0x2CB3D78
	public void SetTeamRank(int rank) { }

	// RVA: 0x2CB3EE4 Offset: 0x2CB3EE4 VA: 0x2CB3EE4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2CB4060 Offset: 0x2CB4060 VA: 0x2CB4060 Slot: 64
	protected override void SetSelf(bool isSelf) { }

	// RVA: 0x2CB4108 Offset: 0x2CB4108 VA: 0x2CB4108
	public void .ctor() { }

	// RVA: 0x2CB4194 Offset: 0x2CB4194 VA: 0x2CB4194
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2CB419C Offset: 0x2CB419C VA: 0x2CB419C
	public void <>iFixBaseProxy_ShowProfileInfo(BaseProfileInfo P0) { }

	// RVA: 0x2CB41A4 Offset: 0x2CB41A4 VA: 0x2CB41A4
	public void <>iFixBaseProxy_RefreshAllInfo() { }

	// RVA: 0x2CB41AC Offset: 0x2CB41AC VA: 0x2CB41AC
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x2CB41B4 Offset: 0x2CB41B4 VA: 0x2CB41B4
	public void <>iFixBaseProxy_SetSelf(bool P0) { }
}
