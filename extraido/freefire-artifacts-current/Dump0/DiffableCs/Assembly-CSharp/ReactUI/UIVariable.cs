// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[Serializable]
public sealed class UIVariable // TypeDefIndex: 2490
{

	// Fields
	[SerializeField]
	private string name; // 0x10
	[SerializeField]
	private UIVariableType type; // 0x18
	[SerializeField]
	private bool booleanValue; // 0x1C
	[SerializeField]
	private long integerValue; // 0x20
	[SerializeField]
	private float floatValue; // 0x28
	[SerializeField]
	private string stringValue; // 0x30
	[SerializeField]
	private IList arrayValue; // 0x38
	private object objectValue; // 0x40
	private List<UIVariableBind> binderList; // 0x48
	private Action actionOnValueChanged; // 0x50
	private Action actionOnValueInit; // 0x58

	// Properties
	public string Name { get; }
	public UIVariableType Type { get; set; }
	public object ValueObject { get; }
	public ICollection<UIVariableBind> Binds { get; }

	// Methods

	// RVA: 0x231C160 Offset: 0x231C160 VA: 0x231C160
	public string get_Name() { }

	// RVA: 0x231C168 Offset: 0x231C168 VA: 0x231C168
	public UIVariableType get_Type() { }

	// RVA: 0x231C170 Offset: 0x231C170 VA: 0x231C170
	public void set_Type(UIVariableType value) { }

	// RVA: 0x231C178 Offset: 0x231C178 VA: 0x231C178
	public object get_ValueObject() { }

	// RVA: 0x231C2B4 Offset: 0x231C2B4 VA: 0x231C2B4
	public ICollection<UIVariableBind> get_Binds() { }

	// RVA: 0x231A4CC Offset: 0x231A4CC VA: 0x231A4CC
	public void add_OnValueChanged(Action value) { }

	// RVA: 0x231A7D4 Offset: 0x231A7D4 VA: 0x231A7D4
	public void remove_OnValueChanged(Action value) { }

	// RVA: 0x231A580 Offset: 0x231A580 VA: 0x231A580
	public void add_OnValueInitialized(Action value) { }

	// RVA: 0x231A888 Offset: 0x231A888 VA: 0x231A888
	public void remove_OnValueInitialized(Action value) { }

	// RVA: 0x231C2BC Offset: 0x231C2BC VA: 0x231C2BC
	public bool GetBoolean() { }

	// RVA: 0x231B3A4 Offset: 0x231B3A4 VA: 0x231B3A4
	public int GetInteger() { }

	// RVA: 0x231C2C4 Offset: 0x231C2C4 VA: 0x231C2C4
	public long GetLongVal() { }

	// RVA: 0x231C2CC Offset: 0x231C2CC VA: 0x231C2CC
	public float GetFloat() { }

	// RVA: 0x231C2D4 Offset: 0x231C2D4 VA: 0x231C2D4
	public string GetString() { }

	// RVA: 0x231C2DC Offset: 0x231C2DC VA: 0x231C2DC
	public IList GetArray() { }

	// RVA: 0x231BA94 Offset: 0x231BA94 VA: 0x231BA94
	public void SetBoolean(bool value, bool forceSet = false) { }

	// RVA: 0x231BAC4 Offset: 0x231BAC4 VA: 0x231BAC4
	public void SetInteger(long value, bool forceSet = false) { }

	// RVA: 0x231BAF4 Offset: 0x231BAF4 VA: 0x231BAF4
	public void SetFloat(float value, bool forceSet = false) { }

	// RVA: 0x231BBAC Offset: 0x231BBAC VA: 0x231BBAC
	public void SetString(string value, bool forceSet = false) { }

	// RVA: 0x231C300 Offset: 0x231C300 VA: 0x231C300
	public void SetArray(IList value) { }

	// RVA: 0x231C348 Offset: 0x231C348 VA: 0x231C348
	public void SetObject(object value) { }

	// RVA: 0x231C390 Offset: 0x231C390 VA: 0x231C390
	public void AddBind(UIVariableBind bind) { }

	// RVA: 0x231C49C Offset: 0x231C49C VA: 0x231C49C
	public void RemoveBind(UIVariableBind bind) { }

	// RVA: 0x231C2E4 Offset: 0x231C2E4 VA: 0x231C2E4
	internal void InvokeValueChange() { }

	// RVA: 0x231C500 Offset: 0x231C500 VA: 0x231C500
	internal void InvokeValueInit() { }

	// RVA: 0x231AE40 Offset: 0x231AE40 VA: 0x231AE40
	public void ResetValue() { }

	// RVA: 0x231C51C Offset: 0x231C51C VA: 0x231C51C
	public void .ctor() { }
}
