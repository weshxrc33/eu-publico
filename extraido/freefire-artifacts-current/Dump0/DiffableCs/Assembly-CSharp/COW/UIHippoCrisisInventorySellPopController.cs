// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisInventorySellPopController : UIPopupWindowController, IEasyList // TypeDefIndex: 16926
{

	// Fields
	private UIHippoCrisisInventorySellPopView m_View; // 0xF0
	private List<HippoCrisisOutGameItemUIData> m_SellItems; // 0xF8
	private int m_OriginalSelectedCount; // 0x100
	private int m_CurrentSelectedCount; // 0x104
	private int m_CurrentSelectedValue; // 0x108
	private bool m_IsSelled; // 0x10C
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x110
	private Action m_Callback; // 0x118

	// Methods

	// RVA: 0x1FC0190 Offset: 0x1FC0190 VA: 0x1FC0190
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FC023C Offset: 0x1FC023C VA: 0x1FC023C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FC0540 Offset: 0x1FC0540 VA: 0x1FC0540 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x1FC05DC Offset: 0x1FC05DC VA: 0x1FC05DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1FC067C Offset: 0x1FC067C VA: 0x1FC067C
	public void SetViewData() { }

	// RVA: 0x1FC0CD0 Offset: 0x1FC0CD0 VA: 0x1FC0CD0
	public void RegisterCloseCallBack(Action cb) { }

	// RVA: 0x1FC0D40 Offset: 0x1FC0D40 VA: 0x1FC0D40 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1FC0E20 Offset: 0x1FC0E20 VA: 0x1FC0E20 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1FC0E90 Offset: 0x1FC0E90 VA: 0x1FC0E90
	private void OnSellItemChanged(int deltaCount, int deltaValue) { }

	// RVA: 0x1FC0F9C Offset: 0x1FC0F9C VA: 0x1FC0F9C
	private void OnSellBtnClick() { }

	// RVA: 0x1FC09F0 Offset: 0x1FC09F0 VA: 0x1FC09F0
	private void StartGuide() { }

	// RVA: 0x1FC14A0 Offset: 0x1FC14A0 VA: 0x1FC14A0
	public void .ctor() { }

	// RVA: 0x1FC14A8 Offset: 0x1FC14A8 VA: 0x1FC14A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FC14B0 Offset: 0x1FC14B0 VA: 0x1FC14B0
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x1FC14B8 Offset: 0x1FC14B8 VA: 0x1FC14B8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16925
{

	// Fields
	public static readonly UIHippoCrisisInventorySellPopController.<>c <>9; // 0x0
	public static Action <>9__18_0; // 0x8

	// Methods

	// RVA: 0x1FC14C0 Offset: 0x1FC14C0 VA: 0x1FC14C0
	private static void .cctor() { }

	// RVA: 0x1FC1524 Offset: 0x1FC1524 VA: 0x1FC1524
	public void .ctor() { }

	// RVA: 0x1FC152C Offset: 0x1FC152C VA: 0x1FC152C
	internal void <StartGuide>b__18_0() { }
}
