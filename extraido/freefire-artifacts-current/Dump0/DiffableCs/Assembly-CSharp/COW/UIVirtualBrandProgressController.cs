// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIVirtualBrandProgressController : UIPopupWindowController // TypeDefIndex: 23995
{

	// Fields
	private UIVirtualBrandProgressView m_View; // 0xF0
	private UIModelVirtualBrand m_Model; // 0xF8
	private uint m_CurBrandID; // 0x100
	private const int MAX_NODE_COUNT = 5;
	private UIVirtualBrandCollectionValueBtnController m_ValueBtnCtrl; // 0x108
	private List<UIVirtualBrandProgressItemController> m_ItemCtrlList; // 0x110

	// Methods

	// RVA: 0x422096C Offset: 0x422096C VA: 0x422096C
	public static ResourceID GetResourceID() { }

	// RVA: 0x4220A18 Offset: 0x4220A18 VA: 0x4220A18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4220C10 Offset: 0x4220C10 VA: 0x4220C10
	public void SetViewData(uint brandID) { }

	// RVA: 0x4220EE0 Offset: 0x4220EE0 VA: 0x4220EE0
	private void OpenItemController(ConditionNode condition, bool isFirst) { }

	// RVA: 0x4220D40 Offset: 0x4220D40 VA: 0x4220D40
	private void SetProgressBar() { }

	// RVA: 0x4221478 Offset: 0x4221478 VA: 0x4221478 Slot: 56
	public override string Rule() { }

	// RVA: 0x4221500 Offset: 0x4221500 VA: 0x4221500
	public void .ctor() { }

	// RVA: 0x422158C Offset: 0x422158C VA: 0x422158C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4221594 Offset: 0x4221594 VA: 0x4221594
	public string <>iFixBaseProxy_Rule() { }
}
