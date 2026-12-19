// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal.EC
public sealed class ErrorCorrection // TypeDefIndex: 42955
{

	// Fields
	private readonly ModulusGF field; // 0x10

	// Methods

	// RVA: 0x8E806D0 Offset: 0x8E806D0 VA: 0x8E806D0
	public void .ctor() { }

	// RVA: 0x8E80060 Offset: 0x8E80060 VA: 0x8E80060
	public bool decode(int[] received, int numECCodewords, int[] erasures, out int errorLocationsCount) { }

	// RVA: 0x8E88980 Offset: 0x8E88980 VA: 0x8E88980
	private ModulusPoly[] runEuclideanAlgorithm(ModulusPoly a, ModulusPoly b, int R) { }

	// RVA: 0x8E88D54 Offset: 0x8E88D54 VA: 0x8E88D54
	private int[] findErrorLocations(ModulusPoly errorLocator) { }

	// RVA: 0x8E88EA8 Offset: 0x8E88EA8 VA: 0x8E88EA8
	private int[] findErrorMagnitudes(ModulusPoly errorEvaluator, ModulusPoly errorLocator, int[] errorLocations) { }
}
