// Dll : protobuf-net.dll
// Namespace: ProtoBuf
public struct DiscriminatedUnion32 // TypeDefIndex: 43466
{

	// Fields
	private readonly int _discriminator; // 0x0
	public readonly int Int32; // 0x4
	public readonly uint UInt32; // 0x4
	public readonly bool Boolean; // 0x4
	public readonly float Single; // 0x4

	// Methods

	// RVA: 0x8C1AD84 Offset: 0x8C1AD84 VA: 0x8C1AD84
	private void .ctor(int discriminator) { }

	// RVA: 0x8C1ADA4 Offset: 0x8C1ADA4 VA: 0x8C1ADA4
	public bool Is(int discriminator) { }

	// RVA: 0x8C1ADCC Offset: 0x8C1ADCC VA: 0x8C1ADCC
	public void .ctor(int discriminator, int value) { }

	// RVA: 0x8C1ADE4 Offset: 0x8C1ADE4 VA: 0x8C1ADE4
	public void .ctor(int discriminator, float value) { }

	// RVA: 0x8C1AE04 Offset: 0x8C1AE04 VA: 0x8C1AE04
	public void .ctor(int discriminator, bool value) { }

	// RVA: 0x8C1AE2C Offset: 0x8C1AE2C VA: 0x8C1AE2C
	public static void Reset(ref DiscriminatedUnion32 value, int discriminator) { }
}
