// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_MoreTeamLeaderboard_TeammateItemController : UIHUDUGC_BaseLeaderboard_TeammateItemController // TypeDefIndex: 19624
{

	// Fields
	private UIHUDUGC_MoreTeamLeaderboard_TeammateItemView m_View; // 0xD0
	private List<int> m_ScoreTypes; // 0xD8
	private Dictionary<int, UILabel> m_LabelDict; // 0xE0
	private List<UILabel> m_CustomLabelList; // 0xE8

	// Methods

	// RVA: 0x2C81844 Offset: 0x2C81844 VA: 0x2C81844
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C818F0 Offset: 0x2C818F0 VA: 0x2C818F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C80724 Offset: 0x2C80724 VA: 0x2C80724
	public void SetViewData(List<int> scoreTypes) { }

	// RVA: 0x2C80A60 Offset: 0x2C80A60 VA: 0x2C80A60
	public void SetViewDataByCustomScore(int infoTypeCount) { }

	// RVA: 0x2C81A8C Offset: 0x2C81A8C VA: 0x2C81A8C Slot: 65
	protected override void ShowProfileInfo(BaseProfileInfo profileInfo) { }

	// RVA: 0x2C81E4C Offset: 0x2C81E4C VA: 0x2C81E4C Slot: 64
	protected override void SetSelf(bool isSelf) { }

	// RVA: 0x2C81EF4 Offset: 0x2C81EF4 VA: 0x2C81EF4 Slot: 66
	public override void RefreshInfo(MDDIIONCGLL infoType) { }

	// RVA: 0x2C82010 Offset: 0x2C82010 VA: 0x2C82010 Slot: 67
	public override void RefreshAllInfo() { }

	// RVA: 0x2C8110C Offset: 0x2C8110C VA: 0x2C8110C
	public void RefreshAllCustomInfo(List<object> customScore) { }

	// RVA: 0x2C82228 Offset: 0x2C82228 VA: 0x2C82228
	public void .ctor() { }

	// RVA: 0x2C82308 Offset: 0x2C82308 VA: 0x2C82308
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C82310 Offset: 0x2C82310 VA: 0x2C82310
	public void <>iFixBaseProxy_ShowProfileInfo(BaseProfileInfo P0) { }

	// RVA: 0x2C82318 Offset: 0x2C82318 VA: 0x2C82318
	public void <>iFixBaseProxy_SetSelf(bool P0) { }

	// RVA: 0x2C82320 Offset: 0x2C82320 VA: 0x2C82320
	public void <>iFixBaseProxy_RefreshInfo(MDDIIONCGLL P0) { }

	// RVA: 0x2C82328 Offset: 0x2C82328 VA: 0x2C82328
	public void <>iFixBaseProxy_RefreshAllInfo() { }
}
