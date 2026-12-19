// Dll : ECAPackage.dll
// Namespace: ECAPackage
[Serializable]
public class ECADefineBase : IECANameLabel, IFormalLogic // TypeDefIndex: 44038
{

	// Fields
	public string Main; // 0x10
	public string m_Name; // 0x18
	public string Type; // 0x20
	public string Value; // 0x28
	public string m_Label; // 0x30
	public string m_LabelKey; // 0x38
	public string m_Tip; // 0x40
	public int m_ApiLevel; // 0x48
	public string m_ScriptName; // 0x50
	protected string m_Category; // 0x58
	public long IntValue; // 0x60
	public float FloatValue; // 0x68
	public List<ECADefineBase> Items; // 0x70
	public List<ECADefineBase> Attributes; // 0x78
	public int ModuleID; // 0x80
	public string m_ModuleLib; // 0x88
	public int m_ApiTarget; // 0x90
	public string[] Addable; // 0x98
	public string[] Conflicts; // 0xA0
	public bool ListenOnly; // 0xA8
	public ECADefineBase Parent; // 0xB0

	// Properties
	public string ScriptName { get; }
	public int Int32Value { get; }
	public string CategoryLabel { get; }
	public string Label { get; set; }
	public string Name { get; }
	public string Category { get; set; }
	public string Tip { get; set; }
	private FormalLogicOperator ECAPackage.IFormalLogic.Operator { get; }

	// Methods

	// RVA: 0x780435C Offset: 0x780435C VA: 0x780435C
	public void .ctor(string main, string name, string type) { }

	// RVA: 0x781244C Offset: 0x781244C VA: 0x781244C Slot: 3
	public override string ToString() { }

	// RVA: 0x7812454 Offset: 0x7812454 VA: 0x7812454
	public string get_ScriptName() { }

	// RVA: 0x7812490 Offset: 0x7812490 VA: 0x7812490
	public int get_Int32Value() { }

	// RVA: 0x7812498 Offset: 0x7812498 VA: 0x7812498
	public ECADefineBase GetItem(string name) { }

	// RVA: 0x7812608 Offset: 0x7812608 VA: 0x7812608 Slot: 8
	public virtual void PostLoad(ECADescriptionFile descriptionFile) { }

	// RVA: 0x78043C0 Offset: 0x78043C0 VA: 0x78043C0
	public void SetValue(string value) { }

	// RVA: 0x7812B9C Offset: 0x7812B9C VA: 0x7812B9C
	public void SetLabel(string rawLabel) { }

	// RVA: 0x7812CF4 Offset: 0x7812CF4 VA: 0x7812CF4
	private string getLabelKey(string rawLabel) { }

	// RVA: 0x780BF90 Offset: 0x780BF90 VA: 0x780BF90
	public string get_CategoryLabel() { }

	// RVA: 0x780B480 Offset: 0x780B480 VA: 0x780B480 Slot: 5
	public string get_Label() { }

	// RVA: 0x7812D88 Offset: 0x7812D88 VA: 0x7812D88
	public void set_Label(string value) { }

	// RVA: 0x7812D90 Offset: 0x7812D90 VA: 0x7812D90 Slot: 4
	public string get_Name() { }

	// RVA: 0x7812D98 Offset: 0x7812D98 VA: 0x7812D98
	public string get_Category() { }

	// RVA: 0x7812DA0 Offset: 0x7812DA0 VA: 0x7812DA0
	public void set_Category(string value) { }

	// RVA: 0x7812DA8 Offset: 0x7812DA8 VA: 0x7812DA8 Slot: 6
	public string get_Tip() { }

	// RVA: 0x7812DB0 Offset: 0x7812DB0 VA: 0x7812DB0
	public void set_Tip(string value) { }

	// RVA: 0x7812DB8 Offset: 0x7812DB8 VA: 0x7812DB8 Slot: 7
	private FormalLogicOperator ECAPackage.IFormalLogic.get_Operator() { }

	// RVA: 0x7812DC0 Offset: 0x7812DC0 VA: 0x7812DC0 Slot: 9
	public virtual void DoLoc(ECADescriptionFile description) { }
}
