// Dll : Assembly-CSharp.dll
// Namespace: SimpleJSON
[DefaultMember("Item")]
internal class JSONLazyCreator : JSONNode // TypeDefIndex: 927
{

	// Fields
	private JSONNode m_Node; // 0x10
	private string m_Key; // 0x18

	// Properties
	public override JSONNodeType Tag { get; }
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int AsInt { get; set; }
	public override float AsFloat { get; set; }
	public override double AsDouble { get; set; }
	public override bool AsBool { get; set; }
	public override JSONArray AsArray { get; }
	public override JSONObject AsObject { get; }

	// Methods

	// RVA: 0x1590FEC Offset: 0x1590FEC VA: 0x1590FEC Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x1590FF4 Offset: 0x1590FF4 VA: 0x1590FF4 Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x158DE78 Offset: 0x158DE78 VA: 0x158DE78
	public void .ctor(JSONNode aNode) { }

	// RVA: 0x158F058 Offset: 0x158F058 VA: 0x158F058
	public void .ctor(JSONNode aNode, string aKey) { }

	// RVA: 0x1591008 Offset: 0x1591008 VA: 0x1591008
	private void Set(JSONNode aVal) { }

	// RVA: 0x1591098 Offset: 0x1591098 VA: 0x1591098 Slot: 5
	public override JSONNode get_Item(int aIndex) { }

	// RVA: 0x159111C Offset: 0x159111C VA: 0x159111C Slot: 6
	public override void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x1591214 Offset: 0x1591214 VA: 0x1591214 Slot: 7
	public override JSONNode get_Item(string aKey) { }

	// RVA: 0x159129C Offset: 0x159129C VA: 0x159129C Slot: 8
	public override void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x15913A4 Offset: 0x15913A4 VA: 0x15913A4 Slot: 21
	public override void Add(JSONNode aItem) { }

	// RVA: 0x159149C Offset: 0x159149C VA: 0x159149C Slot: 20
	public override void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x15915A4 Offset: 0x15915A4 VA: 0x15915A4
	public static bool op_Equality(JSONLazyCreator a, object b) { }

	// RVA: 0x15915B4 Offset: 0x15915B4 VA: 0x15915B4
	public static bool op_Inequality(JSONLazyCreator a, object b) { }

	// RVA: 0x15915C4 Offset: 0x15915C4 VA: 0x15915C4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x15915D4 Offset: 0x15915D4 VA: 0x15915D4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x15915DC Offset: 0x15915DC VA: 0x15915DC Slot: 31
	public override int get_AsInt() { }

	// RVA: 0x1591650 Offset: 0x1591650 VA: 0x1591650 Slot: 32
	public override void set_AsInt(int value) { }

	// RVA: 0x15916CC Offset: 0x15916CC VA: 0x15916CC Slot: 33
	public override float get_AsFloat() { }

	// RVA: 0x1591740 Offset: 0x1591740 VA: 0x1591740 Slot: 34
	public override void set_AsFloat(float value) { }

	// RVA: 0x15917BC Offset: 0x15917BC VA: 0x15917BC Slot: 29
	public override double get_AsDouble() { }

	// RVA: 0x1591830 Offset: 0x1591830 VA: 0x1591830 Slot: 30
	public override void set_AsDouble(double value) { }

	// RVA: 0x15918A8 Offset: 0x15918A8 VA: 0x15918A8 Slot: 35
	public override bool get_AsBool() { }

	// RVA: 0x159191C Offset: 0x159191C VA: 0x159191C Slot: 36
	public override void set_AsBool(bool value) { }

	// RVA: 0x159198C Offset: 0x159198C VA: 0x159198C Slot: 37
	public override JSONArray get_AsArray() { }

	// RVA: 0x1591A68 Offset: 0x1591A68 VA: 0x1591A68 Slot: 38
	public override JSONObject get_AsObject() { }

	// RVA: 0x1591B44 Offset: 0x1591B44 VA: 0x1591B44 Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }
}
