// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPetActionItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 22953
{

	// Fields
	private UIPetActionItemView m_View; // 0xC8
	private PetActionData action_info; // 0xD0
	private CSSharedItemData inventoryItem; // 0xD8
	private UIStandardItemMAXBController m_UIStandardItemMAXBController; // 0xE0
	private bool isSelected; // 0xE8

	// Methods

	// RVA: 0x3D44864 Offset: 0x3D44864 VA: 0x3D44864
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D44910 Offset: 0x3D44910 VA: 0x3D44910 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3D4496C Offset: 0x3D4496C VA: 0x3D4496C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D44D04 Offset: 0x3D44D04 VA: 0x3D44D04 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D44DC8 Offset: 0x3D44DC8 VA: 0x3D44DC8 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D44E54 Offset: 0x3D44E54 VA: 0x3D44E54 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D44FB0 Offset: 0x3D44FB0 VA: 0x3D44FB0
	private void PlayAction() { }

	// RVA: 0x3D450EC Offset: 0x3D450EC VA: 0x3D450EC Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3D453EC Offset: 0x3D453EC VA: 0x3D453EC Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3D452F4 Offset: 0x3D452F4 VA: 0x3D452F4
	public void SetHighLightBGState(bool show) { }

	// RVA: 0x3D4545C Offset: 0x3D4545C VA: 0x3D4545C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3D45648 Offset: 0x3D45648 VA: 0x3D45648
	public void RefreshData() { }

	// RVA: 0x3D4599C Offset: 0x3D4599C VA: 0x3D4599C
	private void RefreshPetDownloadInfo() { }

	// RVA: 0x3D45AA4 Offset: 0x3D45AA4 VA: 0x3D45AA4
	public void .ctor() { }

	// RVA: 0x3D45AAC Offset: 0x3D45AAC VA: 0x3D45AAC
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3D45B28 Offset: 0x3D45B28 VA: 0x3D45B28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D45B30 Offset: 0x3D45B30 VA: 0x3D45B30
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D45B38 Offset: 0x3D45B38 VA: 0x3D45B38
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3D45B40 Offset: 0x3D45B40 VA: 0x3D45B40
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
