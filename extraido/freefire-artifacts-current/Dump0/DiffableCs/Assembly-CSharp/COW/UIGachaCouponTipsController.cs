// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGachaCouponTipsController : UIEasyListItemController // TypeDefIndex: 20585
{

	// Fields
	private UIGachaCouponTipsView m_View; // 0xC8
	private UIStandardItemMAXBController m_ItemController; // 0xD0
	private Item m_ItemData; // 0xD8
	private OnFinished m_OnCountDownFinished; // 0xE0

	// Methods

	// RVA: 0x3150FB0 Offset: 0x3150FB0 VA: 0x3150FB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x315105C Offset: 0x315105C VA: 0x315105C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3151214 Offset: 0x3151214 VA: 0x3151214
	public void Refresh() { }

	[IDTag(0)]
	// RVA: 0x31513EC Offset: 0x31513EC VA: 0x31513EC
	public void SetViewData(Item itemData, bool canChoose = true, bool staticTime = true) { }

	[IDTag(1)]
	// RVA: 0x3151968 Offset: 0x3151968 VA: 0x3151968 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x31515E0 Offset: 0x31515E0 VA: 0x31515E0
	private void SetStaticTime() { }

	// RVA: 0x3151AE8 Offset: 0x3151AE8 VA: 0x3151AE8 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3151B7C Offset: 0x3151B7C VA: 0x3151B7C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x31517AC Offset: 0x31517AC VA: 0x31517AC
	private void SetDynamicTime() { }

	// RVA: 0x3151C10 Offset: 0x3151C10 VA: 0x3151C10
	public void SetCountDownFinishedAction(OnFinished action) { }

	// RVA: 0x3151C78 Offset: 0x3151C78 VA: 0x3151C78
	public void .ctor() { }

	// RVA: 0x3151C80 Offset: 0x3151C80 VA: 0x3151C80
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3151C88 Offset: 0x3151C88 VA: 0x3151C88
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x3151C90 Offset: 0x3151C90 VA: 0x3151C90
	public void <>iFixBaseProxy_OnItemBtnSelect() { }
}
