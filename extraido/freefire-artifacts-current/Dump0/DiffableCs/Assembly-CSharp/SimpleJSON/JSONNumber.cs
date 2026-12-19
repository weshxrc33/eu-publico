// Dll : Assembly-CSharp.dll
// Namespace: SimpleJSON
public class JSONNumber : JSONNode // TypeDefIndex: 924
{

	// Fields
	private double m_Data; // 0x10

	// Properties
	public override JSONNodeType Tag { get; }
	public override bool IsNumber { get; }
	public override string Value { get; set; }
	public override double AsDouble { get; set; }

	// Methods

	// RVA: 0x1590690 Offset: 0x1590690 VA: 0x1590690 Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x1590698 Offset: 0x1590698 VA: 0x1590698 Slot: 12
	public override bool get_IsNumber() { }

	// RVA: 0x15906A0 Offset: 0x15906A0 VA: 0x15906A0 Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x15906B4 Offset: 0x15906B4 VA: 0x15906B4 Slot: 9
	public override string get_Value() { }

	// RVA: 0x15906C0 Offset: 0x15906C0 VA: 0x15906C0 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x1590708 Offset: 0x1590708 VA: 0x1590708 Slot: 29
	public override double get_AsDouble() { }

	// RVA: 0x1590710 Offset: 0x1590710 VA: 0x1590710 Slot: 30
	public override void set_AsDouble(double value) { }

	// RVA: 0x158AC2C Offset: 0x158AC2C VA: 0x158AC2C
	public void .ctor(double aData) { }

	// RVA: 0x1590718 Offset: 0x1590718 VA: 0x1590718
	public void .ctor(string aData) { }

	// RVA: 0x1590758 Offset: 0x1590758 VA: 0x1590758 Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x1590778 Offset: 0x1590778 VA: 0x1590778
	private static bool IsNumeric(object value) { }

	// RVA: 0x1590924 Offset: 0x1590924 VA: 0x1590924 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1590A54 Offset: 0x1590A54 VA: 0x1590A54 Slot: 2
	public override int GetHashCode() { }
}
