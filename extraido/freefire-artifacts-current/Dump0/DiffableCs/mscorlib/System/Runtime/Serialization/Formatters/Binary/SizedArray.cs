// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
[DefaultMember("Item")]
[Serializable]
internal sealed class SizedArray : ICloneable // TypeDefIndex: 40819
{

	// Fields
	internal object[] objects; // 0x10
	internal object[] negObjects; // 0x18

	// Properties
	internal object Item { get; set; }

	// Methods

	// RVA: 0x8A500E0 Offset: 0x8A500E0 VA: 0x8A500E0
	internal void .ctor() { }

	// RVA: 0x8A50264 Offset: 0x8A50264 VA: 0x8A50264
	internal void .ctor(int length) { }

	// RVA: 0x8A56610 Offset: 0x8A56610 VA: 0x8A56610
	private void .ctor(SizedArray sizedArray) { }

	// RVA: 0x8A566EC Offset: 0x8A566EC VA: 0x8A566EC Slot: 4
	public object Clone() { }

	// RVA: 0x8A55050 Offset: 0x8A55050 VA: 0x8A55050
	internal object get_Item(int index) { }

	// RVA: 0x8A54F48 Offset: 0x8A54F48 VA: 0x8A54F48
	internal void set_Item(int index, object value) { }

	// RVA: 0x8A56750 Offset: 0x8A56750 VA: 0x8A56750
	internal void IncreaseCapacity(int index) { }
}
