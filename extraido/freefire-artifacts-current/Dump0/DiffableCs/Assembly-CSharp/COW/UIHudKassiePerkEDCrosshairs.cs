// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudKassiePerkEDCrosshairs : MonoBehaviour // TypeDefIndex: 27689
{

	// Fields
	public GameObject GameObjectRoot; // 0x20
	private bool m_Visible; // 0x28
	private bool m_Registered; // 0x29

	// Methods

	// RVA: 0x4EF06A0 Offset: 0x4EF06A0 VA: 0x4EF06A0
	protected void OnEnable() { }

	// RVA: 0x4EF09DC Offset: 0x4EF09DC VA: 0x4EF09DC
	protected void OnDisable() { }

	// RVA: 0x4EF0E20 Offset: 0x4EF0E20 VA: 0x4EF0E20
	protected void OnDestroy() { }

	// RVA: 0x4EF0A48 Offset: 0x4EF0A48 VA: 0x4EF0A48
	private void UnregisterEvents() { }

	[IDTag(1)]
	// RVA: 0x4EF0E80 Offset: 0x4EF0E80 VA: 0x4EF0E80
	private void OnVisibilityStateChanged(PlayerGetOffVehicleContext ctx) { }

	[IDTag(2)]
	// RVA: 0x4EF0F40 Offset: 0x4EF0F40 VA: 0x4EF0F40
	private void OnVisibilityStateChanged(UiNewitemOnHandContext ctx) { }

	[IDTag(0)]
	// RVA: 0x4EF1000 Offset: 0x4EF1000 VA: 0x4EF1000
	private void OnVisibilityStateChanged(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x4EF0970 Offset: 0x4EF0970 VA: 0x4EF0970
	private void RefreshVisibility() { }

	// RVA: 0x4EF10C0 Offset: 0x4EF10C0 VA: 0x4EF10C0
	private bool ShouldHide() { }

	// RVA: 0x4EF121C Offset: 0x4EF121C VA: 0x4EF121C
	private bool ShouldShowWithWeapon(Player player) { }

	// RVA: 0x4EF0CE4 Offset: 0x4EF0CE4 VA: 0x4EF0CE4
	private void SetVisible(bool visible) { }

	// RVA: 0x4EF1374 Offset: 0x4EF1374 VA: 0x4EF1374
	public void .ctor() { }
}
