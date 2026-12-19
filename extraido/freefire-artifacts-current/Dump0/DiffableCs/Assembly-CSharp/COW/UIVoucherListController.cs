// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIVoucherListController : UIPopupWindowController, IEasyList // TypeDefIndex: 24021
{

	// Fields
	private UIVoucherListView m_View; // 0xF0
	private List<VoucherData> m_VoucherDataList; // 0xF8
	private UIClickMask m_ClickMask; // 0x100
	private int m_TotalGemsPrice; // 0x108
	private int m_TotalCoinsPrice; // 0x10C
	private VoucherData m_VoucherData; // 0x110
	private Func<Transform, UIVoucherItemController> m_CustomItemCreator; // 0x118
	private int m_Width; // 0x120
	private int[] m_VoucherBorderSize; // 0x128
	private const int m_VoucherItemSize = 50;

	// Methods

	// RVA: 0x42359FC Offset: 0x42359FC VA: 0x42359FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x4235AA8 Offset: 0x4235AA8 VA: 0x4235AA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4235D44 Offset: 0x4235D44 VA: 0x4235D44
	private void OnVoucherItemClick(UiVoucherItemClickContext ctx) { }

	// RVA: 0x4235DC4 Offset: 0x4235DC4 VA: 0x4235DC4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x4235E90 Offset: 0x4235E90 VA: 0x4235E90 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4231AF4 Offset: 0x4231AF4 VA: 0x4231AF4
	public void SetData(int totalGemsPrice, int totalCoinsPrice, VoucherData selectedVoucher, Func<Transform, UIVoucherItemController> customItemCreator) { }

	// RVA: 0x4235FEC Offset: 0x4235FEC VA: 0x4235FEC Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x4236170 Offset: 0x4236170 VA: 0x4236170 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x4231A54 Offset: 0x4231A54 VA: 0x4231A54
	public void AdjustWidth(int width) { }

	// RVA: 0x42361E0 Offset: 0x42361E0 VA: 0x42361E0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x42362D0 Offset: 0x42362D0 VA: 0x42362D0
	private int <SetData>b__15_0(VoucherData a, VoucherData b) { }

	// RVA: 0x4236418 Offset: 0x4236418 VA: 0x4236418
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4236420 Offset: 0x4236420 VA: 0x4236420
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x4236428 Offset: 0x4236428 VA: 0x4236428
	public void <>iFixBaseProxy_OnUIDestory() { }
}
