// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemEditAttributeUIDataHorizontalSelect : ItemEditAttributeUIData // TypeDefIndex: 388
{

	// Fields
	private List<string> m_OptionShowTxtKey; // 0x18
	private List<int> m_OptionValue; // 0x20
	private int m_CurUIValue; // 0x28
	private string m_TipTxtKey; // 0x30

	// Properties
	public List<string> OptionShowTxtKey { get; }
	public List<int> OptionValue { get; }
	public int CurUIValue { get; set; }
	public string TipTxtKey { get; }

	// Methods

	// RVA: 0x2ABA584 Offset: 0x2ABA584 VA: 0x2ABA584 Slot: 4
	public override SceneEditItemAttributeUIType GetUIType() { }

	// RVA: 0x2ABA58C Offset: 0x2ABA58C VA: 0x2ABA58C
	public List<string> get_OptionShowTxtKey() { }

	// RVA: 0x2ABA594 Offset: 0x2ABA594 VA: 0x2ABA594
	public List<int> get_OptionValue() { }

	// RVA: 0x2ABA59C Offset: 0x2ABA59C VA: 0x2ABA59C
	public int get_CurUIValue() { }

	// RVA: 0x2ABA5A4 Offset: 0x2ABA5A4 VA: 0x2ABA5A4
	private void set_CurUIValue(int value) { }

	// RVA: 0x2ABA638 Offset: 0x2ABA638 VA: 0x2ABA638
	public string get_TipTxtKey() { }

	// RVA: 0x2AB85C4 Offset: 0x2AB85C4 VA: 0x2AB85C4
	public void ScriptObjectDataToUIData(string attributeTitleNameKey, List<string> optionShowTxtKey, List<int> optionValue, int defaultValue, string tipTexKey) { }

	// RVA: 0x2ABA640 Offset: 0x2ABA640 VA: 0x2ABA640 Slot: 5
	public override void UIChangeCallBack(object param, int valueOrder = 1) { }

	// RVA: 0x2ABA784 Offset: 0x2ABA784 VA: 0x2ABA784 Slot: 6
	public override ItemEditAttributeCacheValueBase GetItemEditAttributeCacheValue() { }

	// RVA: 0x2AB84E4 Offset: 0x2AB84E4 VA: 0x2AB84E4
	public void .ctor() { }
}
