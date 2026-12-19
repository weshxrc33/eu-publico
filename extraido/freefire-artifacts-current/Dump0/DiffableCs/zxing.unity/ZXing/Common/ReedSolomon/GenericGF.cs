// Dll : zxing.unity.dll
// Namespace: ZXing.Common.ReedSolomon
public sealed class GenericGF // TypeDefIndex: 43082
{

	// Fields
	public static GenericGF AZTEC_DATA_12; // 0x0
	public static GenericGF AZTEC_DATA_10; // 0x8
	public static GenericGF AZTEC_DATA_6; // 0x10
	public static GenericGF AZTEC_PARAM; // 0x18
	public static GenericGF QR_CODE_FIELD_256; // 0x20
	public static GenericGF DATA_MATRIX_FIELD_256; // 0x28
	public static GenericGF AZTEC_DATA_8; // 0x30
	public static GenericGF MAXICODE_FIELD_64; // 0x38
	private readonly int[] expTable; // 0x10
	private readonly int[] logTable; // 0x18
	private readonly GenericGFPoly zero; // 0x20
	private readonly GenericGFPoly one; // 0x28
	private readonly int size; // 0x30
	private readonly int primitive; // 0x34
	private readonly int generatorBase; // 0x38

	// Properties
	internal GenericGFPoly Zero { get; }
	internal GenericGFPoly One { get; }
	public int Size { get; }
	public int GeneratorBase { get; }

	// Methods

	// RVA: 0x8EE9934 Offset: 0x8EE9934 VA: 0x8EE9934
	public void .ctor(int primitive, int size, int genBase) { }

	// RVA: 0x8EE9CA4 Offset: 0x8EE9CA4 VA: 0x8EE9CA4
	internal GenericGFPoly get_Zero() { }

	// RVA: 0x8EE9CAC Offset: 0x8EE9CAC VA: 0x8EE9CAC
	internal GenericGFPoly get_One() { }

	// RVA: 0x8EE9CB4 Offset: 0x8EE9CB4 VA: 0x8EE9CB4
	internal GenericGFPoly buildMonomial(int degree, int coefficient) { }

	// RVA: 0x8EE9DB4 Offset: 0x8EE9DB4 VA: 0x8EE9DB4
	internal static int addOrSubtract(int a, int b) { }

	// RVA: 0x8EE9DBC Offset: 0x8EE9DBC VA: 0x8EE9DBC
	internal int exp(int a) { }

	// RVA: 0x8EE9DF0 Offset: 0x8EE9DF0 VA: 0x8EE9DF0
	internal int log(int a) { }

	// RVA: 0x8EE9E64 Offset: 0x8EE9E64 VA: 0x8EE9E64
	internal int inverse(int a) { }

	// RVA: 0x8EE9F00 Offset: 0x8EE9F00 VA: 0x8EE9F00
	internal int multiply(int a, int b) { }

	// RVA: 0x8EE9F80 Offset: 0x8EE9F80 VA: 0x8EE9F80
	public int get_Size() { }

	// RVA: 0x8EE9F88 Offset: 0x8EE9F88 VA: 0x8EE9F88
	public int get_GeneratorBase() { }

	// RVA: 0x8EE9F90 Offset: 0x8EE9F90 VA: 0x8EE9F90 Slot: 3
	public override string ToString() { }

	// RVA: 0x8EEA120 Offset: 0x8EEA120 VA: 0x8EEA120
	private static void .cctor() { }
}
