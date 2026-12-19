// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public abstract class KeyedHashAlgorithm : HashAlgorithm // TypeDefIndex: 40505
{

	// Fields
	protected byte[] KeyValue; // 0x28

	// Properties
	public virtual byte[] Key { get; }

	// Methods

	// RVA: 0x89D92E0 Offset: 0x89D92E0 VA: 0x89D92E0
	protected void .ctor() { }

	// RVA: 0x89D927C Offset: 0x89D927C VA: 0x89D927C Slot: 13
	protected override void Dispose(bool disposing) { }

	// RVA: 0x89D96F4 Offset: 0x89D96F4 VA: 0x89D96F4 Slot: 23
	public virtual byte[] get_Key() { }
}
