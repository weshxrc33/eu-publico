// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
public sealed class SerializationInfoEnumerator : IEnumerator // TypeDefIndex: 40729
{

	// Fields
	private readonly string[] _members; // 0x10
	private readonly object[] _data; // 0x18
	private readonly Type[] _types; // 0x20
	private readonly int _numItems; // 0x28
	private int _currItem; // 0x2C
	private bool _current; // 0x30

	// Properties
	private object System.Collections.IEnumerator.Current { get; }
	public SerializationEntry Current { get; }
	public string Name { get; }
	public object Value { get; }
	public Type ObjectType { get; }

	// Methods

	// RVA: 0x8A2D7BC Offset: 0x8A2D7BC VA: 0x8A2D7BC
	internal void .ctor(string[] members, object[] info, Type[] types, int numItems) { }

	// RVA: 0x8A1DDDC Offset: 0x8A1DDDC VA: 0x8A1DDDC Slot: 4
	public bool MoveNext() { }

	// RVA: 0x8A2D840 Offset: 0x8A2D840 VA: 0x8A2D840 Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x8A26574 Offset: 0x8A26574 VA: 0x8A26574
	public SerializationEntry get_Current() { }

	// RVA: 0x8A2D8C0 Offset: 0x8A2D8C0 VA: 0x8A2D8C0 Slot: 6
	public void Reset() { }

	// RVA: 0x8A1DC34 Offset: 0x8A1DC34 VA: 0x8A1DC34
	public string get_Name() { }

	// RVA: 0x8A1DCC4 Offset: 0x8A1DCC4 VA: 0x8A1DCC4
	public object get_Value() { }

	// RVA: 0x8A2D8D0 Offset: 0x8A2D8D0 VA: 0x8A2D8D0
	public Type get_ObjectType() { }
}
