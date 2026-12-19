// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewVaultMusicContainerController : UIBaseController, IEasyList // TypeDefIndex: 22867
{

	// Fields
	private UINewVaultMusicContainerView m_View; // 0xB0
	private Func<Transform, UIEasyListItemController> m_funcOpenItemController; // 0xB8

	// Methods

	// RVA: 0x3CFA1C8 Offset: 0x3CFA1C8 VA: 0x3CFA1C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CFA274 Offset: 0x3CFA274 VA: 0x3CFA274 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CFA464 Offset: 0x3CFA464 VA: 0x3CFA464 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3CFA4C8 Offset: 0x3CFA4C8 VA: 0x3CFA4C8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3CFA52C Offset: 0x3CFA52C VA: 0x3CFA52C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3CFA590 Offset: 0x3CFA590 VA: 0x3CFA590
	public void SetViewData(Func<Transform, UIEasyListItemController> func) { }

	// RVA: 0x3CFA600 Offset: 0x3CFA600 VA: 0x3CFA600
	public UIEasyList GetEasyList() { }

	// RVA: 0x3CFA668 Offset: 0x3CFA668 VA: 0x3CFA668 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3CFA6F4 Offset: 0x3CFA6F4 VA: 0x3CFA6F4 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3CFA764 Offset: 0x3CFA764 VA: 0x3CFA764
	public void SetScrollView(float sizeY) { }

	// RVA: 0x3CFA88C Offset: 0x3CFA88C VA: 0x3CFA88C
	public void .ctor() { }

	// RVA: 0x3CFA914 Offset: 0x3CFA914 VA: 0x3CFA914
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CFA91C Offset: 0x3CFA91C VA: 0x3CFA91C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3CFA924 Offset: 0x3CFA924 VA: 0x3CFA924
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3CFA92C Offset: 0x3CFA92C VA: 0x3CFA92C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
