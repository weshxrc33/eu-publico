// Dll : protobuf-net.dll
// Namespace: ProtoBuf
public struct DiscriminatedUnion32Object // TypeDefIndex: 43467
{

	// Fields
	private readonly int _discriminator; // 0x0
	public readonly int Int32; // 0x4
	public readonly uint UInt32; // 0x4
	public readonly bool Boolean; // 0x4
	public readonly float Single; // 0x4
	public readonly object Object; // 0x8

	// Methods

	// RVA: 0x8C1B004 Offset: 0x8C1B004 VA: 0x8C1B004
	private void .ctor(int discriminator) { }

	// RVA: 0x8C1B02C Offset: 0x8C1B02C VA: 0x8C1B02C
	public bool Is(int discriminator) { }

	// RVA: 0x8C1B054 Offset: 0x8C1B054 VA: 0x8C1B054
	public void .ctor(int discriminator, int value) { }

	// RVA: 0x8C1B074 Offset: 0x8C1B074 VA: 0x8C1B074
	public void .ctor(int discriminator, float value) { }

	// RVA: 0x8C1B09C Offset: 0x8C1B09C VA: 0x8C1B09C
	public void .ctor(int discriminator, bool value) { }

	// RVA: 0x8C1B0CC Offset: 0x8C1B0CC VA: 0x8C1B0CC
	public void .ctor(int discriminator, object value) { }

	// RVA: 0x8C1B0FC Offset: 0x8C1B0FC VA: 0x8C1B0FC
	public static void Reset(ref DiscriminatedUnion32Object value, int discriminator) { }
}
