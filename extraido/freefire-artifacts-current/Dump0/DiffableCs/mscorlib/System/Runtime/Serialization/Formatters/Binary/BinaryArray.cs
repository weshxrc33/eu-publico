// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class BinaryArray // TypeDefIndex: 40796
{

	// Fields
	internal int objectId; // 0x10
	internal int rank; // 0x14
	internal int[] lengthA; // 0x18
	internal int[] lowerBoundA; // 0x20
	internal BinaryTypeEnum binaryTypeEnum; // 0x28
	internal object typeInformation; // 0x30
	internal int assemId; // 0x38
	private BinaryHeaderEnum binaryHeaderEnum; // 0x3C
	internal BinaryArrayTypeEnum binaryArrayTypeEnum; // 0x40

	// Methods

	// RVA: 0x8A3F1EC Offset: 0x8A3F1EC VA: 0x8A3F1EC
	internal void .ctor() { }

	// RVA: 0x8A3F1F4 Offset: 0x8A3F1F4 VA: 0x8A3F1F4
	internal void .ctor(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x8A3F220 Offset: 0x8A3F220 VA: 0x8A3F220
	internal void Set(int objectId, int rank, int[] lengthA, int[] lowerBoundA, BinaryTypeEnum binaryTypeEnum, object typeInformation, BinaryArrayTypeEnum binaryArrayTypeEnum, int assemId) { }

	// RVA: 0x8A3F2C0 Offset: 0x8A3F2C0 VA: 0x8A3F2C0 Slot: 4
	public void Write(__BinaryWriter sout) { }

	// RVA: 0x8A3F690 Offset: 0x8A3F690 VA: 0x8A3F690 Slot: 5
	public void Read(__BinaryParser input) { }
}
