// Dll : zxing.unity.dll
// Namespace: ZXing.Aztec.Internal
internal sealed class State // TypeDefIndex: 43103
{

	// Fields
	public static readonly State INITIAL_STATE; // 0x0
	private readonly int mode; // 0x10
	private readonly Token token; // 0x18
	private readonly int binaryShiftByteCount; // 0x20
	private readonly int bitCount; // 0x24
	private readonly int binaryShiftCost; // 0x28

	// Properties
	public int Mode { get; }
	public int BinaryShiftByteCount { get; }
	public int BitCount { get; }

	// Methods

	// RVA: 0x8EFC218 Offset: 0x8EFC218 VA: 0x8EFC218
	public void .ctor(Token token, int mode, int binaryBytes, int bitCount) { }

	// RVA: 0x8EFC30C Offset: 0x8EFC30C VA: 0x8EFC30C
	public int get_Mode() { }

	// RVA: 0x8EFC314 Offset: 0x8EFC314 VA: 0x8EFC314
	public int get_BinaryShiftByteCount() { }

	// RVA: 0x8EFC31C Offset: 0x8EFC31C VA: 0x8EFC31C
	public int get_BitCount() { }

	// RVA: 0x8EF940C Offset: 0x8EF940C VA: 0x8EF940C
	public State appendFLGn(int eci) { }

	// RVA: 0x8EFB434 Offset: 0x8EFB434 VA: 0x8EFB434
	public State latchAndAppend(int mode, int value) { }

	// RVA: 0x8EFB70C Offset: 0x8EFB70C VA: 0x8EFB70C
	public State shiftAndAppend(int mode, int value) { }

	// RVA: 0x8EFB9CC Offset: 0x8EFB9CC VA: 0x8EFB9CC
	public State addBinaryShiftChar(int index) { }

	// RVA: 0x8EFB2B8 Offset: 0x8EFB2B8 VA: 0x8EFB2B8
	public State endBinaryShift(int index) { }

	// RVA: 0x8EFBF24 Offset: 0x8EFBF24 VA: 0x8EFBF24
	public bool isBetterThanOrEqualTo(State other) { }

	// RVA: 0x8EF9ED8 Offset: 0x8EF9ED8 VA: 0x8EF9ED8
	public BitArray toBitArray(byte[] text) { }

	// RVA: 0x8EFC4B0 Offset: 0x8EFC4B0 VA: 0x8EFC4B0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8EFC2E4 Offset: 0x8EFC2E4 VA: 0x8EFC2E4
	private static int calculateBinaryShiftCost(int binaryShiftByteCount) { }

	// RVA: 0x8EFC5D0 Offset: 0x8EFC5D0 VA: 0x8EFC5D0
	private static void .cctor() { }
}
