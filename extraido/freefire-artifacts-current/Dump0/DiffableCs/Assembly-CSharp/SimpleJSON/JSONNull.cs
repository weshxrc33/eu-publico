// Dll : Assembly-CSharp.dll
// Namespace: SimpleJSON
public class JSONNull : JSONNode // TypeDefIndex: 926
{

	// Fields
	private static JSONNull m_StaticInstance; // 0x0
	public static bool reuseSameInstance; // 0x8

	// Properties
	public override JSONNodeType Tag { get; }
	public override bool IsNull { get; }
	public override string Value { get; set; }
	public override bool AsBool { get; set; }

	// Methods

	// RVA: 0x158E0E0 Offset: 0x158E0E0 VA: 0x158E0E0
	public static JSONNull CreateOrGet() { }

	// RVA: 0x1590DE4 Offset: 0x1590DE4 VA: 0x1590DE4
	private void .ctor() { }

	// RVA: 0x1590DEC Offset: 0x1590DEC VA: 0x1590DEC Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x1590DF4 Offset: 0x1590DF4 VA: 0x1590DF4 Slot: 15
	public override bool get_IsNull() { }

	// RVA: 0x1590DFC Offset: 0x1590DFC VA: 0x1590DFC Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x1590E10 Offset: 0x1590E10 VA: 0x1590E10 Slot: 9
	public override string get_Value() { }

	// RVA: 0x1590E54 Offset: 0x1590E54 VA: 0x1590E54 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x1590E58 Offset: 0x1590E58 VA: 0x1590E58 Slot: 35
	public override bool get_AsBool() { }

	// RVA: 0x1590E60 Offset: 0x1590E60 VA: 0x1590E60 Slot: 36
	public override void set_AsBool(bool value) { }

	// RVA: 0x1590E64 Offset: 0x1590E64 VA: 0x1590E64 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1590F14 Offset: 0x1590F14 VA: 0x1590F14 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1590F1C Offset: 0x1590F1C VA: 0x1590F1C Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x1590F74 Offset: 0x1590F74 VA: 0x1590F74
	private static void .cctor() { }
}
