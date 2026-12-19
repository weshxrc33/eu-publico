// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudEditPopupMenuPanelController : UIPopupWindowController // TypeDefIndex: 19474
{

	// Fields
	private const int DEFAULT_WIDTH = 180;
	private UIUGCHudEditPopupMenuPanelView m_View; // 0xF0
	private UIRoot m_UIRoot; // 0xF8
	private int m_ItemHeight; // 0x100
	private Vector2 m_Padding; // 0x104

	// Methods

	// RVA: 0x2BEDB78 Offset: 0x2BEDB78 VA: 0x2BEDB78
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BEDC24 Offset: 0x2BEDC24 VA: 0x2BEDC24 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BEE098 Offset: 0x2BEE098 VA: 0x2BEE098 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2BE5AC8 Offset: 0x2BE5AC8 VA: 0x2BE5AC8
	public void SetMenus(Vector3 position, UIUGCHudEditPopupMenuPanelController.MenuItemData[] itemDatas) { }

	// RVA: 0x2BEE0F8 Offset: 0x2BEE0F8 VA: 0x2BEE0F8
	public void SetWidth(int width) { }

	// RVA: 0x2BEE174 Offset: 0x2BEE174 VA: 0x2BEE174
	private void InitMenuItems(UIUGCHudEditPopupMenuPanelController.MenuItemData[] itemDatas) { }

	// RVA: 0x2BEE5EC Offset: 0x2BEE5EC VA: 0x2BEE5EC
	private void InitMenuItem(GameObject item, UIUGCHudEditPopupMenuPanelController.MenuItemData itemData) { }

	// RVA: 0x2BEE450 Offset: 0x2BEE450 VA: 0x2BEE450
	private void FixPosition(Vector3 position) { }

	// RVA: 0x2BEE860 Offset: 0x2BEE860 VA: 0x2BEE860
	public void .ctor() { }

	// RVA: 0x2BEE8D4 Offset: 0x2BEE8D4 VA: 0x2BEE8D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2BEE8DC Offset: 0x2BEE8DC VA: 0x2BEE8DC
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MenuItemData // TypeDefIndex: 19472
{

	// Fields
	public string text; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x2BE15E4 Offset: 0x2BE15E4 VA: 0x2BE15E4
	public void .ctor(string text, Action callback) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 19473
{

	// Fields
	public UIUGCHudEditPopupMenuPanelController.MenuItemData itemData; // 0x10
	public UIUGCHudEditPopupMenuPanelController <>4__this; // 0x18

	// Methods

	// RVA: 0x2BEE858 Offset: 0x2BEE858 VA: 0x2BEE858
	public void .ctor() { }

	// RVA: 0x2BEE8E4 Offset: 0x2BEE8E4 VA: 0x2BEE8E4
	internal void <InitMenuItem>b__0() { }
}
