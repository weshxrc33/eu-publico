// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudRevivePointPosMarkInnerController : UIBaseController // TypeDefIndex: 21937
{

	// Fields
	private UIHudRevivePointPosMarkInnerView m_View; // 0xB0
	private UITimeLabelHelper m_TimeHelper; // 0xB8
	private UILabel m_TimerLabel; // 0xC0
	private UILabel m_DistanceLabel; // 0xC8
	private UILabel m_TeamInfoLabel; // 0xD0
	private UISprite m_Icon; // 0xD8
	private uint m_RevivePointId; // 0xE0
	private LevelRevivePoint m_CurrentRevivePoint; // 0xE8
	private CCFJENOCBDF m_CurrentState; // 0xF0
	private bool m_Advanced; // 0xF4
	private bool m_IsSoloRevivePoint; // 0xF5
	private bool m_ShowActivityNode; // 0xF6
	private bool m_IsFighting; // 0xF7
	private Color m_CurrentColor; // 0xF8
	private UIHudActivityRevivePointIconController m_ActivityNode; // 0x108

	// Properties
	public UILabel DistanceLabel { get; }

	// Methods

	// RVA: 0x3870AD0 Offset: 0x3870AD0 VA: 0x3870AD0
	public UILabel get_DistanceLabel() { }

	// RVA: 0x38710CC Offset: 0x38710CC VA: 0x38710CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3871180 Offset: 0x3871180 VA: 0x3871180 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38709F8 Offset: 0x38709F8 VA: 0x38709F8
	public void BindTarget(uint revivePointId, LevelRevivePoint revivePoint, CCFJENOCBDF state, bool advanced, bool isSoloRevivePoint) { }

	// RVA: 0x386FF5C Offset: 0x386FF5C VA: 0x386FF5C
	public void SetState(CCFJENOCBDF state) { }

	// RVA: 0x38700B4 Offset: 0x38700B4 VA: 0x38700B4
	public void SetTime(int time) { }

	// RVA: 0x38704B0 Offset: 0x38704B0 VA: 0x38704B0
	public void SetAdvanced(bool advanced) { }

	// RVA: 0x386EE00 Offset: 0x386EE00 VA: 0x386EE00
	public void UpdateTeam() { }

	// RVA: 0x38705E8 Offset: 0x38705E8 VA: 0x38705E8
	public void UpdateTimer() { }

	// RVA: 0x3870C08 Offset: 0x3870C08 VA: 0x3870C08
	public void SetDistanceLabelVisible(bool visible) { }

	// RVA: 0x3870B30 Offset: 0x3870B30 VA: 0x3870B30
	public void SetDistanceLabelText(int distance) { }

	// RVA: 0x386EA3C Offset: 0x386EA3C VA: 0x386EA3C
	public void RefreshActivityIcon() { }

	// RVA: 0x386DA78 Offset: 0x386DA78 VA: 0x386DA78
	public void ResetContent() { }

	// RVA: 0x3871EC0 Offset: 0x3871EC0 VA: 0x3871EC0
	private void RefreshTypeColors() { }

	// RVA: 0x3871454 Offset: 0x3871454 VA: 0x3871454
	private void RefreshState() { }

	// RVA: 0x3871C08 Offset: 0x3871C08 VA: 0x3871C08
	private void RefreshTeamInfo() { }

	// RVA: 0x3871970 Offset: 0x3871970 VA: 0x3871970
	private void UpdateFightingState() { }

	// RVA: 0x387190C Offset: 0x387190C VA: 0x387190C
	private bool IsCapturing() { }

	// RVA: 0x387229C Offset: 0x387229C VA: 0x387229C
	public void .ctor() { }

	// RVA: 0x3872324 Offset: 0x3872324 VA: 0x3872324
	public void <>iFixBaseProxy_OnUIInit() { }
}
