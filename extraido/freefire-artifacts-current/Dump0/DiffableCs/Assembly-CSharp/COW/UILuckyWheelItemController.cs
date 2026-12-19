// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILuckyWheelItemController : UIBaseController // TypeDefIndex: 22671
{

	// Fields
	private UILuckyWheelItemView m_View; // 0xB0
	private CSLuckyWheelDiscountDesc m_Desc; // 0xB8
	public int Index; // 0xC0
	private UIStandardItemMiniController m_UIStandardItemMiniController; // 0xC8
	private UIModelLuckyWheel m_Model; // 0xD0

	// Methods

	// RVA: 0x3C0F294 Offset: 0x3C0F294 VA: 0x3C0F294
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C0F340 Offset: 0x3C0F340 VA: 0x3C0F340 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C0F5AC Offset: 0x3C0F5AC VA: 0x3C0F5AC
	private void InitView() { }

	// RVA: 0x3C0EBD8 Offset: 0x3C0EBD8 VA: 0x3C0EBD8
	public uint GetUniqueID() { }

	// RVA: 0x3C0B720 Offset: 0x3C0B720 VA: 0x3C0B720
	public void SetViewData(CSLuckyWheelDiscountDesc desc, int index) { }

	// RVA: 0x3C0AAA0 Offset: 0x3C0AAA0 VA: 0x3C0AAA0
	public void ShowView(UILuckyWheelItemController.ViewStage stage) { }

	// RVA: 0x3C0F6B4 Offset: 0x3C0F6B4 VA: 0x3C0F6B4
	private void SetNormalStyle() { }

	// RVA: 0x3C0F810 Offset: 0x3C0F810 VA: 0x3C0F810
	private void SetGrayStyle() { }

	// RVA: 0x3C0E31C Offset: 0x3C0E31C VA: 0x3C0E31C
	public bool IsUsed() { }

	// RVA: 0x3C0BAA0 Offset: 0x3C0BAA0 VA: 0x3C0BAA0
	public void SetResetState() { }

	// RVA: 0x3C0F9A4 Offset: 0x3C0F9A4 VA: 0x3C0F9A4
	private void OnItemBtnClick() { }

	// RVA: 0x3C0FE14 Offset: 0x3C0FE14 VA: 0x3C0FE14
	public void .ctor() { }

	// RVA: 0x3C0FE9C Offset: 0x3C0FE9C VA: 0x3C0FE9C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewStage // TypeDefIndex: 22670
{

	// Fields
	public int value__; // 0x0
	public const UILuckyWheelItemController.ViewStage NORMAL = 0;
	public const UILuckyWheelItemController.ViewStage SELECTED = 1;
	public const UILuckyWheelItemController.ViewStage GET_REWARD = 2;
	public const UILuckyWheelItemController.ViewStage FINISHED = 3;
}
