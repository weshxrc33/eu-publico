// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemEditAttributeUIDataPopMenu : ItemEditAttributeUIData // TypeDefIndex: 389
{

	// Fields
	private List<string> m_OptionShowTxtKey; // 0x18
	private List<int> m_OptionValue; // 0x20
	private int m_CurUIValue; // 0x28
	private bool m_ShowButton; // 0x2C
	private string m_BtnIcon; // 0x30
	private string m_TipTxtKey; // 0x38
	private Action<int> m_ButtonCallBack; // 0x40

	// Properties
	public List<string> OptionShowTxtKey { get; }
	public List<int> OptionValue { get; }
	public int CurUIValue { get; set; }
	public bool ShowButton { get; }
	public string BtnIcon { get; }
	public string TipTxtKey { get; }
	public Action<int> ButtonCallBack { get; }

	// Methods

	// RVA: 0x2ABA7F0 Offset: 0x2ABA7F0 VA: 0x2ABA7F0 Slot: 4
	public override SceneEditItemAttributeUIType GetUIType() { }

	// RVA: 0x2ABA7F8 Offset: 0x2ABA7F8 VA: 0x2ABA7F8
	public List<string> get_OptionShowTxtKey() { }

	// RVA: 0x2ABA800 Offset: 0x2ABA800 VA: 0x2ABA800
	public List<int> get_OptionValue() { }

	// RVA: 0x2ABA808 Offset: 0x2ABA808 VA: 0x2ABA808
	public int get_CurUIValue() { }

	// RVA: 0x2ABA810 Offset: 0x2ABA810 VA: 0x2ABA810
	public void set_CurUIValue(int value) { }

	// RVA: 0x2ABA8A4 Offset: 0x2ABA8A4 VA: 0x2ABA8A4
	public bool get_ShowButton() { }

	// RVA: 0x2ABA8AC Offset: 0x2ABA8AC VA: 0x2ABA8AC
	public string get_BtnIcon() { }

	// RVA: 0x2ABA8B4 Offset: 0x2ABA8B4 VA: 0x2ABA8B4
	public string get_TipTxtKey() { }

	// RVA: 0x2ABA8BC Offset: 0x2ABA8BC VA: 0x2ABA8BC
	public Action<int> get_ButtonCallBack() { }

	// RVA: 0x2AB9034 Offset: 0x2AB9034 VA: 0x2AB9034
	public void ScriptObjectDataToUIData(string attributeTitleNameKey, List<string> optionShowTxtKey, List<int> optionValue, int defaultValue, bool showButton = false, string btnIcon = "", Action<int> btnCallback, string tipTexKey) { }

	// RVA: 0x2ABA8C4 Offset: 0x2ABA8C4 VA: 0x2ABA8C4 Slot: 5
	public override void UIChangeCallBack(object param, int valueOrder = 1) { }

	// RVA: 0x2ABAA08 Offset: 0x2ABAA08 VA: 0x2ABAA08 Slot: 6
	public override ItemEditAttributeCacheValueBase GetItemEditAttributeCacheValue() { }

	// RVA: 0x2AB8F20 Offset: 0x2AB8F20 VA: 0x2AB8F20
	public void .ctor() { }
}
