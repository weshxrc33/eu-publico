// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public abstract class AsymmetricAlgorithm : IDisposable // TypeDefIndex: 40479
{

	// Fields
	protected int KeySizeValue; // 0x10
	protected KeySizes[] LegalKeySizesValue; // 0x18

	// Properties
	public virtual int KeySize { get; set; }

	// Methods

	// RVA: 0x89D6A7C Offset: 0x89D6A7C VA: 0x89D6A7C
	protected void .ctor() { }

	// RVA: 0x89D6A84 Offset: 0x89D6A84 VA: 0x89D6A84 Slot: 4
	public void Dispose() { }

	// RVA: 0x89D6B1C Offset: 0x89D6B1C VA: 0x89D6B1C
	public void Clear() { }

	// RVA: 0x89D6BB4 Offset: 0x89D6BB4 VA: 0x89D6BB4 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x89D6BB8 Offset: 0x89D6BB8 VA: 0x89D6BB8 Slot: 6
	public virtual int get_KeySize() { }

	// RVA: 0x89D6BC0 Offset: 0x89D6BC0 VA: 0x89D6BC0 Slot: 7
	public virtual void set_KeySize(int value) { }

	// RVA: 0x89D6CA0 Offset: 0x89D6CA0 VA: 0x89D6CA0 Slot: 8
	public virtual string ToXmlString(bool includePrivateParameters) { }
}
