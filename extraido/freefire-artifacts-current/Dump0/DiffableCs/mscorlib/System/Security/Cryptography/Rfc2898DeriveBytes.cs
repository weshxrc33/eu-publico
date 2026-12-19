// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
public class Rfc2898DeriveBytes : DeriveBytes // TypeDefIndex: 40465
{

	// Fields
	private readonly byte[] _password; // 0x10
	private byte[] _salt; // 0x18
	private uint _iterations; // 0x20
	private HMAC _hmac; // 0x28
	private int _blockSize; // 0x30
	private byte[] _buffer; // 0x38
	private uint _block; // 0x40
	private int _startIndex; // 0x44
	private int _endIndex; // 0x48
	[CompilerGenerated]
	private readonly HashAlgorithmName <HashAlgorithm>k__BackingField; // 0x50

	// Properties
	public HashAlgorithmName HashAlgorithm { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x89CE518 Offset: 0x89CE518 VA: 0x89CE518
	public HashAlgorithmName get_HashAlgorithm() { }

	// RVA: 0x89CE520 Offset: 0x89CE520 VA: 0x89CE520
	public void .ctor(byte[] password, byte[] salt, int iterations, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x89CEB6C Offset: 0x89CEB6C VA: 0x89CEB6C
	public void .ctor(string password, byte[] salt) { }

	// RVA: 0x89CEB74 Offset: 0x89CEB74 VA: 0x89CEB74
	public void .ctor(string password, byte[] salt, int iterations) { }

	// RVA: 0x89CEC98 Offset: 0x89CEC98 VA: 0x89CEC98
	public void .ctor(string password, byte[] salt, int iterations, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x89CED1C Offset: 0x89CED1C VA: 0x89CED1C Slot: 6
	protected override void Dispose(bool disposing) { }

	// RVA: 0x89CEEC4 Offset: 0x89CEEC4 VA: 0x89CEEC4 Slot: 5
	public override byte[] GetBytes(int cb) { }

	// RVA: 0x89CE7C0 Offset: 0x89CE7C0 VA: 0x89CE7C0
	private HMAC OpenHmac() { }

	// RVA: 0x89CEAD8 Offset: 0x89CEAD8 VA: 0x89CEAD8
	private void Initialize() { }

	// RVA: 0x89CF0A4 Offset: 0x89CF0A4 VA: 0x89CF0A4
	private byte[] Func() { }
}
