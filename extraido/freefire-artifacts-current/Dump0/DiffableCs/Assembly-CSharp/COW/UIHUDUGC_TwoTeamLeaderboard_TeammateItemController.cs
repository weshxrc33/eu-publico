// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_TwoTeamLeaderboard_TeammateItemController : UIHUDUGC_BaseLeaderboard_TeammateItemController // TypeDefIndex: 19689
{

	// Fields
	private UIHUDUGC_TwoTeamLeaderboard_TeammateItemView m_View; // 0xD0
	private Dictionary<int, UILabel> m_LabelDict; // 0xD8
	private List<UILabel> m_CustomLabelList; // 0xE0

	// Methods

	// RVA: 0x2CEBFAC Offset: 0x2CEBFAC VA: 0x2CEBFAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CEC058 Offset: 0x2CEC058 VA: 0x2CEC058 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CEB0F0 Offset: 0x2CEB0F0 VA: 0x2CEB0F0
	public void SetViewData(List<int> scoreTypes) { }

	// RVA: 0x2CEB3F4 Offset: 0x2CEB3F4 VA: 0x2CEB3F4
	public void SetViewDataByCustomScore(int infoTypeCount) { }

	// RVA: 0x2CEC1F4 Offset: 0x2CEC1F4 VA: 0x2CEC1F4 Slot: 65
	protected override void ShowProfileInfo(BaseProfileInfo profileInfo) { }

	// RVA: 0x2CEC5B4 Offset: 0x2CEC5B4 VA: 0x2CEC5B4 Slot: 64
	protected override void SetSelf(bool isSelf) { }

	// RVA: 0x2CEC65C Offset: 0x2CEC65C VA: 0x2CEC65C Slot: 66
	public override void RefreshInfo(MDDIIONCGLL infoType) { }

	// RVA: 0x2CEC778 Offset: 0x2CEC778 VA: 0x2CEC778 Slot: 67
	public override void RefreshAllInfo() { }

	// RVA: 0x2CEBAA0 Offset: 0x2CEBAA0 VA: 0x2CEBAA0
	public void RefreshAllCustomInfo(List<object> customScore) { }

	// RVA: 0x2CEC950 Offset: 0x2CEC950 VA: 0x2CEC950
	public void .ctor() { }

	// RVA: 0x2CECA30 Offset: 0x2CECA30 VA: 0x2CECA30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2CECA38 Offset: 0x2CECA38 VA: 0x2CECA38
	public void <>iFixBaseProxy_ShowProfileInfo(BaseProfileInfo P0) { }

	// RVA: 0x2CECA40 Offset: 0x2CECA40 VA: 0x2CECA40
	public void <>iFixBaseProxy_SetSelf(bool P0) { }

	// RVA: 0x2CECA48 Offset: 0x2CECA48 VA: 0x2CECA48
	public void <>iFixBaseProxy_RefreshInfo(MDDIIONCGLL P0) { }

	// RVA: 0x2CECA50 Offset: 0x2CECA50 VA: 0x2CECA50
	public void <>iFixBaseProxy_RefreshAllInfo() { }
}
