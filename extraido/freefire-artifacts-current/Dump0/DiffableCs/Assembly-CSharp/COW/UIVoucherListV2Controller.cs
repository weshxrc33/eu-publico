// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIVoucherListV2Controller : UIPopupWindowController, IEasyList // TypeDefIndex: 24022
{

	// Fields
	private UIVoucherListV2View m_View; // 0xF0
	private List<VoucherData> m_VoucherDataList; // 0xF8
	private UIClickMask m_ClickMask; // 0x100
	private int m_TotalGemsPrice; // 0x108
	private int m_TotalCoinsPrice; // 0x10C
	private VoucherData m_VoucherData; // 0x110
	private Func<Transform, UIVoucherItemController> m_CustomItemCreator; // 0x118
	private int m_Width; // 0x120
	private int[] m_VoucherBorderSize; // 0x128

	// Methods

	// RVA: 0x4236430 Offset: 0x4236430 VA: 0x4236430
	public static ResourceID GetResourceID() { }

	// RVA: 0x42364E4 Offset: 0x42364E4 VA: 0x42364E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4236780 Offset: 0x4236780 VA: 0x4236780 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x42367FC Offset: 0x42367FC VA: 0x42367FC
	private void OnVoucherItemClick(UiVoucherItemClickContext ctx) { }

	// RVA: 0x423687C Offset: 0x423687C VA: 0x423687C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x4236948 Offset: 0x4236948 VA: 0x4236948 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4236AA4 Offset: 0x4236AA4 VA: 0x4236AA4
	public void SetData(int totalGemsPrice, int totalCoinsPrice, VoucherData selectedVoucher, Func<Transform, UIVoucherItemController> customItemCreator) { }

	// RVA: 0x42371BC Offset: 0x42371BC VA: 0x42371BC
	private void SortVoucherList() { }

	// RVA: 0x42372F0 Offset: 0x42372F0 VA: 0x42372F0 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x4237418 Offset: 0x4237418 VA: 0x4237418 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x4237488 Offset: 0x4237488 VA: 0x4237488
	public void AdjustWidth(int width) { }

	// RVA: 0x4237528 Offset: 0x4237528 VA: 0x4237528
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4237618 Offset: 0x4237618 VA: 0x4237618
	private int <SortVoucherList>b__16_0(VoucherData a, VoucherData b) { }

	// RVA: 0x42377AC Offset: 0x42377AC VA: 0x42377AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x42377B4 Offset: 0x42377B4 VA: 0x42377B4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x42377BC Offset: 0x42377BC VA: 0x42377BC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x42377C4 Offset: 0x42377C4 VA: 0x42377C4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
