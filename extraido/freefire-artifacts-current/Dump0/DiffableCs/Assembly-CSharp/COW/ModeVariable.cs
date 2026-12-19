// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ModeVariable // TypeDefIndex: 25156
{

	// Fields
	public Action OnDataChanged; // 0x10
	public ModeVariable.VariableType VarType; // 0x18
	public int Id; // 0x1C
	public string Name; // 0x20
	public string Rule; // 0x28
	private IDefalutVariableInternalRule DefaultValueInternalRule; // 0x30
	private bool m_BoolValue; // 0x38
	private int m_IntValue; // 0x3C
	private float m_FloatValue; // 0x40
	private Vector3 m_Vector3Value; // 0x44
	private bool BoolDefaultValue; // 0x50
	private bool BoolSavedValue; // 0x51
	private int IntDefaultValue; // 0x54
	private int IntSavedValue; // 0x58
	private float FloatDefaultValue; // 0x5C
	private float FloatSavedValue; // 0x60
	private Vector3 Vector3DefaultValue; // 0x64
	private Vector3 Vector3SavedValue; // 0x70
	private bool m_IgnoreReset; // 0x7C

	// Properties
	public bool BoolValue { get; set; }
	public int IntValue { get; set; }
	public float FloatValue { get; set; }
	public Vector3 Vector3Value { get; set; }

	// Methods

	// RVA: 0x45C59BC Offset: 0x45C59BC VA: 0x45C59BC
	public bool get_BoolValue() { }

	// RVA: 0x45C5A14 Offset: 0x45C5A14 VA: 0x45C5A14
	public void set_BoolValue(bool value) { }

	// RVA: 0x45C5AA0 Offset: 0x45C5AA0 VA: 0x45C5AA0
	public int get_IntValue() { }

	// RVA: 0x45C5AF8 Offset: 0x45C5AF8 VA: 0x45C5AF8
	public void set_IntValue(int value) { }

	// RVA: 0x45C5B8C Offset: 0x45C5B8C VA: 0x45C5B8C
	public float get_FloatValue() { }

	// RVA: 0x45C5BE4 Offset: 0x45C5BE4 VA: 0x45C5BE4
	public void set_FloatValue(float value) { }

	// RVA: 0x45C5D14 Offset: 0x45C5D14 VA: 0x45C5D14
	public Vector3 get_Vector3Value() { }

	// RVA: 0x45C5D74 Offset: 0x45C5D74 VA: 0x45C5D74
	public void set_Vector3Value(Vector3 value) { }

	// RVA: 0x45C5E4C Offset: 0x45C5E4C VA: 0x45C5E4C
	public static bool ParseVector3Str(string str, out Vector3 result) { }

	// RVA: 0x45C5FBC Offset: 0x45C5FBC VA: 0x45C5FBC
	public bool ReadDefaultFromJson(JsonData jsonData) { }

	// RVA: 0x45C63D0 Offset: 0x45C63D0 VA: 0x45C63D0
	public bool GetBoolDefaultValue(bool useRule) { }

	// RVA: 0x45C64E8 Offset: 0x45C64E8 VA: 0x45C64E8
	public int GetIntDefaultValue(bool useRule) { }

	// RVA: 0x45C6600 Offset: 0x45C6600 VA: 0x45C6600
	public float GetFloatDefaultValue(bool useRule) { }

	// RVA: 0x45C6718 Offset: 0x45C6718 VA: 0x45C6718
	public Vector3 GetVector3DefaultValue(bool useRule) { }

	// RVA: 0x45C683C Offset: 0x45C683C VA: 0x45C683C
	public void ResetToDefault() { }

	// RVA: 0x45C6A80 Offset: 0x45C6A80 VA: 0x45C6A80
	public void ResetToSaved() { }

	// RVA: 0x45C6CA4 Offset: 0x45C6CA4 VA: 0x45C6CA4
	public void Save() { }

	// RVA: 0x45C6E68 Offset: 0x45C6E68 VA: 0x45C6E68
	public bool CheckIsChanged() { }

	// RVA: 0x45C7068 Offset: 0x45C7068 VA: 0x45C7068
	public string ValueToString() { }

	// RVA: 0x45C72B4 Offset: 0x45C72B4 VA: 0x45C72B4
	public string AllValuesToString() { }

	// RVA: 0x45C747C Offset: 0x45C747C VA: 0x45C747C
	public void CopyFrom(ModeVariable variable) { }

	// RVA: 0x45C7600 Offset: 0x45C7600 VA: 0x45C7600
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum VariableType // TypeDefIndex: 25155
{

	// Fields
	public int value__; // 0x0
	public const ModeVariable.VariableType Boolean = 0;
	public const ModeVariable.VariableType Int = 1;
	public const ModeVariable.VariableType Float = 2;
	public const ModeVariable.VariableType Vector3 = 3;
}
