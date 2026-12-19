// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBloodmoonGPTotemMarkShowController : UIHudNameBaseController // TypeDefIndex: 21151
{

	// Fields
	private const float TARGET_HEIGHT_OFFSET = 2;
	private const float WIDGET_BOUND_SIZE = 50;
	private Bloodmoon_GP_TotemMarkShowView m_View; // 0x108
	private GameObject m_Container; // 0x110
	private Vector3 m_TargetWorldPosition; // 0x118

	// Methods

	// RVA: 0x34122BC Offset: 0x34122BC VA: 0x34122BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3412370 Offset: 0x3412370 VA: 0x3412370 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34127CC Offset: 0x34127CC VA: 0x34127CC Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x341282C Offset: 0x341282C VA: 0x341282C Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x341288C Offset: 0x341288C VA: 0x341288C Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x3412948 Offset: 0x3412948 VA: 0x3412948 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x34129E8 Offset: 0x34129E8 VA: 0x34129E8
	public void BindTotem(Vector3 targetWorldPosition) { }

	// RVA: 0x3412B50 Offset: 0x3412B50 VA: 0x3412B50
	private void OnObserverChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x3412BBC Offset: 0x3412BBC VA: 0x3412BBC
	private void OnLocalPlayerDead() { }

	// RVA: 0x3412684 Offset: 0x3412684 VA: 0x3412684
	private void RegisterEvents() { }

	// RVA: 0x3412A9C Offset: 0x3412A9C VA: 0x3412A9C
	private void UpdateTrackingState(bool tracking) { }

	// RVA: 0x3412C20 Offset: 0x3412C20 VA: 0x3412C20
	public void .ctor() { }

	// RVA: 0x3412C28 Offset: 0x3412C28 VA: 0x3412C28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3412C30 Offset: 0x3412C30 VA: 0x3412C30
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x3412C38 Offset: 0x3412C38 VA: 0x3412C38
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x3412C40 Offset: 0x3412C40 VA: 0x3412C40
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x3412C48 Offset: 0x3412C48 VA: 0x3412C48
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }
}
