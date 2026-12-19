// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public class MACTripleDES : KeyedHashAlgorithm // TypeDefIndex: 40506
{

	// Fields
	private ICryptoTransform m_encryptor; // 0x30
	private CryptoStream _cs; // 0x38
	private TailStream _ts; // 0x40
	private int m_bytesPerBlock; // 0x48
	private TripleDES des; // 0x50

	// Methods

	// RVA: 0x89D9770 Offset: 0x89D9770 VA: 0x89D9770
	public void .ctor() { }

	// RVA: 0x89D9924 Offset: 0x89D9924 VA: 0x89D9924 Slot: 20
	public override void Initialize() { }

	// RVA: 0x89D9930 Offset: 0x89D9930 VA: 0x89D9930 Slot: 18
	protected override void HashCore(byte[] rgbData, int ibStart, int cbSize) { }

	// RVA: 0x89D9C08 Offset: 0x89D9C08 VA: 0x89D9C08 Slot: 19
	protected override byte[] HashFinal() { }

	// RVA: 0x89D9EE4 Offset: 0x89D9EE4 VA: 0x89D9EE4 Slot: 13
	protected override void Dispose(bool disposing) { }
}
