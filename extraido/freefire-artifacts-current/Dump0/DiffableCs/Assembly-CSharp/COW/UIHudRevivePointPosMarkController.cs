// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudRevivePointPosMarkController : UIHudNameBaseController // TypeDefIndex: 21936
{

	// Fields
	private UIHudRevivePointPosMarkView m_View; // 0x108
	private uint m_RevivePointId; // 0x110
	private Vector3 m_RevivePointPos; // 0x114
	private CCFJENOCBDF m_CurrentState; // 0x120
	private bool m_Advanced; // 0x124
	private int m_RevivePointMarkShowDis; // 0x128
	private bool m_NeedUpdatePosition; // 0x12C
	private bool m_IsContainerActive; // 0x12D
	private int m_CurrentTime; // 0x130
	private LevelRevivePoint m_CurrentRevivePoint; // 0x138
	private UIHudRevivePointPosMarkInnerController m_InnerController; // 0x140
	public bool IsSoloRevivePoint; // 0x148
	public static Color RevivePointProgressRed; // 0x0

	// Methods

	// RVA: 0x386D3A0 Offset: 0x386D3A0 VA: 0x386D3A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x386D44C Offset: 0x386D44C VA: 0x386D44C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x386DF74 Offset: 0x386DF74 VA: 0x386DF74 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x386E034 Offset: 0x386E034 VA: 0x386E034 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x386E094 Offset: 0x386E094 VA: 0x386E094 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x386E134 Offset: 0x386E134 VA: 0x386E134 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x386E194 Offset: 0x386E194 VA: 0x386E194 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x386E1FC Offset: 0x386E1FC VA: 0x386E1FC
	public void BindTarget(uint id, Vector3 target) { }

	// RVA: 0x386E94C Offset: 0x386E94C VA: 0x386E94C
	private void ChangeIconRes(uint revivePointId) { }

	// RVA: 0x386E858 Offset: 0x386E858 VA: 0x386E858
	private void TryApplyPOIMissionCompletedIcon() { }

	// RVA: 0x386ECDC Offset: 0x386ECDC VA: 0x386ECDC
	private void OnPlayersChange(uint value) { }

	// RVA: 0x386E4A4 Offset: 0x386E4A4 VA: 0x386E4A4
	private void OnObserverChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x386F878 Offset: 0x386F878 VA: 0x386F878
	private void OnHidRevivePointMarkInSolo() { }

	// RVA: 0x386F90C Offset: 0x386F90C VA: 0x386F90C
	private void OnUsingRevivePointStateChanged(uint data, uint oldValue) { }

	// RVA: 0x386FD5C Offset: 0x386FD5C VA: 0x386FD5C
	public void Reset() { }

	// RVA: 0x386FE44 Offset: 0x386FE44 VA: 0x386FE44
	public void SetState(CCFJENOCBDF state) { }

	// RVA: 0x386FFC8 Offset: 0x386FFC8 VA: 0x386FFC8
	public void SetTime(int time) { }

	// RVA: 0x38703A0 Offset: 0x38703A0 VA: 0x38703A0
	public void SetAdvanced(bool advanced) { }

	// RVA: 0x3870514 Offset: 0x3870514 VA: 0x3870514
	private void Update() { }

	// RVA: 0x387067C Offset: 0x387067C VA: 0x387067C Slot: 62
	protected override void OnDistanceChanged(float distance) { }

	// RVA: 0x386F518 Offset: 0x386F518 VA: 0x386F518
	private void ReleaseInnerController() { }

	// RVA: 0x386F370 Offset: 0x386F370 VA: 0x386F370
	private void UpdateExitReviveView() { }

	// RVA: 0x3870C80 Offset: 0x3870C80 VA: 0x3870C80
	private void UpdateEnterReviveView() { }

	// RVA: 0x3870E14 Offset: 0x3870E14 VA: 0x3870E14
	private void OnEnterRevivePoint(bool enter, uint revivePointId) { }

	// RVA: 0x386F76C Offset: 0x386F76C VA: 0x386F76C
	private void OtherEnterLeavePoint(bool enter) { }

	// RVA: 0x386E674 Offset: 0x386E674 VA: 0x386E674
	private void OnLocalPlayerDead() { }

	// RVA: 0x3870EC0 Offset: 0x3870EC0 VA: 0x3870EC0
	private void OnLocalPlayerJSGhostKindChanged(int ghostKind) { }

	// RVA: 0x386F284 Offset: 0x386F284 VA: 0x386F284
	private static bool IsLocalDeadGhostView() { }

	// RVA: 0x3870F3C Offset: 0x3870F3C VA: 0x3870F3C
	private void OnLocalPlayerRevive() { }

	// RVA: 0x386FCF0 Offset: 0x386FCF0 VA: 0x386FCF0
	private bool IsCapturing() { }

	// RVA: 0x3870FB8 Offset: 0x3870FB8 VA: 0x3870FB8
	public void .ctor() { }

	// RVA: 0x3871034 Offset: 0x3871034 VA: 0x3871034
	private static void .cctor() { }

	// RVA: 0x3871094 Offset: 0x3871094 VA: 0x3871094
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x387109C Offset: 0x387109C VA: 0x387109C
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x38710A4 Offset: 0x38710A4 VA: 0x38710A4
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x38710AC Offset: 0x38710AC VA: 0x38710AC
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }

	// RVA: 0x38710B4 Offset: 0x38710B4 VA: 0x38710B4
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x38710BC Offset: 0x38710BC VA: 0x38710BC
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x38710C4 Offset: 0x38710C4 VA: 0x38710C4
	public void <>iFixBaseProxy_OnDistanceChanged(float P0) { }
}
