// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIVoucherItemController : UIEasyListItemController // TypeDefIndex: 24020
{

	// Fields
	protected EVoucherState m_State; // 0xC8
	protected VoucherData m_Data; // 0xD0
	protected uint m_ItemPrice; // 0xD8
	protected uint m_ItemGemsPrice; // 0xDC
	protected uint m_ItemCoinsPrice; // 0xE0
	protected VoucherData m_SelectedVoucher; // 0xE8
	protected const uint ITEM_GREY = 285179775;

	// Methods

	// RVA: 0x42355C8 Offset: 0x42355C8 VA: 0x42355C8 Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x42357EC Offset: 0x42357EC VA: 0x42357EC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	//  Slot: 64
	public abstract void RefreshView();

	// RVA: 0x4235964 Offset: 0x4235964 VA: 0x4235964
	public void SetVoucherData(uint itemGemsPrice, uint itemCoinsPrice, VoucherData selectedVoucher) { }

	//  Slot: 65
	public abstract void AdjustWidth(int width);

	// RVA: 0x4232D58 Offset: 0x4232D58 VA: 0x4232D58
	protected void .ctor() { }

	// RVA: 0x42359F4 Offset: 0x42359F4 VA: 0x42359F4
	public void <>iFixBaseProxy_OnItemBtnClick() { }
}
