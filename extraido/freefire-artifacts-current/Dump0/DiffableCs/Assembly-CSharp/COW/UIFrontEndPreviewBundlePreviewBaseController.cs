// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIFrontEndPreviewBundlePreviewBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewBundlePreviewBaseView>, IEasyList // TypeDefIndex: 24206
{

	// Fields
	private Vector3 m_PreviewScrollViewOriginalPos; // 0xD8
	private Vector4 m_PreviewScrollViewBaseClipRegion; // 0xE4
	private uint m_ClothesSetID; // 0xF4

	// Properties
	public uint ClothesSetID { get; set; }

	// Methods

	// RVA: 0x42F5474 Offset: 0x42F5474 VA: 0x42F5474
	public uint get_ClothesSetID() { }

	// RVA: 0x42F54D4 Offset: 0x42F54D4 VA: 0x42F54D4
	public void set_ClothesSetID(uint value) { }

	// RVA: 0x42F553C Offset: 0x42F553C VA: 0x42F553C Slot: 57
	protected override void InitView() { }

	// RVA: 0x42F56D8 Offset: 0x42F56D8 VA: 0x42F56D8 Slot: 64
	public virtual void OnSetOriginal() { }

	// RVA: 0x42F5744 Offset: 0x42F5744 VA: 0x42F5744 Slot: 65
	public virtual void OnCloseUIExceptMagn() { }

	// RVA: 0x42F57B8 Offset: 0x42F57B8 VA: 0x42F57B8 Slot: 66
	public virtual void OnCloseAllUI() { }

	// RVA: 0x42F5824 Offset: 0x42F5824 VA: 0x42F5824 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x42F5944 Offset: 0x42F5944 VA: 0x42F5944 Slot: 67
	public virtual void RefreshCratePreviewTab(List<BaseItemInfo> list) { }

	// RVA: -1 Offset: -1 Slot: 68
	public virtual void RefreshViewData<DataType>(List<DataType> dataList, bool needResort = true, uint clothesSetID = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D6BDC Offset: 0x79D6BDC VA: 0x79D6BDC
	|-UIFrontEndPreviewBundlePreviewBaseController.RefreshViewData<object>
	|
	|-RVA: 0x79D6E1C Offset: 0x79D6E1C VA: 0x79D6E1C
	|-UIFrontEndPreviewBundlePreviewBaseController.RefreshViewData<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x42F5A84 Offset: 0x42F5A84 VA: 0x42F5A84
	private void OnItemSelected(int index) { }

	// RVA: 0x42F5B88 Offset: 0x42F5B88 VA: 0x42F5B88
	public void RefreshBundlePreviewTab(CSSharedItemDataManager.ItemType type) { }

	// RVA: 0x42F5D8C Offset: 0x42F5D8C VA: 0x42F5D8C Slot: 69
	public virtual void RefreshBundleTitle(bool showBundleTitle) { }

	// RVA: 0x42F5E6C Offset: 0x42F5E6C VA: 0x42F5E6C Slot: 70
	public virtual void ReRearrangePreviewTab() { }

	// RVA: 0x42F5EE0 Offset: 0x42F5EE0 VA: 0x42F5EE0 Slot: 71
	public virtual void ResetPreviewScrollViewBaseClipRegion() { }

	// RVA: 0x42F6104 Offset: 0x42F6104 VA: 0x42F6104 Slot: 58
	protected override void OnSetFrontEndPreviewUIConfigData() { }

	// RVA: 0x42F6178 Offset: 0x42F6178 VA: 0x42F6178 Slot: 72
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x42F6450 Offset: 0x42F6450 VA: 0x42F6450 Slot: 73
	public virtual void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x42F64C0 Offset: 0x42F64C0 VA: 0x42F64C0
	public void SetScrollViewPanelDepth(int depth) { }

	// RVA: 0x42F653C Offset: 0x42F653C VA: 0x42F653C
	protected void .ctor() { }

	// RVA: 0x42F6594 Offset: 0x42F6594 VA: 0x42F6594
	public void <>iFixBaseProxy_InitView() { }

	// RVA: 0x42F659C Offset: 0x42F659C VA: 0x42F659C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x42F65A4 Offset: 0x42F65A4 VA: 0x42F65A4
	public void <>iFixBaseProxy_OnSetFrontEndPreviewUIConfigData() { }
}
