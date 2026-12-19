// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewVaultSecondTabItemController : UIEasyListItemController // TypeDefIndex: 22872
{

	// Fields
	private UINewVaultSecondTabItemView m_View; // 0xC8
	private UINewVaultSecondTabItemViewData m_data; // 0xD0
	private Func<UIModelNewVault.eSecondTab, uint> m_GetUGCInGameEquippedFashionItemID; // 0xD8

	// Methods

	// RVA: 0x3CFE1D8 Offset: 0x3CFE1D8 VA: 0x3CFE1D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CFDFE0 Offset: 0x3CFDFE0 VA: 0x3CFDFE0
	public void SetUGCInGameDataSource(Func<UIModelNewVault.eSecondTab, uint> getEquippedFashionItemID) { }

	// RVA: 0x3CFE9D8 Offset: 0x3CFE9D8 VA: 0x3CFE9D8
	private void RefreshRedPoint() { }

	// RVA: 0x3CFEA88 Offset: 0x3CFEA88 VA: 0x3CFEA88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CFEDB8 Offset: 0x3CFEDB8 VA: 0x3CFEDB8
	private void OnSlotsUpdata(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x3CFEE2C Offset: 0x3CFEE2C VA: 0x3CFEE2C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3CFEF00 Offset: 0x3CFEF00 VA: 0x3CFEF00 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3CFEF9C Offset: 0x3CFEF9C VA: 0x3CFEF9C
	public void RefreshClothesSetIcon() { }

	// RVA: 0x3CFF4F4 Offset: 0x3CFF4F4 VA: 0x3CFF4F4
	public void SetNewTipsActive(bool active) { }

	// RVA: 0x3CFF570 Offset: 0x3CFF570 VA: 0x3CFF570
	public void RefreshClothIcon(UIModelAvatarBase.EWardrobeType wardrobeType, UIModelNewVault.eSecondTab tab) { }

	// RVA: 0x3CFF25C Offset: 0x3CFF25C VA: 0x3CFF25C
	private bool TryRefreshEquippedFashionIcon(UIModelNewVault.eSecondTab tab) { }

	// RVA: 0x3CFF9A0 Offset: 0x3CFF9A0 VA: 0x3CFF9A0
	private void RefreshClothGrayState() { }

	// RVA: 0x3CFE83C Offset: 0x3CFE83C VA: 0x3CFE83C
	public void RefreshGrayState() { }

	// RVA: 0x3CFFB7C Offset: 0x3CFFB7C VA: 0x3CFFB7C
	private void RefreshCollectionIcon() { }

	// RVA: 0x3D00124 Offset: 0x3D00124 VA: 0x3D00124
	private void RefreshContEquipSecondIcon() { }

	// RVA: 0x3D0028C Offset: 0x3D0028C VA: 0x3D0028C
	private void RefreshEmoteIcon() { }

	// RVA: 0x3CFE284 Offset: 0x3CFE284 VA: 0x3CFE284
	public void RefreshIcon() { }

	// RVA: 0x3D003F4 Offset: 0x3D003F4 VA: 0x3D003F4
	private void OnRefreshIcon() { }

	// RVA: 0x3D00450 Offset: 0x3D00450 VA: 0x3D00450
	public void CheckTip() { }

	// RVA: 0x3D004B0 Offset: 0x3D004B0 VA: 0x3D004B0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3D00848 Offset: 0x3D00848 VA: 0x3D00848
	public void RefreshMultiSelectEquip() { }

	// RVA: 0x3D00A98 Offset: 0x3D00A98 VA: 0x3D00A98
	public void .ctor() { }

	// RVA: 0x3D00AA0 Offset: 0x3D00AA0 VA: 0x3D00AA0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D00AA8 Offset: 0x3D00AA8 VA: 0x3D00AA8
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3D00AB0 Offset: 0x3D00AB0 VA: 0x3D00AB0
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
