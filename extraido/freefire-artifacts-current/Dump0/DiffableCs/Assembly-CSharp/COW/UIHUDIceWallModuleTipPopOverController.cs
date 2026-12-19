// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDIceWallModuleTipPopOverController : UIPopupWindowController // TypeDefIndex: 21500
{

	// Fields
	private UIHUDIceWallModuleTipPopOverView m_View; // 0xF0
	private float m_ValidRequestTime; // 0xF8
	private Rect m_BgWorldCornerRect; // 0xFC
	private Action m_HideAction; // 0x110

	// Methods

	// RVA: 0x35E27F4 Offset: 0x35E27F4 VA: 0x35E27F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x35E28A0 Offset: 0x35E28A0 VA: 0x35E28A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35E2B48 Offset: 0x35E2B48 VA: 0x35E2B48
	public void SetViewData(Vector3 targetWorldPosition, OB46IceWallModule config) { }

	// RVA: 0x35E3274 Offset: 0x35E3274 VA: 0x35E3274
	private void ResetPosition(Vector3 targetWorldPosition) { }

	// RVA: 0x35E3360 Offset: 0x35E3360 VA: 0x35E3360
	private void SaveBgWorldCornerRect() { }

	// RVA: 0x35E3470 Offset: 0x35E3470 VA: 0x35E3470
	public Rect GetBgWorldCornerRect() { }

	// RVA: 0x35E34DC Offset: 0x35E34DC VA: 0x35E34DC
	public void AddVisibility(Action onClickMaskTriggered) { }

	// RVA: 0x35E354C Offset: 0x35E354C VA: 0x35E354C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x35E2C00 Offset: 0x35E2C00 VA: 0x35E2C00
	private void SetIcon(OB46IceWallModule config) { }

	// RVA: 0x35E3C30 Offset: 0x35E3C30 VA: 0x35E3C30
	private void OnTableReposition() { }

	// RVA: 0x35E3900 Offset: 0x35E3900 VA: 0x35E3900
	private void ShowIceWallMakerExp(Player localPlayer) { }

	// RVA: 0x35E3DD0 Offset: 0x35E3DD0 VA: 0x35E3DD0
	private void OnIceWallMakerExpChange(int value) { }

	// RVA: 0x35E3EFC Offset: 0x35E3EFC VA: 0x35E3EFC
	private void OnIceWallMakerLevelChange(int newLv) { }

	// RVA: 0x35E3670 Offset: 0x35E3670 VA: 0x35E3670
	private void RefreshIceWallMakerExp() { }

	// RVA: 0x35E40E0 Offset: 0x35E40E0 VA: 0x35E40E0
	public void .ctor() { }

	// RVA: 0x35E40E8 Offset: 0x35E40E8 VA: 0x35E40E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35E40F0 Offset: 0x35E40F0 VA: 0x35E40F0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
