// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPetNormalGridController : UIBaseController, IEasyList // TypeDefIndex: 22969
{

	// Fields
	private UIPetNormalScrollViewView m_View; // 0xB0
	private UIShowType m_ShowGridFlag; // 0xB8

	// Methods

	// RVA: 0x3D53FC8 Offset: 0x3D53FC8 VA: 0x3D53FC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D54074 Offset: 0x3D54074 VA: 0x3D54074 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D54248 Offset: 0x3D54248 VA: 0x3D54248 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D542AC Offset: 0x3D542AC VA: 0x3D542AC
	public void ShowActionGridList(List<PetActionData> dataShowList) { }

	// RVA: 0x3D543B0 Offset: 0x3D543B0 VA: 0x3D543B0
	public void ShowSkinGridList(List<PetSkinData> dataShowList) { }

	// RVA: 0x3D544B8 Offset: 0x3D544B8 VA: 0x3D544B8 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: -1 Offset: -1
	public void ShowItemAtIndex<T>(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E70BC Offset: 0x79E70BC VA: 0x79E70BC
	|-UIPetNormalGridController.ShowItemAtIndex<object>
	*/

	// RVA: 0x3D54744 Offset: 0x3D54744 VA: 0x3D54744 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3D547B4 Offset: 0x3D547B4 VA: 0x3D547B4
	public void .ctor() { }

	// RVA: 0x3D5483C Offset: 0x3D5483C VA: 0x3D5483C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D54844 Offset: 0x3D54844 VA: 0x3D54844
	public void <>iFixBaseProxy_OnUIDestory() { }
}
