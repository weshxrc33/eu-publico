// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2PrimeGiftContainerController : UIBaseController, IEasyList // TypeDefIndex: 22698
{

	// Fields
	private UIMallV2PrimeGiftContainerView m_View; // 0xB0
	private List<PrimeStoreItemDesc> m_DataList; // 0xB8
	private UIEasyListItemController m_CurrentItem; // 0xC0

	// Methods

	// RVA: 0x3C1B62C Offset: 0x3C1B62C VA: 0x3C1B62C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C1B6D8 Offset: 0x3C1B6D8 VA: 0x3C1B6D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C1B954 Offset: 0x3C1B954 VA: 0x3C1B954 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3C1B9B8 Offset: 0x3C1B9B8 VA: 0x3C1B9B8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3C1BA1C Offset: 0x3C1BA1C VA: 0x3C1BA1C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3C1BA80 Offset: 0x3C1BA80 VA: 0x3C1BA80
	public void SetViewData(List<PrimeStoreItemDesc> primeGiftInfoList) { }

	// RVA: 0x3C1BB7C Offset: 0x3C1BB7C VA: 0x3C1BB7C Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3C1BC5C Offset: 0x3C1BC5C VA: 0x3C1BC5C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3C1BCCC Offset: 0x3C1BCCC VA: 0x3C1BCCC
	internal void SelectItem(int index, bool force = false) { }

	// RVA: 0x3C1BFD0 Offset: 0x3C1BFD0 VA: 0x3C1BFD0
	public void .ctor() { }

	// RVA: 0x3C1C058 Offset: 0x3C1C058 VA: 0x3C1C058
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C1C060 Offset: 0x3C1C060 VA: 0x3C1C060
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3C1C068 Offset: 0x3C1C068 VA: 0x3C1C068
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3C1C070 Offset: 0x3C1C070 VA: 0x3C1C070
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
