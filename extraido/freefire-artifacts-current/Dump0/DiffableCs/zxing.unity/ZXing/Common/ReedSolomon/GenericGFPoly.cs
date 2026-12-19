// Dll : zxing.unity.dll
// Namespace: ZXing.Common.ReedSolomon
internal sealed class GenericGFPoly // TypeDefIndex: 43083
{

	// Fields
	private readonly GenericGF field; // 0x10
	private readonly int[] coefficients; // 0x18

	// Properties
	internal int[] Coefficients { get; }
	internal int Degree { get; }
	internal bool isZero { get; }

	// Methods

	// RVA: 0x8EE9B38 Offset: 0x8EE9B38 VA: 0x8EE9B38
	internal void .ctor(GenericGF field, int[] coefficients) { }

	// RVA: 0x8EEA2A4 Offset: 0x8EEA2A4 VA: 0x8EEA2A4
	internal int[] get_Coefficients() { }

	// RVA: 0x8EEA2AC Offset: 0x8EEA2AC VA: 0x8EEA2AC
	internal int get_Degree() { }

	// RVA: 0x8EEA2CC Offset: 0x8EEA2CC VA: 0x8EEA2CC
	internal bool get_isZero() { }

	// RVA: 0x8EEA300 Offset: 0x8EEA300 VA: 0x8EEA300
	internal int getCoefficient(int degree) { }

	// RVA: 0x8EEA338 Offset: 0x8EEA338 VA: 0x8EEA338
	internal int evaluateAt(int a) { }

	// RVA: 0x8EEA588 Offset: 0x8EEA588 VA: 0x8EEA588
	internal GenericGFPoly addOrSubtract(GenericGFPoly other) { }

	// RVA: 0x8EEA804 Offset: 0x8EEA804 VA: 0x8EEA804
	internal GenericGFPoly multiply(GenericGFPoly other) { }

	// RVA: 0x8EEABB4 Offset: 0x8EEABB4 VA: 0x8EEABB4
	internal GenericGFPoly multiply(int scalar) { }

	// RVA: 0x8EEADB0 Offset: 0x8EEADB0 VA: 0x8EEADB0
	internal GenericGFPoly multiplyByMonomial(int degree, int coefficient) { }

	// RVA: 0x8EEAFE0 Offset: 0x8EEAFE0 VA: 0x8EEAFE0
	internal GenericGFPoly[] divide(GenericGFPoly other) { }

	// RVA: 0x8EEB264 Offset: 0x8EEB264 VA: 0x8EEB264 Slot: 3
	public override string ToString() { }
}
