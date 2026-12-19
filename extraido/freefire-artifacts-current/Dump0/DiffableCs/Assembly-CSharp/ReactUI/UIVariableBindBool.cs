// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
public abstract class UIVariableBindBool : UIVariableBind // TypeDefIndex: 2497
{

	// Fields
	[SerializeField]
	[Tooltip("The boolean logic.")]
	private UIVariableBindBool.BooleanLogic booleanLogic; // 0x40
	[Tooltip("The variables for calculate the boolean value.")]
	[SerializeField]
	private UIVariableBindBool.OneVar[] variables; // 0x48
	[SerializeField]
	[Tooltip("Is Reverse")]
	private bool reverse; // 0x50

	// Methods

	// RVA: 0x231CC08 Offset: 0x231CC08 VA: 0x231CC08
	public UIVariable FindVariable(string name) { }

	// RVA: 0x231CA00 Offset: 0x231CA00 VA: 0x231CA00
	protected bool GetResult() { }

	// RVA: 0x231CC0C Offset: 0x231CC0C VA: 0x231CC0C
	private bool GetResultInternal() { }

	//  Slot: 10
	protected abstract void OnValueChanged();

	// RVA: 0x231D330 Offset: 0x231D330 VA: 0x231D330 Slot: 6
	protected override void BindVariables() { }

	// RVA: 0x231D7DC Offset: 0x231D7DC VA: 0x231D7DC Slot: 7
	protected override void UnbindVariables() { }

	// RVA: 0x231CB80 Offset: 0x231CB80 VA: 0x231CB80
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BooleanLogic // TypeDefIndex: 2494
{

	// Fields
	public int value__; // 0x0
	public const UIVariableBindBool.BooleanLogic And = 0;
	public const UIVariableBindBool.BooleanLogic Or = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CompareModeEnum // TypeDefIndex: 2495
{

	// Fields
	public int value__; // 0x0
	public const UIVariableBindBool.CompareModeEnum Less = 0;
	public const UIVariableBindBool.CompareModeEnum LessEqual = 1;
	public const UIVariableBindBool.CompareModeEnum Equal = 2;
	public const UIVariableBindBool.CompareModeEnum Great = 3;
	public const UIVariableBindBool.CompareModeEnum GreatEqual = 4;
	public const UIVariableBindBool.CompareModeEnum Contain = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class OneVar // TypeDefIndex: 2496
{

	// Fields
	[SerializeField]
	[VariableName]
	private string variableName; // 0x10
	[SerializeField]
	private UIVariableBindBool.CompareModeEnum compareMode; // 0x18
	[SerializeField]
	private int referenceInt; // 0x1C
	[SerializeField]
	private float referenceFloat; // 0x20
	[VariableName]
	[SerializeField(true, 85, )]
	private string referenceVariableName; // 0x28
	[SerializeField]
	private bool reverse; // 0x30
	private UIVariable ownerVar; // 0x38
	private UIVariable referenceVar; // 0x40

	// Properties
	public UIVariable ReferenceVar { get; set; }

	// Methods

	// RVA: 0x231DBE4 Offset: 0x231DBE4 VA: 0x231DBE4
	public UIVariable get_ReferenceVar() { }

	// RVA: 0x231DBEC Offset: 0x231DBEC VA: 0x231DBEC
	public void set_ReferenceVar(UIVariable value) { }

	// RVA: 0x231DBF4 Offset: 0x231DBF4 VA: 0x231DBF4
	public string GetRefVariableName() { }

	// RVA: 0x231DBFC Offset: 0x231DBFC VA: 0x231DBFC
	public string GetVariableName() { }

	// RVA: 0x231DC04 Offset: 0x231DC04 VA: 0x231DC04
	public UIVariable GetVariable() { }

	// RVA: 0x231DC0C Offset: 0x231DC0C VA: 0x231DC0C
	public void SetVariable(UIVariable v) { }

	// RVA: 0x231CD14 Offset: 0x231CD14 VA: 0x231CD14
	public bool GetValue() { }

	// RVA: 0x231DC14 Offset: 0x231DC14 VA: 0x231DC14
	public void .ctor() { }
}
