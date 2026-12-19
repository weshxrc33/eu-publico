// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2NormalContainerController : UIBaseController, IEasyList // TypeDefIndex: 17721
{

	// Fields
	private UIMallV2NormalContainerView m_View; // 0xB0
	private Func<Transform, UIEasyListItemController> m_funcOpenItemController; // 0xB8
	private Action<UIEasyListItemController> m_FuncCloseItemController; // 0xC0

	// Methods

	// RVA: 0x23FE870 Offset: 0x23FE870 VA: 0x23FE870
	public static ResourceID GetResourceID() { }

	// RVA: 0x23FE91C Offset: 0x23FE91C VA: 0x23FE91C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23FEB0C Offset: 0x23FEB0C VA: 0x23FEB0C
	public void SetViewData(Func<Transform, UIEasyListItemController> func, Action<UIEasyListItemController> closeItemCB) { }

	// RVA: 0x23FEBA0 Offset: 0x23FEBA0 VA: 0x23FEBA0
	public UIEasyList GetEasyList() { }

	// RVA: 0x23FEC08 Offset: 0x23FEC08 VA: 0x23FEC08 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x23FEC94 Offset: 0x23FEC94 VA: 0x23FEC94 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x23FED28 Offset: 0x23FED28 VA: 0x23FED28
	public void .ctor() { }

	// RVA: 0x23FEDB0 Offset: 0x23FEDB0 VA: 0x23FEDB0
	public void <>iFixBaseProxy_OnUIInit() { }
}
