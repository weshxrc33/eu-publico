// Dll : mscorlib.dll
// Namespace: System.Resources
internal struct ResourceLocator // TypeDefIndex: 40961
{

	// Fields
	internal object _value; // 0x0
	internal int _dataPos; // 0x8

	// Properties
	internal int DataPosition { get; }
	internal object Value { get; set; }

	// Methods

	// RVA: 0x8A604A0 Offset: 0x8A604A0 VA: 0x8A604A0
	internal void .ctor(int dataPos, object value) { }

	// RVA: 0x8A61F5C Offset: 0x8A61F5C VA: 0x8A61F5C
	internal int get_DataPosition() { }

	// RVA: 0x8A61F6C Offset: 0x8A61F6C VA: 0x8A61F6C
	internal object get_Value() { }

	// RVA: 0x8A61F7C Offset: 0x8A61F7C VA: 0x8A61F7C
	internal void set_Value(object value) { }

	// RVA: 0x8A60494 Offset: 0x8A60494 VA: 0x8A60494
	internal static bool CanCache(ResourceTypeCode value) { }
}
