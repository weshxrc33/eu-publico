// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_TwoTeamLeaderboardControllerV2 : UIHUDUGC_InternalHudController // TypeDefIndex: 19687
{

	// Fields
	private static int LEFT_INDEX; // 0x0
	private static int RIGHT_INDEX; // 0x4
	protected UserControlHandler m_UserControl; // 0xC8
	protected bool m_OriginInputState; // 0xD0
	private UIHUDUGC_TwoTeamLeaderboardView m_View; // 0xD8
	private UGCTwoTeamLeaderboardHudV2RepItem m_ViewData; // 0xE0
	private UIHUDUGC_TwoTeamLeaderboard_TeamItemController[] m_Teams; // 0xE8

	// Methods

	// RVA: 0x2CE8B40 Offset: 0x2CE8B40 VA: 0x2CE8B40
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CE8BEC Offset: 0x2CE8BEC VA: 0x2CE8BEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CE8F28 Offset: 0x2CE8F28 VA: 0x2CE8F28 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2CE8FBC Offset: 0x2CE8FBC VA: 0x2CE8FBC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2CE92BC Offset: 0x2CE92BC VA: 0x2CE92BC Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2CE9614 Offset: 0x2CE9614 VA: 0x2CE9614 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2CE96A4 Offset: 0x2CE96A4 VA: 0x2CE96A4
	private void OnSpaceBtnClick() { }

	// RVA: 0x2CE9914 Offset: 0x2CE9914 VA: 0x2CE9914
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2CE9984 Offset: 0x2CE9984 VA: 0x2CE9984
	private void OnLeftTeamScoreChanged(int cur) { }

	// RVA: 0x2CE9A24 Offset: 0x2CE9A24 VA: 0x2CE9A24
	private void OnRightTeamScoreChanged(int cur) { }

	// RVA: 0x2CE9AC4 Offset: 0x2CE9AC4 VA: 0x2CE9AC4
	private void OnLeftPlayerArrayChanged(List<object> cur) { }

	// RVA: 0x2CE9E94 Offset: 0x2CE9E94 VA: 0x2CE9E94
	private void OnRightPlayerArrayChanged(List<object> cur) { }

	// RVA: 0x2CE9F6C Offset: 0x2CE9F6C VA: 0x2CE9F6C
	private void OnScoreTypeNamesChanged(List<object> cur) { }

	// RVA: 0x2CEA078 Offset: 0x2CEA078 VA: 0x2CEA078
	private void OnLeftScoreContentChanged(List<object> cur) { }

	// RVA: 0x2CEA150 Offset: 0x2CEA150 VA: 0x2CEA150
	private void OnRightScoreContentChanged(List<object> cur) { }

	// RVA: 0x2CE9B9C Offset: 0x2CE9B9C VA: 0x2CE9B9C
	private void RefreshTeamCustomPlayerScores(bool refreshScoreOnly, int teamUIIndex, Transform teamParent, List<object> playerList, List<object> scoreContent) { }

	// RVA: 0x2CEA9C8 Offset: 0x2CEA9C8 VA: 0x2CEA9C8
	public void .ctor() { }

	// RVA: 0x2CEAA38 Offset: 0x2CEAA38 VA: 0x2CEAA38
	private static void .cctor() { }

	// RVA: 0x2CEAA8C Offset: 0x2CEAA8C VA: 0x2CEAA8C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2CEAA94 Offset: 0x2CEAA94 VA: 0x2CEAA94
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2CEAA9C Offset: 0x2CEAA9C VA: 0x2CEAA9C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2CEAAA4 Offset: 0x2CEAAA4 VA: 0x2CEAAA4
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2CEAAAC Offset: 0x2CEAAAC VA: 0x2CEAAAC
	public void <>iFixBaseProxy_DestroyEntity() { }
}
