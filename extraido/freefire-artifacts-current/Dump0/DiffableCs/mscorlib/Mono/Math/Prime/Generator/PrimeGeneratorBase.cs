// Dll : mscorlib.dll
// Namespace: Mono.Math.Prime.Generator
internal abstract class PrimeGeneratorBase // TypeDefIndex: 39900
{

	// Properties
	public virtual ConfidenceFactor Confidence { get; }
	public virtual PrimalityTest PrimalityTest { get; }
	public virtual int TrialDivisionBounds { get; }

	// Methods

	// RVA: 0x89A1EE8 Offset: 0x89A1EE8 VA: 0x89A1EE8 Slot: 4
	public virtual ConfidenceFactor get_Confidence() { }

	// RVA: 0x89A1EF0 Offset: 0x89A1EF0 VA: 0x89A1EF0 Slot: 5
	public virtual PrimalityTest get_PrimalityTest() { }

	// RVA: 0x89A1F68 Offset: 0x89A1F68 VA: 0x89A1F68 Slot: 6
	public virtual int get_TrialDivisionBounds() { }

	//  Slot: 7
	public abstract BigInteger GenerateNewPrime(int bits);

	// RVA: 0x89A1F70 Offset: 0x89A1F70 VA: 0x89A1F70
	protected void .ctor() { }
}
