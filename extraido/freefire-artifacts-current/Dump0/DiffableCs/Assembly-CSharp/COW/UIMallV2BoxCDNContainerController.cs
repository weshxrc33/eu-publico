// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2BoxCDNContainerController : UIBaseController, IEasyList // TypeDefIndex: 17661
{

	// Fields
	private UIMallV2BoxCDNContainerView m_View; // 0xB0
	private Func<Transform, UIEasyListItemController> m_funcOpenItemController; // 0xB8
	private Action<UIEasyListItemController> m_FuncCloseItemController; // 0xC0

	// Methods

	// RVA: 0x23D05E0 Offset: 0x23D05E0 VA: 0x23D05E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x23D068C Offset: 0x23D068C VA: 0x23D068C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23D087C Offset: 0x23D087C VA: 0x23D087C
	public void SetViewData(Func<Transform, UIEasyListItemController> func, Action<UIEasyListItemController> closeItemCB) { }

	// RVA: 0x23D0910 Offset: 0x23D0910 VA: 0x23D0910
	public UIEasyList GetEasyList() { }

	// RVA: 0x23D0978 Offset: 0x23D0978 VA: 0x23D0978 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x23D0A04 Offset: 0x23D0A04 VA: 0x23D0A04 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x23D0A98 Offset: 0x23D0A98 VA: 0x23D0A98
	public void .ctor() { }

	// RVA: 0x23D0B20 Offset: 0x23D0B20 VA: 0x23D0B20
	public void <>iFixBaseProxy_OnUIInit() { }
}
