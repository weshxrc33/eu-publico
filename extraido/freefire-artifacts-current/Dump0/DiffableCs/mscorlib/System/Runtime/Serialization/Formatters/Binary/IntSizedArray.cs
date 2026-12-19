// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
[DefaultMember("Item")]
[Serializable]
internal sealed class IntSizedArray : ICloneable // TypeDefIndex: 40820
{

	// Fields
	internal int[] objects; // 0x10
	internal int[] negObjects; // 0x18

	// Properties
	internal int Item { get; set; }

	// Methods

	// RVA: 0x8A569A4 Offset: 0x8A569A4 VA: 0x8A569A4
	public void .ctor() { }

	// RVA: 0x8A56A30 Offset: 0x8A56A30 VA: 0x8A56A30
	private void .ctor(IntSizedArray sizedArray) { }

	// RVA: 0x8A56B50 Offset: 0x8A56B50 VA: 0x8A56B50 Slot: 4
	public object Clone() { }

	// RVA: 0x8A56BB4 Offset: 0x8A56BB4 VA: 0x8A56BB4
	internal int get_Item(int index) { }

	// RVA: 0x8A56C4C Offset: 0x8A56C4C VA: 0x8A56C4C
	internal void set_Item(int index, int value) { }

	// RVA: 0x8A56D18 Offset: 0x8A56D18 VA: 0x8A56D18
	internal void IncreaseCapacity(int index) { }
}
