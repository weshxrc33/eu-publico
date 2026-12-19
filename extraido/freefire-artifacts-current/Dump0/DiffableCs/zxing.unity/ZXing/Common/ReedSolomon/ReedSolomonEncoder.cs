// Dll : zxing.unity.dll
// Namespace: ZXing.Common.ReedSolomon
public sealed class ReedSolomonEncoder // TypeDefIndex: 43085
{

	// Fields
	private readonly GenericGF field; // 0x10
	private readonly IList<GenericGFPoly> cachedGenerators; // 0x18

	// Methods

	// RVA: 0x8EEC02C Offset: 0x8EEC02C VA: 0x8EEC02C
	public void .ctor(GenericGF field) { }

	// RVA: 0x8EEC1CC Offset: 0x8EEC1CC VA: 0x8EEC1CC
	private GenericGFPoly buildGenerator(int degree) { }

	// RVA: 0x8EEC61C Offset: 0x8EEC61C VA: 0x8EEC61C
	public void encode(int[] toEncode, int ecBytes) { }
}
