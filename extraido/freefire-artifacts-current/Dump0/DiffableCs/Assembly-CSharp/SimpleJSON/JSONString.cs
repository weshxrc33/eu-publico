// Dll : Assembly-CSharp.dll
// Namespace: SimpleJSON
public class JSONString : JSONNode // TypeDefIndex: 923
{

	// Fields
	private string m_Data; // 0x10

	// Properties
	public override JSONNodeType Tag { get; }
	public override bool IsString { get; }
	public override string Value { get; set; }

	// Methods

	// RVA: 0x15904A0 Offset: 0x15904A0 VA: 0x15904A0 Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x15904A8 Offset: 0x15904A8 VA: 0x15904A8 Slot: 13
	public override bool get_IsString() { }

	// RVA: 0x15904B0 Offset: 0x15904B0 VA: 0x15904B0 Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x15904C4 Offset: 0x15904C4 VA: 0x15904C4 Slot: 9
	public override string get_Value() { }

	// RVA: 0x15904CC Offset: 0x15904CC VA: 0x15904CC Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x158A9A8 Offset: 0x158A9A8 VA: 0x158A9A8
	public void .ctor(string aData) { }

	// RVA: 0x15904D4 Offset: 0x15904D4 VA: 0x15904D4 Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x1590534 Offset: 0x1590534 VA: 0x1590534 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1590658 Offset: 0x1590658 VA: 0x1590658 Slot: 2
	public override int GetHashCode() { }
}
