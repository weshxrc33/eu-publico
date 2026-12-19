// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public struct SubmeshInstruction // TypeDefIndex: 42002
{

	// Fields
	public Skeleton skeleton; // 0x0
	public int startSlot; // 0x8
	public int endSlot; // 0xC
	public Material material; // 0x10
	public bool forceSeparate; // 0x18
	public int preActiveClippingSlotSource; // 0x1C
	public int rawTriangleCount; // 0x20
	public int rawVertexCount; // 0x24
	public int rawFirstVertexIndex; // 0x28
	public bool hasClipping; // 0x2C

	// Properties
	public int SlotCount { get; }

	// Methods

	// RVA: 0x14592E0 Offset: 0x14592E0 VA: 0x14592E0
	public int get_SlotCount() { }

	// RVA: 0x14592F8 Offset: 0x14592F8 VA: 0x14592F8 Slot: 3
	public override string ToString() { }
}
