// Dll : Assembly-CSharp.dll
// Namespace: SimpleJSON
public class JSONBool : JSONNode // TypeDefIndex: 925
{

	// Fields
	private bool m_Data; // 0x10

	// Properties
	public override JSONNodeType Tag { get; }
	public override bool IsBoolean { get; }
	public override string Value { get; set; }
	public override bool AsBool { get; set; }

	// Methods

	// RVA: 0x1590A74 Offset: 0x1590A74 VA: 0x1590A74 Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x1590A7C Offset: 0x1590A7C VA: 0x1590A7C Slot: 14
	public override bool get_IsBoolean() { }

	// RVA: 0x1590A84 Offset: 0x1590A84 VA: 0x1590A84 Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x1590A98 Offset: 0x1590A98 VA: 0x1590A98 Slot: 9
	public override string get_Value() { }

	// RVA: 0x1590B20 Offset: 0x1590B20 VA: 0x1590B20 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x1590BE0 Offset: 0x1590BE0 VA: 0x1590BE0 Slot: 35
	public override bool get_AsBool() { }

	// RVA: 0x1590BE8 Offset: 0x1590BE8 VA: 0x1590BE8 Slot: 36
	public override void set_AsBool(bool value) { }

	// RVA: 0x158AEB0 Offset: 0x158AEB0 VA: 0x158AEB0
	public void .ctor(bool aData) { }

	// RVA: 0x1590BF0 Offset: 0x1590BF0 VA: 0x1590BF0
	public void .ctor(string aData) { }

	// RVA: 0x1590C30 Offset: 0x1590C30 VA: 0x1590C30 Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x1590CB4 Offset: 0x1590CB4 VA: 0x1590CB4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1590D5C Offset: 0x1590D5C VA: 0x1590D5C Slot: 2
	public override int GetHashCode() { }
}
