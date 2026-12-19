// Dll : Assembly-CSharp.dll
// Namespace: COW
internal abstract class UIHUDUGC_BaseLeaderboardController : UIHUDUGC_InternalHudController // TypeDefIndex: 19554
{

	// Fields
	protected UGCScoreBlackboard m_ScoreBlackboard; // 0xC8
	protected UserControlHandler m_UserControl; // 0xD0
	protected bool m_OriginInputState; // 0xD8
	protected uint m_SelfTeamIndex; // 0xDC
	private float m_LastUpateTime; // 0xE0

	// Methods

	// RVA: 0x2C3189C Offset: 0x2C3189C VA: 0x2C3189C Slot: 26
	protected override void OnUIInit() { }

	//  Slot: 60
	protected abstract void InitView();

	//  Slot: 61
	protected abstract UIHUDUGC_BaseLeaderboard_TeammateItemController CreateTeammateItem(Player player);

	//  Slot: 62
	protected abstract UIHUDUGC_BaseLeaderboard_TeammateItemController FindTeammateItem(HMGPJFPFGNN playerId);

	//  Slot: 63
	protected abstract UIHUDUGC_BaseLeaderboard_TeamItemController GetTeamItem(int teamIndex);

	// RVA: 0x2C31BDC Offset: 0x2C31BDC VA: 0x2C31BDC Slot: 64
	protected virtual void InitViewData() { }

	// RVA: 0x2C31C38 Offset: 0x2C31C38 VA: 0x2C31C38 Slot: 65
	protected virtual void UpdateAllTeammateItemInfo() { }

	// RVA: 0x2C31C94 Offset: 0x2C31C94 VA: 0x2C31C94 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2C31D70 Offset: 0x2C31D70 VA: 0x2C31D70 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C31E04 Offset: 0x2C31E04 VA: 0x2C31E04
	private void Update() { }

	// RVA: 0x2C31EA4 Offset: 0x2C31EA4 VA: 0x2C31EA4
	protected UIHUDUGC_BaseLeaderboard_TeammateItemController AddTeammateItem(Player player) { }

	// RVA: 0x2C32010 Offset: 0x2C32010 VA: 0x2C32010
	protected int ConvertToPlayerID(object player) { }

	// RVA: 0x2C320A0 Offset: 0x2C320A0 VA: 0x2C320A0
	private void OnAddPlayer(GEvent param) { }

	// RVA: 0x2C32230 Offset: 0x2C32230 VA: 0x2C32230
	protected void .ctor() { }

	// RVA: 0x2C32238 Offset: 0x2C32238 VA: 0x2C32238
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C32240 Offset: 0x2C32240 VA: 0x2C32240
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2C32248 Offset: 0x2C32248 VA: 0x2C32248
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
