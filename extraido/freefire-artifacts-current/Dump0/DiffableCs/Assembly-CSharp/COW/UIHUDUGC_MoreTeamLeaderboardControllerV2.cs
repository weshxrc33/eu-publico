// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_MoreTeamLeaderboardControllerV2 : UIHUDUGC_InternalHudController // TypeDefIndex: 19622
{

	// Fields
	protected UserControlHandler m_UserControl; // 0xC8
	protected bool m_OriginInputState; // 0xD0
	private UIHUDUGC_MoreTeamLeaderboardView m_View; // 0xD8
	private UGCMoreTeamLeaderboardHudV2RepItem m_ViewData; // 0xE0
	private List<UIHUDUGC_MoreTeamLeaderboard_TeamItemController> m_Teams; // 0xE8
	protected int m_SelfTeamUIIndex; // 0xF0

	// Methods

	// RVA: 0x2C7D6D4 Offset: 0x2C7D6D4 VA: 0x2C7D6D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C7D780 Offset: 0x2C7D780 VA: 0x2C7D780 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C7DB20 Offset: 0x2C7DB20 VA: 0x2C7DB20 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C7DBB4 Offset: 0x2C7DBB4 VA: 0x2C7DBB4 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C7DEB0 Offset: 0x2C7DEB0 VA: 0x2C7DEB0 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C7DF40 Offset: 0x2C7DF40 VA: 0x2C7DF40 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2C7E6A0 Offset: 0x2C7E6A0 VA: 0x2C7E6A0
	private void PostTeamTableReposition() { }

	// RVA: 0x2C7E828 Offset: 0x2C7E828 VA: 0x2C7E828
	private void OnSpaceBtnClick() { }

	// RVA: 0x2C7EA98 Offset: 0x2C7EA98 VA: 0x2C7EA98
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2C7EB08 Offset: 0x2C7EB08 VA: 0x2C7EB08
	private void OnPlayersChanged(List<object> cur) { }

	// RVA: 0x2C7EB70 Offset: 0x2C7EB70 VA: 0x2C7EB70
	private void OnRanksChanged(List<object> cur) { }

	// RVA: 0x2C7EE88 Offset: 0x2C7EE88 VA: 0x2C7EE88
	private void OnTotalScoresChanged(List<object> cur) { }

	// RVA: 0x2C7EFDC Offset: 0x2C7EFDC VA: 0x2C7EFDC
	private void OnScoresChanged(List<object> cur) { }

	// RVA: 0x2C7F374 Offset: 0x2C7F374 VA: 0x2C7F374
	private void OnColorsChanged(List<object> cur) { }

	// RVA: 0x2C7F4CC Offset: 0x2C7F4CC VA: 0x2C7F4CC
	private void OnScoreTypeNamesChanged(List<object> cur) { }

	// RVA: 0x2C7E038 Offset: 0x2C7E038 VA: 0x2C7E038
	private void RefreshAll() { }

	// RVA: 0x2C7F044 Offset: 0x2C7F044 VA: 0x2C7F044
	private void RefreshScoresOnly() { }

	// RVA: 0x2C7FDC0 Offset: 0x2C7FDC0 VA: 0x2C7FDC0
	private void UpdateSelfTeamUIIndex() { }

	// RVA: 0x2C7ECC4 Offset: 0x2C7ECC4 VA: 0x2C7ECC4
	private int ConvertObjectToInt(object source) { }

	// RVA: 0x2C80304 Offset: 0x2C80304 VA: 0x2C80304
	private void Reposition() { }

	// RVA: 0x2C80384 Offset: 0x2C80384 VA: 0x2C80384
	public void .ctor() { }

	// RVA: 0x2C80410 Offset: 0x2C80410 VA: 0x2C80410
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C80418 Offset: 0x2C80418 VA: 0x2C80418
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2C80420 Offset: 0x2C80420 VA: 0x2C80420
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C80428 Offset: 0x2C80428 VA: 0x2C80428
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2C80430 Offset: 0x2C80430 VA: 0x2C80430
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
