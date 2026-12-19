// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2WeaponCDNContainerController : UIBaseController, IEasyList // TypeDefIndex: 17745
{

	// Fields
	private UIMallV2NormalContainerView m_View; // 0xB0
	private Func<Transform, UIEasyListItemController> m_funcOpenItemController; // 0xB8
	private Action<UIEasyListItemController> m_FuncCloseItemController; // 0xC0

	// Methods

	// RVA: 0x242D4F0 Offset: 0x242D4F0 VA: 0x242D4F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x242D59C Offset: 0x242D59C VA: 0x242D59C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x242D78C Offset: 0x242D78C VA: 0x242D78C
	public void SetViewData(Func<Transform, UIEasyListItemController> func, Action<UIEasyListItemController> closeItemCB) { }

	// RVA: 0x242D820 Offset: 0x242D820 VA: 0x242D820
	public UIEasyList GetEasyList() { }

	// RVA: 0x242D888 Offset: 0x242D888 VA: 0x242D888 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x242D914 Offset: 0x242D914 VA: 0x242D914 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x242D9A8 Offset: 0x242D9A8 VA: 0x242D9A8
	public void .ctor() { }

	// RVA: 0x242DA30 Offset: 0x242DA30 VA: 0x242DA30
	public void <>iFixBaseProxy_OnUIInit() { }
}
