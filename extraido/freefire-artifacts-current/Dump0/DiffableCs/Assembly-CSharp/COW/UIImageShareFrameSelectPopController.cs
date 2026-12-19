// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIImageShareFrameSelectPopController : UIPopupWindowController, IEasyList // TypeDefIndex: 22339
{

	// Fields
	private UIImageShareFrameSelectPopView m_View; // 0xF0
	private UIModelTakePhoto m_ModelTakePhoto; // 0xF8
	private List<FrameSelectItemData> m_ItemDatas; // 0x100

	// Methods

	// RVA: 0x3A44AA0 Offset: 0x3A44AA0 VA: 0x3A44AA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A44B4C Offset: 0x3A44B4C VA: 0x3A44B4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A44E00 Offset: 0x3A44E00 VA: 0x3A44E00 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A44E64 Offset: 0x3A44E64 VA: 0x3A44E64
	public void SetViewData(bool isVertical, uint CurFrameItemID) { }

	// RVA: 0x3A4538C Offset: 0x3A4538C VA: 0x3A4538C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3A454C0 Offset: 0x3A454C0 VA: 0x3A454C0 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3A45530 Offset: 0x3A45530 VA: 0x3A45530
	public void .ctor() { }

	// RVA: 0x3A455BC Offset: 0x3A455BC VA: 0x3A455BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A455C4 Offset: 0x3A455C4 VA: 0x3A455C4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
