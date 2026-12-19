// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamProfileOtherController : UICupMatchTeamProfileController, IUIModelDataChangeObserver // TypeDefIndex: 16387
{

	// Fields
	private ulong m_TeamID; // 0xD8
	private CupTeamInfo m_TeamInfo; // 0xE0
	private List<UIModelCupMatch.AccountInfoBasicWithCupInfo> m_TeamMemberInfo; // 0xE8
	private UIModelCupMatch m_ModelCupMatch; // 0xF0

	// Methods

	// RVA: 0x1D71E9C Offset: 0x1D71E9C VA: 0x1D71E9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D71EDC Offset: 0x1D71EDC VA: 0x1D71EDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D71FE0 Offset: 0x1D71FE0 VA: 0x1D71FE0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D72050 Offset: 0x1D72050 VA: 0x1D72050
	public void SetViewData(uint teamID, int key) { }

	// RVA: 0x1D7215C Offset: 0x1D7215C VA: 0x1D7215C
	private void UpdateTeamInfoView() { }

	// RVA: 0x1D721C4 Offset: 0x1D721C4 VA: 0x1D721C4
	private void UpdateTeamMemberView() { }

	// RVA: 0x1D72388 Offset: 0x1D72388 VA: 0x1D72388
	public void SetBtnStatus() { }

	// RVA: 0x1D7246C Offset: 0x1D7246C VA: 0x1D7246C
	public void ShowMembers() { }

	// RVA: 0x1D720D0 Offset: 0x1D720D0 VA: 0x1D720D0
	private void RequestData() { }

	// RVA: 0x1D724E0 Offset: 0x1D724E0 VA: 0x1D724E0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D72768 Offset: 0x1D72768 VA: 0x1D72768 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D727EC Offset: 0x1D727EC VA: 0x1D727EC
	public void .ctor() { }

	// RVA: 0x1D72874 Offset: 0x1D72874 VA: 0x1D72874
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D72878 Offset: 0x1D72878 VA: 0x1D72878
	public void <>iFixBaseProxy_OnUIDestory() { }
}
