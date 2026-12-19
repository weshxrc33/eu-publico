// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISceneEditItemAttributePopMenu : UIBaseController, UIPopMenuInterface // TypeDefIndex: 18534
{

	// Fields
	private UISceneEditItemAttributePopMenuView m_View; // 0xB0
	public Action DataInject; // 0xB8
	protected PopUpStyle m_Style; // 0xC0
	protected List<PopMenuData> m_DataList; // 0xC8
	protected List<UIPopMenuItemSmallController> m_UIPopMenuItemSmallControllerList; // 0xD0
	protected bool isShowing; // 0xD8
	protected int m_CellWidth; // 0xDC
	protected float m_MaxShowCount; // 0xE0
	protected PopMenuData m_CurrentSelectData; // 0xE8
	protected bool m_Enable; // 0xF0
	public const float SPLITLINE = 0.2;
	public const int SMALLCELLHEIGHT = 38;
	protected UIClickMask m_UIClickMask; // 0xF8
	private UILabel.Modifier m_Modifier; // 0x100
	private const uint DefaultLabelColor = 285159727;
	private List<PopMenuData> m_PopMenuData; // 0x108
	private string m_TipTxtKey; // 0x110
	private Action<object, int> m_ValueChangeCallbackTypeOne; // 0x118
	private List<string> m_OptionTxtKey; // 0x120
	private List<int> m_OptionValues; // 0x128
	private int m_CurOptionIndex; // 0x130
	private string canPickUGCType; // 0x138
	private Action<int> m_ButtonCallBack; // 0x140

	// Properties
	private int CurOptionIndex { get; set; }

	// Methods

	// RVA: 0x27E4238 Offset: 0x27E4238 VA: 0x27E4238
	public static ResourceID GetResourceID() { }

	// RVA: 0x27E42E4 Offset: 0x27E42E4 VA: 0x27E42E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27E47A0 Offset: 0x27E47A0 VA: 0x27E47A0
	private void InitPopMenu(Action injectDataListAction, ResourceID spriteRes, string Text, PopUpStyle style = 1) { }

	// RVA: 0x27E49F0 Offset: 0x27E49F0 VA: 0x27E49F0 Slot: 57
	public virtual void SetPanelDepth(int depth) { }

	// RVA: 0x27E4AA4 Offset: 0x27E4AA4 VA: 0x27E4AA4 Slot: 58
	public virtual int GetPanelDepth() { }

	// RVA: 0x27E4B14 Offset: 0x27E4B14 VA: 0x27E4B14 Slot: 59
	public virtual void SetEnable(bool enable) { }

	// RVA: 0x27E4C80 Offset: 0x27E4C80 VA: 0x27E4C80 Slot: 60
	public virtual void UpdateSelectDataInfo(ResourceID spriteRes, string Text = "", string spritename = "") { }

	// RVA: 0x27E48CC Offset: 0x27E48CC VA: 0x27E48CC
	private void SetStyle(PopUpStyle style) { }

	// RVA: 0x27E512C Offset: 0x27E512C VA: 0x27E512C
	public void SetPopViewData(List<PopMenuData> dataList) { }

	// RVA: 0x27E519C Offset: 0x27E519C VA: 0x27E519C Slot: 61
	protected virtual bool CallDataInject() { }

	// RVA: 0x27E5224 Offset: 0x27E5224 VA: 0x27E5224 Slot: 62
	public virtual void ShowPopUpItem() { }

	// RVA: 0x27E6084 Offset: 0x27E6084 VA: 0x27E6084
	private void ShowTips() { }

	// RVA: 0x27E62A8 Offset: 0x27E62A8 VA: 0x27E62A8 Slot: 56
	public void OnClickeMenuItem(PopMenuData data) { }

	// RVA: 0x27E6440 Offset: 0x27E6440 VA: 0x27E6440
	private void SetSelectedDataAndClose(UiPopmenuitemselectedContext ctx) { }

	// RVA: 0x27E64A4 Offset: 0x27E64A4 VA: 0x27E64A4
	private void SetSelectedParent(UiPopmenuitemparentselectedContext ctx) { }

	// RVA: 0x27E6508 Offset: 0x27E6508 VA: 0x27E6508 Slot: 63
	public virtual void SetCurrentSelectData(PopMenuData data) { }

	// RVA: 0x27E65C8 Offset: 0x27E65C8 VA: 0x27E65C8
	public PopMenuData GetCurrentSelectData() { }

	// RVA: 0x27E6628 Offset: 0x27E6628 VA: 0x27E6628 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x27E6848 Offset: 0x27E6848 VA: 0x27E6848 Slot: 64
	protected virtual void OnPopMenuClose() { }

	// RVA: 0x27E6A7C Offset: 0x27E6A7C VA: 0x27E6A7C
	public void RegisetrValueChangeCallback(Action<object, int> callBack) { }

	// RVA: 0x27E6AEC Offset: 0x27E6AEC VA: 0x27E6AEC
	private void set_CurOptionIndex(int value) { }

	// RVA: 0x27E6BEC Offset: 0x27E6BEC VA: 0x27E6BEC
	private int get_CurOptionIndex() { }

	// RVA: 0x27E6C4C Offset: 0x27E6C4C VA: 0x27E6C4C
	private void GeneratePopMenuData() { }

	// RVA: 0x27E6F4C Offset: 0x27E6F4C VA: 0x27E6F4C
	private void OnItemSelect(object item) { }

	// RVA: 0x27E710C Offset: 0x27E710C VA: 0x27E710C
	private void OnClickFunctionButton() { }

	// RVA: 0x27E71DC Offset: 0x27E71DC VA: 0x27E71DC
	public void .ctor() { }

	// RVA: 0x27E72D8 Offset: 0x27E72D8 VA: 0x27E72D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27E72E0 Offset: 0x27E72E0 VA: 0x27E72E0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 18533
{

	// Fields
	public string selectedStr; // 0x10

	// Methods

	// RVA: 0x27E7104 Offset: 0x27E7104 VA: 0x27E7104
	public void .ctor() { }

	// RVA: 0x27E72E8 Offset: 0x27E72E8 VA: 0x27E72E8
	internal bool <OnItemSelect>b__0(string x) { }
}
