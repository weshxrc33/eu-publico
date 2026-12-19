// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDebugConsoleOptionListController : UIBaseController, IEasyList // TypeDefIndex: 16438
{

	// Fields
	private UIDebugConsoleOptionListView m_View; // 0xB0
	private Action<string> m_OptionHandler; // 0xB8

	// Methods

	// RVA: 0x1DA0BE8 Offset: 0x1DA0BE8 VA: 0x1DA0BE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DA0C8C Offset: 0x1DA0C8C VA: 0x1DA0C8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DA0E58 Offset: 0x1DA0E58 VA: 0x1DA0E58 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1DA0EB4 Offset: 0x1DA0EB4 VA: 0x1DA0EB4
	public void InitData(List<string> options, Action<string> handler) { }

	// RVA: 0x1DA0FAC Offset: 0x1DA0FAC VA: 0x1DA0FAC
	public void OnOptionSelect(string option) { }

	// RVA: 0x1DA102C Offset: 0x1DA102C VA: 0x1DA102C Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1DA1128 Offset: 0x1DA1128 VA: 0x1DA1128 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1DA1190 Offset: 0x1DA1190 VA: 0x1DA1190
	public void .ctor() { }

	// RVA: 0x1DA1218 Offset: 0x1DA1218 VA: 0x1DA1218
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DA1220 Offset: 0x1DA1220 VA: 0x1DA1220
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
