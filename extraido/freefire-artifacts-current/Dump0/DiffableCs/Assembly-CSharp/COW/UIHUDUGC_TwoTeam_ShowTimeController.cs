// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_TwoTeam_ShowTimeController : UIHUDUGC_InternalHudController // TypeDefIndex: 19697
{

	// Fields
	private UIHUDUGC_TwoTeam_ShowTimeView m_View; // 0xC8
	private UGCRoundResultShowTimeHudRepItem m_ViewData; // 0xD0
	private int m_PhaseEndTime; // 0xD8
	private int m_PhaseCountDown; // 0xDC
	private int m_LastTime; // 0xE0
	private uint m_DelayReturnBtnEnableID; // 0xE4

	// Methods

	// RVA: 0x2CF5440 Offset: 0x2CF5440 VA: 0x2CF5440
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CF54EC Offset: 0x2CF54EC VA: 0x2CF54EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CF57D8 Offset: 0x2CF57D8 VA: 0x2CF57D8 Slot: 45
	protected override void RefreshVisibility(bool move = false) { }

	// RVA: 0x2CF5928 Offset: 0x2CF5928 VA: 0x2CF5928 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2CF59FC Offset: 0x2CF59FC VA: 0x2CF59FC
	private void UpdatePhaseCountDown() { }

	// RVA: 0x2CF5CF0 Offset: 0x2CF5CF0 VA: 0x2CF5CF0
	private void Update() { }

	// RVA: 0x2CF5D68 Offset: 0x2CF5D68 VA: 0x2CF5D68
	private void OnReturnBtnClick() { }

	// RVA: 0x2CF5EE0 Offset: 0x2CF5EE0 VA: 0x2CF5EE0 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2CF6194 Offset: 0x2CF6194 VA: 0x2CF6194 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2CF6224 Offset: 0x2CF6224 VA: 0x2CF6224
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2CF6318 Offset: 0x2CF6318 VA: 0x2CF6318
	private void OnShowTimeTypeChanged(int cur) { }

	// RVA: 0x2CF63F8 Offset: 0x2CF63F8 VA: 0x2CF63F8
	private void OnPhaseEndTimeChanged(int cur) { }

	// RVA: 0x2CF65CC Offset: 0x2CF65CC VA: 0x2CF65CC
	private void OnShowTwoTeamScoreChanged(bool cur) { }

	// RVA: 0x2CF6648 Offset: 0x2CF6648 VA: 0x2CF6648
	private void OnLeftTeamScoreChanged(int cur) { }

	// RVA: 0x2CF66E8 Offset: 0x2CF66E8 VA: 0x2CF66E8
	private void OnRightTeamScoreChanged(int cur) { }

	// RVA: 0x2CF6788 Offset: 0x2CF6788 VA: 0x2CF6788
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2CF6790 Offset: 0x2CF6790 VA: 0x2CF6790
	private void <RefreshVisibility>b__9_0() { }

	// RVA: 0x2CF67D4 Offset: 0x2CF67D4 VA: 0x2CF67D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2CF67DC Offset: 0x2CF67DC VA: 0x2CF67DC
	public void <>iFixBaseProxy_RefreshVisibility(bool P0) { }

	// RVA: 0x2CF67E4 Offset: 0x2CF67E4 VA: 0x2CF67E4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2CF67EC Offset: 0x2CF67EC VA: 0x2CF67EC
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2CF67F4 Offset: 0x2CF67F4 VA: 0x2CF67F4
	public void <>iFixBaseProxy_DestroyEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ShowTimeEnum // TypeDefIndex: 19696
{

	// Fields
	public int value__; // 0x0
	public const UIHUDUGC_TwoTeam_ShowTimeController.ShowTimeEnum None = 0;
	public const UIHUDUGC_TwoTeam_ShowTimeController.ShowTimeEnum Victory = 1;
	public const UIHUDUGC_TwoTeam_ShowTimeController.ShowTimeEnum Defeated = 2;
	public const UIHUDUGC_TwoTeam_ShowTimeController.ShowTimeEnum Draw = 3;
	public const UIHUDUGC_TwoTeam_ShowTimeController.ShowTimeEnum Booyah = 4;
}
