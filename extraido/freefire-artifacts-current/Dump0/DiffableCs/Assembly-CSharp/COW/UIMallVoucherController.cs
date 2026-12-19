// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallVoucherController : UIVoucherController // TypeDefIndex: 24012
{

	// Fields
	private UIMallVoucherView m_View; // 0xC8
	private UIVoucherListController m_Ctrl; // 0xD0
	private List<VoucherData> m_VoucherData; // 0xD8
	private const uint ITEM_GREY = 285166668;
	private int m_Width; // 0xE0

	// Methods

	// RVA: 0x422FCD4 Offset: 0x422FCD4 VA: 0x422FCD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x422FD80 Offset: 0x422FD80 VA: 0x422FD80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x42304CC Offset: 0x42304CC VA: 0x42304CC Slot: 60
	public override void SetVoucher(uint gemsPrice, uint coinsPrice) { }

	// RVA: 0x42311DC Offset: 0x42311DC VA: 0x42311DC Slot: 56
	public override void OnVoucherListClose() { }

	// RVA: 0x423125C Offset: 0x423125C VA: 0x423125C Slot: 57
	public override void OnVoucherItemClick(UiVoucherItemClickContext ctx) { }

	// RVA: 0x4231694 Offset: 0x4231694 VA: 0x4231694 Slot: 58
	public override void OnVoucherBtnClick() { }

	// RVA: 0x4232144 Offset: 0x4232144 VA: 0x4232144 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4232304 Offset: 0x4232304 VA: 0x4232304
	private void SetWidth() { }

	// RVA: 0x4232378 Offset: 0x4232378 VA: 0x4232378 Slot: 61
	public override void AdjustWidth(int width) { }

	// RVA: 0x42323E4 Offset: 0x42323E4 VA: 0x42323E4
	public void .ctor() { }

	// RVA: 0x4232560 Offset: 0x4232560 VA: 0x4232560
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4232568 Offset: 0x4232568 VA: 0x4232568
	public void <>iFixBaseProxy_OnUIDestory() { }
}
