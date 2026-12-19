// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallVoucherV2Controller : UIVoucherController // TypeDefIndex: 24015
{

	// Fields
	private UIMallVoucherV2View m_View; // 0xC8
	private UIVoucherListV2Controller m_Ctrl; // 0xD0
	private List<VoucherData> m_VoucherData; // 0xD8
	private int m_Width; // 0xE0
	[CompilerGenerated]
	private bool <HasVoucher>k__BackingField; // 0xE4
	private bool m_IsShowIcon; // 0xE5

	// Properties
	public bool HasVoucher { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4233540 Offset: 0x4233540 VA: 0x4233540
	public bool get_HasVoucher() { }

	[CompilerGenerated]
	// RVA: 0x4233548 Offset: 0x4233548 VA: 0x4233548
	private void set_HasVoucher(bool value) { }

	// RVA: 0x4233550 Offset: 0x4233550 VA: 0x4233550
	public static ResourceID GetResourceID() { }

	// RVA: 0x4233604 Offset: 0x4233604 VA: 0x4233604 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4233C2C Offset: 0x4233C2C VA: 0x4233C2C Slot: 60
	public override void SetVoucher(uint gemsPrice, uint coinsPrice) { }

	// RVA: 0x42347A4 Offset: 0x42347A4 VA: 0x42347A4 Slot: 56
	public override void OnVoucherListClose() { }

	// RVA: 0x4234800 Offset: 0x4234800 VA: 0x4234800 Slot: 57
	public override void OnVoucherItemClick(UiVoucherItemClickContext ctx) { }

	// RVA: 0x4234C78 Offset: 0x4234C78 VA: 0x4234C78 Slot: 58
	public override void OnVoucherBtnClick() { }

	// RVA: 0x4235004 Offset: 0x4235004 VA: 0x4235004 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4235150 Offset: 0x4235150 VA: 0x4235150
	private void SetWidth() { }

	// RVA: 0x42351C4 Offset: 0x42351C4 VA: 0x42351C4 Slot: 61
	public override void AdjustWidth(int width) { }

	// RVA: 0x4235230 Offset: 0x4235230 VA: 0x4235230
	public void .ctor() { }

	// RVA: 0x4235328 Offset: 0x4235328 VA: 0x4235328
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4235330 Offset: 0x4235330 VA: 0x4235330
	public void <>iFixBaseProxy_OnUIDestory() { }
}
