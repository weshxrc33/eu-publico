// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIVoucherController : UIBaseController // TypeDefIndex: 24018
{

	// Fields
	protected int m_TotalGemsPrice; // 0xAC
	protected int m_TotalCoinsPrice; // 0xB0
	protected VoucherData m_SelectedVoucherData; // 0xB8
	protected IVoucher m_Voucher; // 0xC0

	// Methods

	//  Slot: 56
	public abstract void OnVoucherListClose();

	//  Slot: 57
	public abstract void OnVoucherItemClick(UiVoucherItemClickContext ctx);

	// RVA: 0x42354CC Offset: 0x42354CC VA: 0x42354CC
	public void RefreshTotalPrice(int totalGemsPrice, int totalCoinsPrice) { }

	//  Slot: 58
	public abstract void OnVoucherBtnClick();

	// RVA: 0x4235540 Offset: 0x4235540 VA: 0x4235540 Slot: 59
	public virtual void RefreshVoucherData(int totalGemsPrice, int totalCoinsPrice, IVoucher voucher) { }

	//  Slot: 60
	public abstract void SetVoucher(uint gemsPrice, uint coinsPrice);

	//  Slot: 61
	public abstract void AdjustWidth(int width);

	// RVA: 0x42324D8 Offset: 0x42324D8 VA: 0x42324D8
	protected void .ctor() { }
}
