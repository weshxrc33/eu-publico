// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[IsReadOnly]
public struct SerializationEntry // TypeDefIndex: 40728
{

	// Fields
	private readonly string _name; // 0x0
	private readonly object _value; // 0x8
	private readonly Type _type; // 0x10

	// Properties
	public object Value { get; }
	public string Name { get; }

	// Methods

	// RVA: 0x8A2D6FC Offset: 0x8A2D6FC VA: 0x8A2D6FC
	internal void .ctor(string entryName, object entryValue, Type entryType) { }

	// RVA: 0x8A2D79C Offset: 0x8A2D79C VA: 0x8A2D79C
	public object get_Value() { }

	// RVA: 0x8A2D7AC Offset: 0x8A2D7AC VA: 0x8A2D7AC
	public string get_Name() { }
}
