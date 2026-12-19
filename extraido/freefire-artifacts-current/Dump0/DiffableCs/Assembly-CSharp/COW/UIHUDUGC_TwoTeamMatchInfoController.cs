// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_TwoTeamMatchInfoController : UIHUDUGC_InternalHudController // TypeDefIndex: 19690
{

	// Fields
	private UIHUDUGC_TwoTeamMatchInfoView m_View; // 0xC8
	private UGCTwoTeamMatchInfoHudRepItem m_ViewData; // 0xD0
	private Color Blue; // 0xD8
	private Color Red; // 0xE8

	// Methods

	// RVA: 0x2CECA58 Offset: 0x2CECA58 VA: 0x2CECA58
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CECB04 Offset: 0x2CECB04 VA: 0x2CECB04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CECCA0 Offset: 0x2CECCA0 VA: 0x2CECCA0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2CECD20 Offset: 0x2CECD20 VA: 0x2CECD20 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2CED0C0 Offset: 0x2CED0C0 VA: 0x2CED0C0 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2CED150 Offset: 0x2CED150 VA: 0x2CED150
	private void ShowTeammateState(UIGrid grid, int alive, int dead, int knockDown, int flag) { }

	// RVA: 0x2CED4FC Offset: 0x2CED4FC VA: 0x2CED4FC
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2CED56C Offset: 0x2CED56C VA: 0x2CED56C
	private void OnShowTeamScoreChanged(bool cur) { }

	// RVA: 0x2CED654 Offset: 0x2CED654 VA: 0x2CED654
	private void OnLeftTeamScoreChanged(int cur) { }

	// RVA: 0x2CED6F4 Offset: 0x2CED6F4 VA: 0x2CED6F4
	private void OnRightTeamScoreChanged(int cur) { }

	// RVA: 0x2CED794 Offset: 0x2CED794 VA: 0x2CED794
	private void OnShowTeammateStateChanged(bool cur) { }

	// RVA: 0x2CED8B4 Offset: 0x2CED8B4 VA: 0x2CED8B4
	private void OnLeftTeammateStateArrayChanged(List<object> cur) { }

	// RVA: 0x2CEDB34 Offset: 0x2CEDB34 VA: 0x2CEDB34
	private void OnRightTeammateStateArrayChanged(List<object> cur) { }

	// RVA: 0x2CEDDB4 Offset: 0x2CEDDB4 VA: 0x2CEDDB4
	private void OnLeftTeammateFlagCountChanged(int cur) { }

	// RVA: 0x2CEDE28 Offset: 0x2CEDE28 VA: 0x2CEDE28
	private void OnRightTeammateFlagCountChanged(int cur) { }

	// RVA: 0x2CEDE9C Offset: 0x2CEDE9C VA: 0x2CEDE9C
	public void .ctor() { }

	// RVA: 0x2CEDEBC Offset: 0x2CEDEBC VA: 0x2CEDEBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2CEDEC4 Offset: 0x2CEDEC4 VA: 0x2CEDEC4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2CEDECC Offset: 0x2CEDECC VA: 0x2CEDECC
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2CEDED4 Offset: 0x2CEDED4 VA: 0x2CEDED4
	public void <>iFixBaseProxy_DestroyEntity() { }
}
