// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPickupProbeMapIconController : UIManagedLevelObjectMapIconController // TypeDefIndex: 18020
{

	// Fields
	public static readonly float RangeDesignDiameter; // 0x0
	private UIHudPickupProbeMapIconView m_View; // 0xC0
	private UIHudPickupProbeMapIconViewData m_ViewData; // 0xC8
	private float m_RangeScale; // 0xD0
	private Vector3 m_IconScale; // 0xD4
	private bool m_IsContentVisible; // 0xE0
	private bool m_IsRangeReady; // 0xE1

	// Methods

	// RVA: 0x25FEF9C Offset: 0x25FEF9C VA: 0x25FEF9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x25FF050 Offset: 0x25FF050 VA: 0x25FF050 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x25FF1CC Offset: 0x25FF1CC VA: 0x25FF1CC Slot: 59
	public override bool KeepRotationUp() { }

	// RVA: 0x25FF22C Offset: 0x25FF22C VA: 0x25FF22C Slot: 60
	public override bool KeepVisuallyConstantWhenScale() { }

	// RVA: 0x25FF28C Offset: 0x25FF28C VA: 0x25FF28C Slot: 62
	public override void SetLocalScale(Vector3 localScale) { }

	// RVA: 0x25FF540 Offset: 0x25FF540 VA: 0x25FF540 Slot: 69
	public override DJPPHMNBDGN GetLevelObjectType() { }

	// RVA: 0x25FF5A0 Offset: 0x25FF5A0 VA: 0x25FF5A0 Slot: 68
	public override bool IsMarkingSupported() { }

	// RVA: 0x25FF5FC Offset: 0x25FF5FC VA: 0x25FF5FC Slot: 65
	public override bool IconBoundsContainsPos(Vector3 position) { }

	// RVA: 0x25FF6BC Offset: 0x25FF6BC VA: 0x25FF6BC Slot: 70
	public override ODCBFLLAEKD GetMarkPointType() { }

	// RVA: 0x25FF71C Offset: 0x25FF71C VA: 0x25FF71C Slot: 63
	public override void SetViewData(object viewData) { }

	// RVA: 0x25FFBD4 Offset: 0x25FFBD4 VA: 0x25FFBD4 Slot: 67
	protected override void RestoreBeforeRecycled() { }

	// RVA: 0x25FFD9C Offset: 0x25FFD9C VA: 0x25FFD9C
	private void Update() { }

	// RVA: 0x25FF96C Offset: 0x25FF96C VA: 0x25FF96C
	private void UpdateVisibility() { }

	// RVA: 0x25FFCB0 Offset: 0x25FFCB0 VA: 0x25FFCB0
	private void SetContentVisible(bool visible) { }

	// RVA: 0x25FF808 Offset: 0x25FF808 VA: 0x25FF808
	private void SetupRange() { }

	// RVA: 0x25FF338 Offset: 0x25FF338 VA: 0x25FF338
	private void ApplyRangeScale() { }

	// RVA: 0x25FFA7C Offset: 0x25FFA7C VA: 0x25FFA7C
	private void UpdateIcon() { }

	// RVA: 0x25FFE14 Offset: 0x25FFE14 VA: 0x25FFE14
	public void .ctor() { }

	// RVA: 0x25FFEE8 Offset: 0x25FFEE8 VA: 0x25FFEE8
	private static void .cctor() { }

	// RVA: 0x25FFF38 Offset: 0x25FFF38 VA: 0x25FFF38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x25FFF40 Offset: 0x25FFF40 VA: 0x25FFF40
	public bool <>iFixBaseProxy_KeepRotationUp() { }

	// RVA: 0x25FFFA8 Offset: 0x25FFFA8 VA: 0x25FFFA8
	public bool <>iFixBaseProxy_KeepVisuallyConstantWhenScale() { }

	// RVA: 0x2600010 Offset: 0x2600010 VA: 0x2600010
	public void <>iFixBaseProxy_SetLocalScale(Vector3 P0) { }

	// RVA: 0x2600014 Offset: 0x2600014 VA: 0x2600014
	public DJPPHMNBDGN <>iFixBaseProxy_GetLevelObjectType() { }

	// RVA: 0x2600074 Offset: 0x2600074 VA: 0x2600074
	public bool <>iFixBaseProxy_IsMarkingSupported() { }

	// RVA: 0x26000F4 Offset: 0x26000F4 VA: 0x26000F4
	public bool <>iFixBaseProxy_IconBoundsContainsPos(Vector3 P0) { }

	// RVA: 0x26000F8 Offset: 0x26000F8 VA: 0x26000F8
	public ODCBFLLAEKD <>iFixBaseProxy_GetMarkPointType() { }

	// RVA: 0x2600158 Offset: 0x2600158 VA: 0x2600158
	public void <>iFixBaseProxy_SetViewData(object P0) { }

	// RVA: 0x260015C Offset: 0x260015C VA: 0x260015C
	public void <>iFixBaseProxy_RestoreBeforeRecycled() { }
}
