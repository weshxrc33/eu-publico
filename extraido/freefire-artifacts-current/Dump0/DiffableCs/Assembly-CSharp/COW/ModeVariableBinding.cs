// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ModeVariableBinding // TypeDefIndex: 25158
{

	// Fields
	public ModeVariable Variable; // 0x10
	public IModeVariableBindingModifier Modifier; // 0x18
	public IModeVariableLogicOperate Operator; // 0x20
	private bool m_BoolValue; // 0x28
	private int m_IntValue; // 0x2C
	private float m_FloatValue; // 0x30
	private Vector3 m_Vector3Value; // 0x34

	// Properties
	public bool BoolValue { get; set; }
	public int IntValue { get; set; }
	public float FloatValue { get; set; }
	public Vector3 Vector3Value { get; set; }

	// Methods

	// RVA: 0x45C4618 Offset: 0x45C4618 VA: 0x45C4618
	public bool get_BoolValue() { }

	// RVA: 0x45C7618 Offset: 0x45C7618 VA: 0x45C7618
	public void set_BoolValue(bool value) { }

	// RVA: 0x45C7708 Offset: 0x45C7708 VA: 0x45C7708
	public int get_IntValue() { }

	// RVA: 0x45C79F4 Offset: 0x45C79F4 VA: 0x45C79F4
	public void set_IntValue(int value) { }

	// RVA: 0x45C7AE4 Offset: 0x45C7AE4 VA: 0x45C7AE4
	public float get_FloatValue() { }

	// RVA: 0x45C7C68 Offset: 0x45C7C68 VA: 0x45C7C68
	public void set_FloatValue(float value) { }

	// RVA: 0x45C7CF8 Offset: 0x45C7CF8 VA: 0x45C7CF8
	public Vector3 get_Vector3Value() { }

	// RVA: 0x45C7DB4 Offset: 0x45C7DB4 VA: 0x45C7DB4
	public void set_Vector3Value(Vector3 value) { }

	// RVA: 0x45C4C20 Offset: 0x45C4C20 VA: 0x45C4C20
	public void AddDataChanged(Action callback) { }

	// RVA: 0x45C51D8 Offset: 0x45C51D8 VA: 0x45C51D8
	public void RemoveDataChanged(Action callback) { }

	// RVA: 0x45C7ECC Offset: 0x45C7ECC VA: 0x45C7ECC
	public void CleanDataChanged() { }

	// RVA: 0x45C8084 Offset: 0x45C8084 VA: 0x45C8084
	public void SaveValue() { }

	// RVA: 0x45C81B0 Offset: 0x45C81B0 VA: 0x45C81B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 25157
{

	// Fields
	public ModifierControlSkillCDByRegion modifier; // 0x10

	// Methods

	// RVA: 0x45C7610 Offset: 0x45C7610 VA: 0x45C7610
	public void .ctor() { }

	// RVA: 0x45C81B8 Offset: 0x45C81B8 VA: 0x45C81B8
	internal bool <get_BoolValue>b__0(WorkShopSkillEditListData x) { }
}
