// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSSOLeaderboardItemController : UIBaseController // TypeDefIndex: 16328
{

	// Fields
	private UIHudCSSOLeaderboardItemView m_View; // 0xB0
	private UIModelMatch m_ModelMatch; // 0xB8
	private byte m_TeamID; // 0xC0
	private byte m_LastRoundTeamID; // 0xC1
	private List<UILabel> m_NameList; // 0xC8
	private List<UILabel> m_KillNumList; // 0xD0
	private int m_Index; // 0xD8
	private uint m_DelayCallID; // 0xDC
	private uint m_AnimDelayCallID; // 0xE0
	private bool m_ShowNormalMatch; // 0xE4
	private bool m_ShowSpecialMatch; // 0xE5
	private Color m_BGBaseColor; // 0xE8

	// Methods

	// RVA: 0x1D3C7BC Offset: 0x1D3C7BC VA: 0x1D3C7BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D3C860 Offset: 0x1D3C860 VA: 0x1D3C860 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D3CF40 Offset: 0x1D3CF40 VA: 0x1D3CF40 Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(0)]
	// RVA: 0x1D3BD1C Offset: 0x1D3BD1C VA: 0x1D3BD1C
	public void SetDataInfo(byte lastRoundTeamID, byte teamID, int index) { }

	[IDTag(1)]
	// RVA: 0x1D3BEFC Offset: 0x1D3BEFC VA: 0x1D3BEFC
	public void SetDataInfo(byte teamID, int index) { }

	// RVA: 0x1D3BFB4 Offset: 0x1D3BFB4 VA: 0x1D3BFB4
	public void SetMatchInfo(bool showNormalMatch, bool showSpecialMatch, bool showImmediately = false) { }

	// RVA: 0x1D3D148 Offset: 0x1D3D148 VA: 0x1D3D148
	private void RefreshPlayersInfo(byte teamID) { }

	// RVA: 0x1D3DE4C Offset: 0x1D3DE4C VA: 0x1D3DE4C
	private string PlayerKDAString(GDOBFJAHNPH killInfo) { }

	// RVA: 0x1D3DD00 Offset: 0x1D3DD00 VA: 0x1D3DD00
	private void RefreshBattleResult() { }

	// RVA: 0x1D3DFB8 Offset: 0x1D3DFB8 VA: 0x1D3DFB8
	private void HideBattleResult() { }

	// RVA: 0x1D3E040 Offset: 0x1D3E040 VA: 0x1D3E040
	private void PlayAnim() { }

	// RVA: 0x1D3E200 Offset: 0x1D3E200 VA: 0x1D3E200
	private void OnAnimFinish() { }

	// RVA: 0x1D3E260 Offset: 0x1D3E260 VA: 0x1D3E260
	private void RefreshRankChange() { }

	// RVA: 0x1D3DC78 Offset: 0x1D3DC78 VA: 0x1D3DC78
	private void RefreshEliminateState(byte teamID) { }

	// RVA: 0x1D3DAFC Offset: 0x1D3DAFC VA: 0x1D3DAFC
	private bool IsLastRoundEliminate(byte teamID) { }

	// RVA: 0x1D3D63C Offset: 0x1D3D63C VA: 0x1D3D63C
	private void RefreshTeamInfoView(byte teamID) { }

	// RVA: 0x1D3D70C Offset: 0x1D3D70C VA: 0x1D3D70C
	private void RefreshIndex() { }

	// RVA: 0x1D3DDA0 Offset: 0x1D3DDA0 VA: 0x1D3DDA0
	private void RefreshMatchInfo() { }

	// RVA: 0x1D3D8D0 Offset: 0x1D3D8D0 VA: 0x1D3D8D0
	private void RefreshBGColor(byte teamID) { }

	// RVA: 0x1D3D040 Offset: 0x1D3D040 VA: 0x1D3D040
	private void RefreshTeamName(byte teamID) { }

	// RVA: 0x1D3E40C Offset: 0x1D3E40C VA: 0x1D3E40C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D3E494 Offset: 0x1D3E494 VA: 0x1D3E494
	private void <SetDataInfo>b__15_0() { }

	[CompilerGenerated]
	// RVA: 0x1D3E498 Offset: 0x1D3E498 VA: 0x1D3E498
	private void <PlayAnim>b__22_0() { }

	// RVA: 0x1D3E4F0 Offset: 0x1D3E4F0 VA: 0x1D3E4F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D3E4F8 Offset: 0x1D3E4F8 VA: 0x1D3E4F8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
