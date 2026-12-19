// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardSubTabItemController : UIBaseController, ITipsDelegate // TypeDefIndex: 19237
{

	// Fields
	protected UIStandardSubTabItemView m_View; // 0xB0
	protected StandardSubTabItemViewData m_Data; // 0xB8
	private int m_Index; // 0xC0
	public UIStandardTabItemController mainTab; // 0xC8
	private List<int> tipList; // 0xD0

	// Methods

	// RVA: 0x2B00150 Offset: 0x2B00150 VA: 0x2B00150
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B001FC Offset: 0x2B001FC VA: 0x2B001FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B00458 Offset: 0x2B00458 VA: 0x2B00458 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2B0062C Offset: 0x2B0062C VA: 0x2B0062C Slot: 57
	public virtual void SetViewData(StandardSubTabItemViewData data, int data_index) { }

	// RVA: 0x2B0085C Offset: 0x2B0085C VA: 0x2B0085C
	public void RefreshTabName(string tabName) { }

	// RVA: 0x2B008F4 Offset: 0x2B008F4 VA: 0x2B008F4
	public object GetExtraPara() { }

	// RVA: 0x2B0095C Offset: 0x2B0095C VA: 0x2B0095C Slot: 58
	public virtual void SetExtraView(bool isLast) { }

	// RVA: 0x2B009C0 Offset: 0x2B009C0 VA: 0x2B009C0
	private void OnItemBtnSelect() { }

	// RVA: 0x2B00EA8 Offset: 0x2B00EA8 VA: 0x2B00EA8
	public void UpdateSelectState(bool isSelect) { }

	// RVA: 0x2B01068 Offset: 0x2B01068 VA: 0x2B01068
	public void ExecuteBtnTabItemClick() { }

	// RVA: 0x2B010F4 Offset: 0x2B010F4 VA: 0x2B010F4 Slot: 56
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x2B011C0 Offset: 0x2B011C0 VA: 0x2B011C0
	public bool CanShow() { }

	// RVA: 0x2B00B80 Offset: 0x2B00B80 VA: 0x2B00B80
	public bool CanClick(bool notify = false) { }

	// RVA: 0x2B01240 Offset: 0x2B01240 VA: 0x2B01240 Slot: 59
	public virtual void CheckTagState() { }

	// RVA: 0x2B014A8 Offset: 0x2B014A8 VA: 0x2B014A8 Slot: 60
	public virtual void CheckTipButton() { }

	// RVA: 0x2B01674 Offset: 0x2B01674 VA: 0x2B01674
	public void SetLock(bool b) { }

	// RVA: 0x2B016FC Offset: 0x2B016FC VA: 0x2B016FC
	public void RegistTipEvent(ETipsType tipType) { }

	// RVA: 0x2B01850 Offset: 0x2B01850 VA: 0x2B01850
	public void .ctor() { }

	// RVA: 0x2B01908 Offset: 0x2B01908 VA: 0x2B01908
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B01910 Offset: 0x2B01910 VA: 0x2B01910
	public void <>iFixBaseProxy_OnUIDestory() { }
}
