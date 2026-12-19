// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIIPCollabDetailTipsController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17216
{

	// Fields
	private UIIPCollabDetailTipsView m_View; // 0xB0
	private UIModelInventory m_ModelInventory; // 0xB8
	private UIModelIPCollab m_ModelIPCollab; // 0xC0
	private UILabel m_LimitLabel; // 0xC8
	private UIModelWishList m_ModelWishList; // 0xD0
	private CollabItemDesc m_AvatarDesc; // 0xD8
	private ItemChannelInfo m_TargetItemChannelInfo; // 0xE0
	private int m_Index; // 0xE8

	// Methods

	// RVA: 0x2146A68 Offset: 0x2146A68 VA: 0x2146A68
	public static ResourceID GetResourceID() { }

	// RVA: 0x2146B1C Offset: 0x2146B1C VA: 0x2146B1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2146FB0 Offset: 0x2146FB0 VA: 0x2146FB0
	public void ShowDetailTips(CollabItemDesc avatarDesc, int index, bool hasExtraBundle = false, bool showChangeSetTips = false) { }

	// RVA: 0x2147118 Offset: 0x2147118 VA: 0x2147118
	private void RefreshItemState() { }

	// RVA: 0x21473DC Offset: 0x21473DC VA: 0x21473DC
	private void OnEquipBtnClick() { }

	// RVA: 0x21474F0 Offset: 0x21474F0 VA: 0x21474F0
	private void OnGotoPosClick() { }

	// RVA: 0x21475BC Offset: 0x21475BC VA: 0x21475BC
	private void OnTopBtnClick() { }

	// RVA: 0x2147738 Offset: 0x2147738 VA: 0x2147738
	private void OnChangeSetBtnClick() { }

	// RVA: 0x21479F4 Offset: 0x21479F4 VA: 0x21479F4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2147AE4 Offset: 0x2147AE4 VA: 0x2147AE4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2147B70 Offset: 0x2147B70 VA: 0x2147B70
	public void .ctor() { }

	// RVA: 0x2147C08 Offset: 0x2147C08 VA: 0x2147C08
	public void <>iFixBaseProxy_OnUIInit() { }
}
