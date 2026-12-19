// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudGrenadeCancelController : UIHudButtonBaseController // TypeDefIndex: 21439
{

	// Fields
	private UIHudCancelView m_View; // 0xB8
	private Vector3 m_pos; // 0xC0
	private Vector3 m_Offset; // 0xCC
	private Vector3 m_OffsetSocial2; // 0xD8

	// Methods

	// RVA: 0x3596C60 Offset: 0x3596C60 VA: 0x3596C60
	public Vector3 GetOffset() { }

	// RVA: 0x3597270 Offset: 0x3597270 VA: 0x3597270
	public static ResourceID GetResourceID() { }

	// RVA: 0x359731C Offset: 0x359731C VA: 0x359731C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3597618 Offset: 0x3597618 VA: 0x3597618
	public void ResetVisibilityOnOpenHud() { }

	// RVA: 0x3597678 Offset: 0x3597678 VA: 0x3597678
	private void OnDragUseGrenade(UiGrenadeCrosshairFireContext ctx) { }

	// RVA: 0x35977C0 Offset: 0x35977C0 VA: 0x35977C0
	private void OnDragUseIceWall(bool flag) { }

	// RVA: 0x3597910 Offset: 0x3597910 VA: 0x3597910
	private void OnChangeVisibleBySpecialPos(UiCancelHudVisibleChangeContext ctx) { }

	// RVA: 0x35970DC Offset: 0x35970DC VA: 0x35970DC
	public bool WeaponOnHandIsIceWall() { }

	// RVA: 0x3596FA8 Offset: 0x3596FA8 VA: 0x3596FA8
	public bool ItemOnHandIsLobbySocial() { }

	// RVA: 0x3597B5C Offset: 0x3597B5C VA: 0x3597B5C Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x3597BE4 Offset: 0x3597BE4 VA: 0x3597BE4
	public void SetDefaultPos(Vector3 pos) { }

	// RVA: 0x3597C70 Offset: 0x3597C70 VA: 0x3597C70
	public void .ctor() { }

	// RVA: 0x3597C90 Offset: 0x3597C90 VA: 0x3597C90
	public void <>iFixBaseProxy_OnUIInit() { }
}
