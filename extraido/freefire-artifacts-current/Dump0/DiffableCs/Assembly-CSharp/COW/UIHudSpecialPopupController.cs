// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSpecialPopupController : UIBaseController // TypeDefIndex: 22066
{

	// Fields
	private UIHudSpecialPopupView m_View; // 0xB0
	private uint m_DelayCallID; // 0xB8
	private List<UIHudSpecialPopupController.ZoneColorGroup> m_ZoneColorGroupList; // 0xC0

	// Methods

	// RVA: 0x38F9BF8 Offset: 0x38F9BF8 VA: 0x38F9BF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x38F9CA4 Offset: 0x38F9CA4 VA: 0x38F9CA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38FAC38 Offset: 0x38FAC38 VA: 0x38FAC38 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x38FAC9C Offset: 0x38FAC9C VA: 0x38FAC9C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38FADBC Offset: 0x38FADBC VA: 0x38FADBC
	public void SetMessage(GameBannerInfo gb, BKOAICCOHNF zoneType) { }

	// RVA: 0x38FB2E4 Offset: 0x38FB2E4 VA: 0x38FB2E4
	private void AutoHide() { }

	// RVA: 0x38FAD08 Offset: 0x38FAD08 VA: 0x38FAD08
	private void CancelDelayCall() { }

	// RVA: 0x38FB3C0 Offset: 0x38FB3C0 VA: 0x38FB3C0 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x38FB42C Offset: 0x38FB42C VA: 0x38FB42C
	public void .ctor() { }

	// RVA: 0x38FB4E4 Offset: 0x38FB4E4 VA: 0x38FB4E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38FB4EC Offset: 0x38FB4EC VA: 0x38FB4EC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x38FB4F4 Offset: 0x38FB4F4 VA: 0x38FB4F4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x38FB4FC Offset: 0x38FB4FC VA: 0x38FB4FC
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ZoneColorGroup // TypeDefIndex: 22065
{

	// Fields
	public BKOAICCOHNF zoneType; // 0x10
	public Color iconColor; // 0x14
	public Color bgColor; // 0x24
	public Color bgColor2; // 0x34
	public Color bgColor3; // 0x44

	// Methods

	// RVA: 0x38FAB94 Offset: 0x38FAB94 VA: 0x38FAB94
	public void .ctor(BKOAICCOHNF zoneType, Color iconColor, Color bgColor, Color bgColor2, Color bgColor3) { }
}
