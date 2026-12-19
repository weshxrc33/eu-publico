// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewVaultHeadPicContainerController : UIBaseController, IEasyList // TypeDefIndex: 22864
{

	// Fields
	private UINewVaultHeadPicContainerView m_View; // 0xB0
	private Func<Transform, UIEasyListItemController> m_funcOpenItemController; // 0xB8

	// Methods

	// RVA: 0x3CF84A4 Offset: 0x3CF84A4 VA: 0x3CF84A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CF8550 Offset: 0x3CF8550 VA: 0x3CF8550 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CF8740 Offset: 0x3CF8740 VA: 0x3CF8740
	public void SetViewData(Func<Transform, UIEasyListItemController> func) { }

	// RVA: 0x3CF87B0 Offset: 0x3CF87B0 VA: 0x3CF87B0
	public UIEasyList GetEasyList() { }

	// RVA: 0x3CF8818 Offset: 0x3CF8818 VA: 0x3CF8818
	public UIScrollView GetUIScrollView() { }

	// RVA: 0x3CF8880 Offset: 0x3CF8880 VA: 0x3CF8880 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3CF890C Offset: 0x3CF890C VA: 0x3CF890C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3CF897C Offset: 0x3CF897C VA: 0x3CF897C
	public void SetScrollView(float sizeY) { }

	// RVA: 0x3CF8AA4 Offset: 0x3CF8AA4 VA: 0x3CF8AA4
	public void .ctor() { }

	// RVA: 0x3CF8B2C Offset: 0x3CF8B2C VA: 0x3CF8B2C
	public void <>iFixBaseProxy_OnUIInit() { }
}
