// Dll : zxing.unity.dll
// Namespace: ZXing.Common.ReedSolomon
public sealed class ReedSolomonDecoder // TypeDefIndex: 43084
{

	// Fields
	private readonly GenericGF field; // 0x10

	// Methods

	// RVA: 0x8EEB544 Offset: 0x8EEB544 VA: 0x8EEB544
	public void .ctor(GenericGF field) { }

	// RVA: 0x8EEB578 Offset: 0x8EEB578 VA: 0x8EEB578
	public bool decodeWithECCount(int[] received, int twoS, out int errorsCorrected) { }

	// RVA: 0x8EEB8D0 Offset: 0x8EEB8D0 VA: 0x8EEB8D0
	internal GenericGFPoly[] runEuclideanAlgorithm(GenericGFPoly a, GenericGFPoly b, int R) { }

	// RVA: 0x8EEBBFC Offset: 0x8EEBBFC VA: 0x8EEBBFC
	private int[] findErrorLocations(GenericGFPoly errorLocator) { }

	// RVA: 0x8EEBDB4 Offset: 0x8EEBDB4 VA: 0x8EEBDB4
	private int[] findErrorMagnitudes(GenericGFPoly errorEvaluator, int[] errorLocations) { }
}
