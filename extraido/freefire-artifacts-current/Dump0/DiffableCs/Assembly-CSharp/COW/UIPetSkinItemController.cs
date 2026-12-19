// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPetSkinItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 22975
{

	// Fields
	private UIPetSkinItemView m_View; // 0xC8
	private PetSkinData skin_info; // 0xD0
	private CSSharedItemData inventoryItem; // 0xD8
	private UIStandardItemMAXBController m_UIStandardItemMAXBController; // 0xE0
	private bool m_IsSelected; // 0xE8
	private UIPetInfoController m_UIPetInfoController; // 0xF0

	// Methods

	// RVA: 0x3D5808C Offset: 0x3D5808C VA: 0x3D5808C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D58138 Offset: 0x3D58138 VA: 0x3D58138 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3D58194 Offset: 0x3D58194 VA: 0x3D58194 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D58588 Offset: 0x3D58588 VA: 0x3D58588 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D586F4 Offset: 0x3D586F4 VA: 0x3D586F4 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D58A2C Offset: 0x3D58A2C VA: 0x3D58A2C
	private void SelectSkin() { }

	// RVA: 0x3D58B30 Offset: 0x3D58B30 VA: 0x3D58B30 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3D58E78 Offset: 0x3D58E78 VA: 0x3D58E78 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3D58934 Offset: 0x3D58934 VA: 0x3D58934
	public void SetHighLightBGState(bool show) { }

	// RVA: 0x3D58EE8 Offset: 0x3D58EE8 VA: 0x3D58EE8
	private void RefreshPetDownloadInfo() { }

	// RVA: 0x3D58FF0 Offset: 0x3D58FF0 VA: 0x3D58FF0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3D591DC Offset: 0x3D591DC VA: 0x3D591DC
	public void RefreshData() { }

	// RVA: 0x3D595E0 Offset: 0x3D595E0 VA: 0x3D595E0 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D546D4 Offset: 0x3D546D4 VA: 0x3D546D4
	public void SetPetInfoController(UIPetInfoController ctrl) { }

	// RVA: 0x3D5966C Offset: 0x3D5966C VA: 0x3D5966C
	public void .ctor() { }

	// RVA: 0x3D59674 Offset: 0x3D59674 VA: 0x3D59674
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3D596F0 Offset: 0x3D596F0 VA: 0x3D596F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D596F8 Offset: 0x3D596F8 VA: 0x3D596F8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D59700 Offset: 0x3D59700 VA: 0x3D59700
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3D59708 Offset: 0x3D59708 VA: 0x3D59708
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
