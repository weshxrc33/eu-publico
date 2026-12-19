// Dll : mscorlib.dll
// Namespace: Mono.Math.Prime.Generator
internal class SequentialSearchPrimeGeneratorBase : PrimeGeneratorBase // TypeDefIndex: 39901
{

	// Methods

	// RVA: 0x89A1F78 Offset: 0x89A1F78 VA: 0x89A1F78 Slot: 8
	protected virtual BigInteger GenerateSearchBase(int bits, object context) { }

	// RVA: 0x89A2080 Offset: 0x89A2080 VA: 0x89A2080 Slot: 7
	public override BigInteger GenerateNewPrime(int bits) { }

	// RVA: 0x89A20BC Offset: 0x89A20BC VA: 0x89A20BC Slot: 9
	public virtual BigInteger GenerateNewPrime(int bits, object context) { }

	// RVA: 0x89A24C0 Offset: 0x89A24C0 VA: 0x89A24C0 Slot: 10
	protected virtual bool IsPrimeAcceptable(BigInteger bi, object context) { }

	// RVA: 0x899FC60 Offset: 0x899FC60 VA: 0x899FC60
	public void .ctor() { }
}
