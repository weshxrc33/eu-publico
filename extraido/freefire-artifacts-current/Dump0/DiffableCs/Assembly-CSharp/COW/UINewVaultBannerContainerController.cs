// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewVaultBannerContainerController : UIBaseController, IEasyList // TypeDefIndex: 22834
{

	// Fields
	private UINewVaultBannerContainerView m_View; // 0xB0
	private Func<Transform, UIEasyListItemController> m_funcOpenItemController; // 0xB8

	// Methods

	// RVA: 0x3CC009C Offset: 0x3CC009C VA: 0x3CC009C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CC0148 Offset: 0x3CC0148 VA: 0x3CC0148 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CC0338 Offset: 0x3CC0338 VA: 0x3CC0338
	public void SetViewData(Func<Transform, UIEasyListItemController> func) { }

	// RVA: 0x3CC03A8 Offset: 0x3CC03A8 VA: 0x3CC03A8
	public UIEasyList GetEasyList() { }

	// RVA: 0x3CC0410 Offset: 0x3CC0410 VA: 0x3CC0410 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3CC049C Offset: 0x3CC049C VA: 0x3CC049C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3CC050C Offset: 0x3CC050C VA: 0x3CC050C
	public void SetScrollView(float sizeY) { }

	// RVA: 0x3CC0634 Offset: 0x3CC0634 VA: 0x3CC0634
	public void .ctor() { }

	// RVA: 0x3CC06BC Offset: 0x3CC06BC VA: 0x3CC06BC
	public void <>iFixBaseProxy_OnUIInit() { }
}
