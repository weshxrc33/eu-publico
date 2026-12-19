// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public abstract class HMAC : KeyedHashAlgorithm // TypeDefIndex: 40497
{

	// Fields
	private int blockSizeValue; // 0x30
	internal string m_hashName; // 0x38
	internal HashAlgorithm m_hash1; // 0x40
	internal HashAlgorithm m_hash2; // 0x48
	private byte[] m_inner; // 0x50
	private byte[] m_outer; // 0x58
	private bool m_hashing; // 0x60

	// Properties
	protected int BlockSizeValue { get; set; }
	public override byte[] Key { get; }

	// Methods

	// RVA: 0x89D8A24 Offset: 0x89D8A24 VA: 0x89D8A24
	protected int get_BlockSizeValue() { }

	// RVA: 0x89D8A2C Offset: 0x89D8A2C VA: 0x89D8A2C
	protected void set_BlockSizeValue(int value) { }

	// RVA: 0x89D8A34 Offset: 0x89D8A34 VA: 0x89D8A34
	private void UpdateIOPadBuffers() { }

	// RVA: 0x89D8BEC Offset: 0x89D8BEC VA: 0x89D8BEC
	internal void InitializeKey(byte[] key) { }

	// RVA: 0x89D8D20 Offset: 0x89D8D20 VA: 0x89D8D20 Slot: 23
	public override byte[] get_Key() { }

	// RVA: 0x89D8D9C Offset: 0x89D8D9C VA: 0x89D8D9C Slot: 20
	public override void Initialize() { }

	// RVA: 0x89D8E08 Offset: 0x89D8E08 VA: 0x89D8E08 Slot: 18
	protected override void HashCore(byte[] rgb, int ib, int cb) { }

	// RVA: 0x89D8EF8 Offset: 0x89D8EF8 VA: 0x89D8EF8 Slot: 19
	protected override byte[] HashFinal() { }

	// RVA: 0x89D90D0 Offset: 0x89D90D0 VA: 0x89D90D0 Slot: 13
	protected override void Dispose(bool disposing) { }

	// RVA: 0x89D92D0 Offset: 0x89D92D0 VA: 0x89D92D0
	protected void .ctor() { }
}
