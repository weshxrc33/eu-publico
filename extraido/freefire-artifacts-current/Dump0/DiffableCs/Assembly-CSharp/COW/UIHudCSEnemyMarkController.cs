// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCSEnemyMarkController : UIHudNameBaseController // TypeDefIndex: 16251
{

	// Fields
	private UIHudCSEnemyMarkView m_View; // 0x108
	private Vector3 m_BindPos; // 0x110
	private bool m_NeedUpdatePosition; // 0x11C

	// Methods

	// RVA: 0x1CA2584 Offset: 0x1CA2584 VA: 0x1CA2584
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CA2628 Offset: 0x1CA2628 VA: 0x1CA2628 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CA2848 Offset: 0x1CA2848 VA: 0x1CA2848
	private void OnNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x1CA2A04 Offset: 0x1CA2A04 VA: 0x1CA2A04 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x1CA2A5C Offset: 0x1CA2A5C VA: 0x1CA2A5C Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x1CA2AB4 Offset: 0x1CA2AB4 VA: 0x1CA2AB4 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x1CA2B18 Offset: 0x1CA2B18 VA: 0x1CA2B18 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x1CA2B70 Offset: 0x1CA2B70 VA: 0x1CA2B70 Slot: 61
	protected override bool NeedOptDistanceUpdate() { }

	// RVA: 0x1CA2BC8 Offset: 0x1CA2BC8 VA: 0x1CA2BC8 Slot: 72
	protected override void OnDistanceLabelChanged() { }

	// RVA: 0x1CA2C3C Offset: 0x1CA2C3C VA: 0x1CA2C3C
	public void BindTarget(Vector3 pos) { }

	// RVA: 0x1CA2944 Offset: 0x1CA2944 VA: 0x1CA2944
	public void UnBindTarget() { }

	// RVA: 0x1CA2CF0 Offset: 0x1CA2CF0 VA: 0x1CA2CF0
	public void .ctor() { }

	// RVA: 0x1CA2D60 Offset: 0x1CA2D60 VA: 0x1CA2D60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CA2D68 Offset: 0x1CA2D68 VA: 0x1CA2D68
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x1CA2D70 Offset: 0x1CA2D70 VA: 0x1CA2D70
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x1CA2D78 Offset: 0x1CA2D78 VA: 0x1CA2D78
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x1CA2D80 Offset: 0x1CA2D80 VA: 0x1CA2D80
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x1CA2D88 Offset: 0x1CA2D88 VA: 0x1CA2D88
	public bool <>iFixBaseProxy_NeedOptDistanceUpdate() { }

	// RVA: 0x1CA2D90 Offset: 0x1CA2D90 VA: 0x1CA2D90
	public void <>iFixBaseProxy_OnDistanceLabelChanged() { }
}
