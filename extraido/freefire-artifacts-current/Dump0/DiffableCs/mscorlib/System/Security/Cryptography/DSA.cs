// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public abstract class DSA : AsymmetricAlgorithm // TypeDefIndex: 40494
{

	// Methods

	// RVA: 0x89D8494 Offset: 0x89D8494 VA: 0x89D8494
	protected void .ctor() { }

	// RVA: 0x89D849C Offset: 0x89D849C VA: 0x89D849C Slot: 8
	public override string ToXmlString(bool includePrivateParameters) { }

	//  Slot: 9
	public abstract DSAParameters ExportParameters(bool includePrivateParameters);
}
