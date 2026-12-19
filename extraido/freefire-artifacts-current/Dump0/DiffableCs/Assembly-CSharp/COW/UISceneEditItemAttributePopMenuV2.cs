// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISceneEditItemAttributePopMenuV2 : UISceneEditItemAttributeControllerBase, IUISceneEditItemAttributeRefreshView, UIPopMenuInterface // TypeDefIndex: 18536
{

	// Fields
	private UISceneEditItemAttributePopMenuView m_View; // 0xC8
	public Action DataInject; // 0xD0
	protected PopUpStyle m_Style; // 0xD8
	protected List<PopMenuData> m_DataList; // 0xE0
	protected List<UIPopMenuItemSmallController> m_UIPopMenuItemSmallControllerList; // 0xE8
	protected bool isShowing; // 0xF0
	protected int m_CellWidth; // 0xF4
	protected float m_MaxShowCount; // 0xF8
	protected PopMenuData m_CurrentSelectData; // 0x100
	protected bool m_Enable; // 0x108
	public const float SPLITLINE = 0.2;
	public const int SMALLCELLHEIGHT = 38;
	protected UIClickMask m_UIClickMask; // 0x110
	private UILabel.Modifier m_Modifier; // 0x118
	private float withButtonPos; // 0x11C
	private float noButtonPos; // 0x120
	private float withButtonPopContainerPos; // 0x124
	private float noButtonPopContainerPos; // 0x128
	private const uint DefaultLabelColor = 285159727;
	private List<PopMenuData> m_PopMenuData; // 0x130
	private string m_TipTxtKey; // 0x138
	private List<string> m_OptionTxtKey; // 0x140
	private List<MutableValue> m_OptionValues; // 0x148
	private int m_CurOptionIndex; // 0x150
	private Action<int> m_ButtonCallBack; // 0x158

	// Properties
	private int CurOptionIndex { get; set; }

	// Methods

	// RVA: 0x27E72FC Offset: 0x27E72FC VA: 0x27E72FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x27E73A8 Offset: 0x27E73A8 VA: 0x27E73A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27E7864 Offset: 0x27E7864 VA: 0x27E7864
	private void InitPopMenu(Action injectDataListAction, ResourceID spriteRes, string Text, PopUpStyle style = 1) { }

	// RVA: 0x27E7AB4 Offset: 0x27E7AB4 VA: 0x27E7AB4 Slot: 60
	public virtual void SetPanelDepth(int depth) { }

	// RVA: 0x27E7BA0 Offset: 0x27E7BA0 VA: 0x27E7BA0 Slot: 61
	public virtual int GetPanelDepth() { }

	// RVA: 0x27E7C10 Offset: 0x27E7C10 VA: 0x27E7C10 Slot: 62
	public virtual void SetEnable(bool enable) { }

	// RVA: 0x27E7D7C Offset: 0x27E7D7C VA: 0x27E7D7C Slot: 63
	public virtual void UpdateSelectDataInfo(ResourceID spriteRes, string Text = "", string spritename = "") { }

	// RVA: 0x27E7990 Offset: 0x27E7990 VA: 0x27E7990
	private void SetStyle(PopUpStyle style) { }

	// RVA: 0x27E8228 Offset: 0x27E8228 VA: 0x27E8228
	public void SetPopViewData(List<PopMenuData> dataList) { }

	// RVA: 0x27E8298 Offset: 0x27E8298 VA: 0x27E8298 Slot: 64
	protected virtual bool CallDataInject() { }

	// RVA: 0x27E8320 Offset: 0x27E8320 VA: 0x27E8320 Slot: 65
	public virtual void ShowPopUpItem() { }

	// RVA: 0x27E9180 Offset: 0x27E9180 VA: 0x27E9180
	private void ShowTips() { }

	// RVA: 0x27E93A4 Offset: 0x27E93A4 VA: 0x27E93A4 Slot: 59
	public void OnClickeMenuItem(PopMenuData data) { }

	// RVA: 0x27E953C Offset: 0x27E953C VA: 0x27E953C
	private void SetSelectedDataAndClose(UiPopmenuitemselectedContext ctx) { }

	// RVA: 0x27E95A0 Offset: 0x27E95A0 VA: 0x27E95A0
	private void SetSelectedParent(UiPopmenuitemparentselectedContext ctx) { }

	// RVA: 0x27E9604 Offset: 0x27E9604 VA: 0x27E9604 Slot: 66
	public virtual void SetCurrentSelectData(PopMenuData data) { }

	// RVA: 0x27E96C4 Offset: 0x27E96C4 VA: 0x27E96C4
	public PopMenuData GetCurrentSelectData() { }

	// RVA: 0x27E9724 Offset: 0x27E9724 VA: 0x27E9724 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x27E9944 Offset: 0x27E9944 VA: 0x27E9944 Slot: 67
	protected virtual void OnPopMenuClose() { }

	// RVA: 0x27E9B78 Offset: 0x27E9B78 VA: 0x27E9B78
	private void set_CurOptionIndex(int value) { }

	// RVA: 0x27E9C50 Offset: 0x27E9C50 VA: 0x27E9C50
	private int get_CurOptionIndex() { }

	// RVA: 0x27E9CB0 Offset: 0x27E9CB0 VA: 0x27E9CB0 Slot: 56
	public override void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27EA4C4 Offset: 0x27EA4C4 VA: 0x27EA4C4
	private void GeneratePopMenuData() { }

	// RVA: 0x27EA7C4 Offset: 0x27EA7C4 VA: 0x27EA7C4
	private void OnItemSelect(object item) { }

	// RVA: 0x27EA984 Offset: 0x27EA984 VA: 0x27EA984
	private void OnClickFunctionButton() { }

	// RVA: 0x27EAA54 Offset: 0x27EAA54 VA: 0x27EAA54 Slot: 57
	public void RefreshView(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27EAC98 Offset: 0x27EAC98 VA: 0x27EAC98 Slot: 58
	public void SetEditMode(UISceneEditItemAttributeEditMode mode) { }

	// RVA: 0x27EAE3C Offset: 0x27EAE3C VA: 0x27EAE3C
	public void .ctor() { }

	// RVA: 0x27EAEEC Offset: 0x27EAEEC VA: 0x27EAEEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27EAEF4 Offset: 0x27EAEF4 VA: 0x27EAEF4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x27EAEFC Offset: 0x27EAEFC VA: 0x27EAEFC
	public void <>iFixBaseProxy_InitShowData(ItemEditAttributeUIData_V2 P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 18535
{

	// Fields
	public string selectedStr; // 0x10

	// Methods

	// RVA: 0x27EA97C Offset: 0x27EA97C VA: 0x27EA97C
	public void .ctor() { }

	// RVA: 0x27EAF04 Offset: 0x27EAF04 VA: 0x27EAF04
	internal bool <OnItemSelect>b__0(string x) { }
}
