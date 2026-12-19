// Dll : mscorlib.dll
// Namespace: Mono
[DefaultMember("Item")]
internal struct RuntimeGPtrArrayHandle // TypeDefIndex: 39839
{

	// Fields
	private RuntimeStructs.GPtrArray* value; // 0x0

	// Properties
	internal int Length { get; }
	internal IntPtr Item { get; }

	// Methods

	// RVA: 0x897CC68 Offset: 0x897CC68 VA: 0x897CC68
	internal void .ctor(IntPtr ptr) { }

	// RVA: 0x897CCC0 Offset: 0x897CCC0 VA: 0x897CCC0
	internal int get_Length() { }

	// RVA: 0x897CCF8 Offset: 0x897CCF8 VA: 0x897CCF8
	internal IntPtr get_Item(int i) { }

	// RVA: 0x897CD68 Offset: 0x897CD68 VA: 0x897CD68
	internal IntPtr Lookup(int i) { }

	// RVA: 0x897CEB8 Offset: 0x897CEB8 VA: 0x897CEB8
	private static void GPtrArrayFree(RuntimeStructs.GPtrArray* value) { }

	// RVA: 0x897CEBC Offset: 0x897CEBC VA: 0x897CEBC
	internal static void DestroyAndFree(ref RuntimeGPtrArrayHandle h) { }
}
