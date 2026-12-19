// Dll : zxing.unity.dll
// Namespace: ZXing.Aztec.Internal
public abstract class Token // TypeDefIndex: 43104
{

	// Fields
	public static Token EMPTY; // 0x0
	private readonly Token previous; // 0x10

	// Properties
	public Token Previous { get; }

	// Methods

	// RVA: 0x8EF6F34 Offset: 0x8EF6F34 VA: 0x8EF6F34
	protected void .ctor(Token previous) { }

	// RVA: 0x8EFC6C0 Offset: 0x8EFC6C0 VA: 0x8EFC6C0
	public Token get_Previous() { }

	// RVA: 0x8EFC324 Offset: 0x8EFC324 VA: 0x8EFC324
	public Token add(int value, int bitCount) { }

	// RVA: 0x8EFC3EC Offset: 0x8EFC3EC VA: 0x8EFC3EC
	public Token addBinaryShift(int start, int byteCount) { }

	//  Slot: 4
	public abstract void appendTo(BitArray bitArray, byte[] text);

	// RVA: 0x8EFC6C8 Offset: 0x8EFC6C8 VA: 0x8EFC6C8
	private static void .cctor() { }
}
