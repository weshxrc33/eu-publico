// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHippoCrisisRetreatPointMarkShowController : UIHudNameBaseController // TypeDefIndex: 24062
{

	// Fields
	private static int PHASE_FIGHT_START_LAST_SEC; // 0x0
	private static int IS_VISIBLE_DISTANCE; // 0x4
	private UIHudHippoCrisisRetreatPointMarkShowView m_View; // 0x108
	private LevelWeRunRetreatPoint m_LevelRetreatPoint; // 0x110
	private uint m_CurPhaseStartTime; // 0x118
	private FDCCCNCBBIP m_CurPhase; // 0x11C
	private bool m_WaitToTween; // 0x120
	private bool m_IsNeedVisible; // 0x121

	// Methods

	// RVA: 0x4263154 Offset: 0x4263154 VA: 0x4263154
	public static ResourceID GetResourceID() { }

	// RVA: 0x4263200 Offset: 0x4263200 VA: 0x4263200 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4263514 Offset: 0x4263514 VA: 0x4263514 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4263878 Offset: 0x4263878 VA: 0x4263878 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x42639C4 Offset: 0x42639C4 VA: 0x42639C4
	private void Update() { }

	// RVA: 0x4263C70 Offset: 0x4263C70 VA: 0x4263C70 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x4263CD0 Offset: 0x4263CD0 VA: 0x4263CD0 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x4263D30 Offset: 0x4263D30 VA: 0x4263D30 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x4263DA0 Offset: 0x4263DA0 VA: 0x4263DA0 Slot: 74
	protected override Vector4 GetWidgetDirOffset() { }

	// RVA: 0x4263E18 Offset: 0x4263E18 VA: 0x4263E18 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x4263F28 Offset: 0x4263F28 VA: 0x4263F28 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x4263FBC Offset: 0x4263FBC VA: 0x4263FBC
	private void OnTweenFinished() { }

	// RVA: 0x42640A0 Offset: 0x42640A0 VA: 0x42640A0
	private void OnHippoCrisisGamePhaseChanged(UiHudWerunGamephasechangedContext ctx) { }

	// RVA: 0x4263580 Offset: 0x4263580 VA: 0x4263580
	public void RefreshVisibleState() { }

	// RVA: 0x4264108 Offset: 0x4264108 VA: 0x4264108
	private void SetVisibleByFarAway(bool isVisible) { }

	// RVA: 0x42641B4 Offset: 0x42641B4 VA: 0x42641B4
	public void SetBindLevelRetreatPoint(LevelWeRunRetreatPoint retreatPoint) { }

	// RVA: 0x4264248 Offset: 0x4264248 VA: 0x4264248
	public void .ctor() { }

	// RVA: 0x4264250 Offset: 0x4264250 VA: 0x4264250
	private static void .cctor() { }

	// RVA: 0x42642A4 Offset: 0x42642A4 VA: 0x42642A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x42642AC Offset: 0x42642AC VA: 0x42642AC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x42642B4 Offset: 0x42642B4 VA: 0x42642B4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x42642BC Offset: 0x42642BC VA: 0x42642BC
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x42642C4 Offset: 0x42642C4 VA: 0x42642C4
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x42642CC Offset: 0x42642CC VA: 0x42642CC
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }

	// RVA: 0x42642D4 Offset: 0x42642D4 VA: 0x42642D4
	public Vector4 <>iFixBaseProxy_GetWidgetDirOffset() { }

	// RVA: 0x42642DC Offset: 0x42642DC VA: 0x42642DC
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x42642E4 Offset: 0x42642E4 VA: 0x42642E4
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }
}
