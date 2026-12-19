// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UIHudSceneEditPopupMenuController : UIPopupWindowController // TypeDefIndex: 32909
{

	// Fields
	private UIHudSceneEditPopupMenuView m_View; // 0xF0
	private UIRoot m_UIRoot; // 0xF8
	private List<UIHudSceneEditPopupMenuController.MenuItemData> m_MenuItemDataList; // 0x100

	// Methods

	// RVA: 0x579F96C Offset: 0x579F96C VA: 0x579F96C
	public static ResourceID GetResourceID() { }

	// RVA: 0x579FA20 Offset: 0x579FA20 VA: 0x579FA20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x579FCF4 Offset: 0x579FCF4 VA: 0x579FCF4
	public void SetViewData(Vector3 worldPos, List<UIHudSceneEditPopupMenuController.MenuItemData> itemDataList) { }

	// RVA: 0x579FFE4 Offset: 0x579FFE4 VA: 0x579FFE4
	private void SetButtonData(UIButton btn, UIHudSceneEditPopupMenuController.MenuItemData data) { }

	// RVA: 0x57A02E8 Offset: 0x57A02E8 VA: 0x57A02E8
	private void SetRootPosition(Vector3 pos) { }

	// RVA: 0x57A048C Offset: 0x57A048C VA: 0x57A048C
	public void .ctor() { }

	// RVA: 0x57A0494 Offset: 0x57A0494 VA: 0x57A0494
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MenuItemData // TypeDefIndex: 32907
{

	// Fields
	public string label; // 0x10
	public string icon; // 0x18
	public Action action; // 0x20

	// Methods

	// RVA: 0x57A049C Offset: 0x57A049C VA: 0x57A049C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 32908
{

	// Fields
	public UIHudSceneEditPopupMenuController.MenuItemData data; // 0x10

	// Methods

	// RVA: 0x57A0484 Offset: 0x57A0484 VA: 0x57A0484
	public void .ctor() { }

	// RVA: 0x57A04A4 Offset: 0x57A04A4 VA: 0x57A04A4
	internal void <SetButtonData>b__0() { }
}
