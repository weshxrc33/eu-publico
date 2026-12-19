// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal.EC
internal sealed class ModulusPoly // TypeDefIndex: 42957
{

	// Fields
	private readonly ModulusGF field; // 0x10
	private readonly int[] coefficients; // 0x18

	// Properties
	internal int Degree { get; }
	internal bool isZero { get; }

	// Methods

	// RVA: 0x8E88254 Offset: 0x8E88254 VA: 0x8E88254
	public void .ctor(ModulusGF field, int[] coefficients) { }

	// RVA: 0x8E892F0 Offset: 0x8E892F0 VA: 0x8E892F0
	internal int get_Degree() { }

	// RVA: 0x8E89310 Offset: 0x8E89310 VA: 0x8E89310
	internal bool get_isZero() { }

	// RVA: 0x8E89344 Offset: 0x8E89344 VA: 0x8E89344
	internal int getCoefficient(int degree) { }

	// RVA: 0x8E883F4 Offset: 0x8E883F4 VA: 0x8E883F4
	internal int evaluateAt(int a) { }

	// RVA: 0x8E89498 Offset: 0x8E89498 VA: 0x8E89498
	internal ModulusPoly add(ModulusPoly other) { }

	// RVA: 0x8E898F4 Offset: 0x8E898F4 VA: 0x8E898F4
	internal ModulusPoly subtract(ModulusPoly other) { }

	// RVA: 0x8E8855C Offset: 0x8E8855C VA: 0x8E8855C
	internal ModulusPoly multiply(ModulusPoly other) { }

	// RVA: 0x8E899D8 Offset: 0x8E899D8 VA: 0x8E899D8
	internal ModulusPoly getNegative() { }

	// RVA: 0x8E89AE8 Offset: 0x8E89AE8 VA: 0x8E89AE8
	internal ModulusPoly multiply(int scalar) { }

	// RVA: 0x8E896C4 Offset: 0x8E896C4 VA: 0x8E896C4
	internal ModulusPoly multiplyByMonomial(int degree, int coefficient) { }

	// RVA: 0x8E89F9C Offset: 0x8E89F9C VA: 0x8E89F9C Slot: 3
	public override string ToString() { }
}
