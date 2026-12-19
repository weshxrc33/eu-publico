// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBlockEditEnumPopWndController : UIPopupWindowController // TypeDefIndex: 13881
{

	// Fields
	private UIHudBlockEditEnumPopWndView m_View; // 0xF0
	private UIHudBlockEditEnumPopItemController m_CurrentItem; // 0xF8
	private Dictionary<string, List<UIHudBlockEditEnumPopItemController>> m_CatagoryDic; // 0x100
	private UIPopMenuSmallControler m_PopCtrl; // 0x108
	private List<PopMenuData> m_PopDatas; // 0x110
	private string m_CurrentGroup; // 0x118
	private UIGrid m_Grid; // 0x120

	// Methods

	// RVA: 0x6C7B668 Offset: 0x6C7B668 VA: 0x6C7B668
	public static ResourceID GetResourceID() { }

	// RVA: 0x6C7B70C Offset: 0x6C7B70C VA: 0x6C7B70C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6C7BA28 Offset: 0x6C7BA28 VA: 0x6C7BA28
	private void OnConfirmClick() { }

	// RVA: 0x6C7BA84 Offset: 0x6C7BA84 VA: 0x6C7BA84
	private void OnItemSelect(UIHudBlockEditEnumPopItemController select) { }

	// RVA: 0x6C7BBB8 Offset: 0x6C7BBB8 VA: 0x6C7BBB8
	public void SetView(EBEPopWndType type, List<BEPopWndItemData> datas, BEPopWndItemData current) { }

	// RVA: 0x6C7C7E4 Offset: 0x6C7C7E4 VA: 0x6C7C7E4
	private void OnPopEnumClick() { }

	// RVA: 0x6C7C42C Offset: 0x6C7C42C VA: 0x6C7C42C
	private void OnCatagorySelect(object obj) { }

	// RVA: 0x6C7CBE4 Offset: 0x6C7CBE4 VA: 0x6C7CBE4
	public void .ctor() { }

	// RVA: 0x6C7CC70 Offset: 0x6C7CC70 VA: 0x6C7CC70
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 13880
{

	// Fields
	public UIHudBlockEditEnumPopItemController ctrl; // 0x10
	public UIHudBlockEditEnumPopWndController <>4__this; // 0x18

	// Methods

	// RVA: 0x6D8F4C4 Offset: 0x6D8F4C4 VA: 0x6D8F4C4
	public void .ctor() { }

	// RVA: 0x6D8F4CC Offset: 0x6D8F4CC VA: 0x6D8F4CC
	internal void <SetView>b__0() { }
}
