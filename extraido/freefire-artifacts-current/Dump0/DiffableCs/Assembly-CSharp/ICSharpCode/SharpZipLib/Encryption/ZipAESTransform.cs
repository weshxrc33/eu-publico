// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Encryption
internal class ZipAESTransform : ICryptoTransform, IDisposable // TypeDefIndex: 1247
{

	// Fields
	private const int PWD_VER_LENGTH = 2;
	private const int KEY_ROUNDS = 1000;
	private const int ENCRYPT_BLOCK = 16;
	private int _blockSize; // 0x10
	private ICryptoTransform _encryptor; // 0x18
	private readonly byte[] _counterNonce; // 0x20
	private byte[] _encryptBuffer; // 0x28
	private int _encrPos; // 0x30
	private byte[] _pwdVerifier; // 0x38
	private HMACSHA1 _hmacsha1; // 0x40
	private bool _finalised; // 0x48
	private bool _writeMode; // 0x49

	// Properties
	public byte[] PwdVerifier { get; }
	public int InputBlockSize { get; }
	public int OutputBlockSize { get; }
	public bool CanTransformMultipleBlocks { get; }
	public bool CanReuseTransform { get; }

	// Methods

	// RVA: 0x1DC5030 Offset: 0x1DC5030 VA: 0x1DC5030
	public void .ctor(string key, byte[] saltBytes, int blockSize, bool writeMode) { }

	// RVA: 0x1DC5368 Offset: 0x1DC5368 VA: 0x1DC5368 Slot: 8
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x1DC55D0 Offset: 0x1DC55D0 VA: 0x1DC55D0
	public byte[] get_PwdVerifier() { }

	// RVA: 0x1DC55D8 Offset: 0x1DC55D8 VA: 0x1DC55D8
	public byte[] GetAuthCode() { }

	// RVA: 0x1DC5674 Offset: 0x1DC5674 VA: 0x1DC5674 Slot: 9
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x1DC56C8 Offset: 0x1DC56C8 VA: 0x1DC56C8 Slot: 4
	public int get_InputBlockSize() { }

	// RVA: 0x1DC56D0 Offset: 0x1DC56D0 VA: 0x1DC56D0 Slot: 5
	public int get_OutputBlockSize() { }

	// RVA: 0x1DC56D8 Offset: 0x1DC56D8 VA: 0x1DC56D8 Slot: 6
	public bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x1DC56E0 Offset: 0x1DC56E0 VA: 0x1DC56E0 Slot: 7
	public bool get_CanReuseTransform() { }

	// RVA: 0x1DC56E8 Offset: 0x1DC56E8 VA: 0x1DC56E8 Slot: 10
	public void Dispose() { }
}
