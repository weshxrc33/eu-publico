// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public sealed class RijndaelManagedTransform : ICryptoTransform, IDisposable // TypeDefIndex: 40517
{

	// Fields
	private CipherMode m_cipherMode; // 0x10
	private PaddingMode m_paddingValue; // 0x14
	private RijndaelManagedTransformMode m_transformMode; // 0x18
	private int m_blockSizeBits; // 0x1C
	private int m_blockSizeBytes; // 0x20
	private int m_inputBlockSize; // 0x24
	private int m_outputBlockSize; // 0x28
	private int[] m_encryptKeyExpansion; // 0x30
	private int[] m_decryptKeyExpansion; // 0x38
	private int m_Nr; // 0x40
	private int m_Nb; // 0x44
	private int m_Nk; // 0x48
	private int[] m_encryptindex; // 0x50
	private int[] m_decryptindex; // 0x58
	private int[] m_IV; // 0x60
	private int[] m_lastBlockBuffer; // 0x68
	private byte[] m_depadBuffer; // 0x70
	private byte[] m_shiftRegister; // 0x78
	private static readonly byte[] s_Sbox; // 0x0
	private static readonly int[] s_Rcon; // 0x8
	private static readonly int[] s_T; // 0x10
	private static readonly int[] s_TF; // 0x18
	private static readonly int[] s_iT; // 0x20
	private static readonly int[] s_iTF; // 0x28

	// Properties
	public int InputBlockSize { get; }
	public int OutputBlockSize { get; }
	public bool CanTransformMultipleBlocks { get; }
	public bool CanReuseTransform { get; }

	// Methods

	// RVA: 0x89DB71C Offset: 0x89DB71C VA: 0x89DB71C
	internal void .ctor(byte[] rgbKey, CipherMode mode, byte[] rgbIV, int blockSize, int feedbackSize, PaddingMode PaddingValue, RijndaelManagedTransformMode transformMode) { }

	// RVA: 0x89DC3C4 Offset: 0x89DC3C4 VA: 0x89DC3C4 Slot: 10
	public void Dispose() { }

	// RVA: 0x89DC3CC Offset: 0x89DC3CC VA: 0x89DC3CC
	private void Dispose(bool disposing) { }

	// RVA: 0x89DC4F8 Offset: 0x89DC4F8 VA: 0x89DC4F8 Slot: 4
	public int get_InputBlockSize() { }

	// RVA: 0x89DC500 Offset: 0x89DC500 VA: 0x89DC500 Slot: 5
	public int get_OutputBlockSize() { }

	// RVA: 0x89DC508 Offset: 0x89DC508 VA: 0x89DC508 Slot: 6
	public bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x89DC510 Offset: 0x89DC510 VA: 0x89DC510 Slot: 7
	public bool get_CanReuseTransform() { }

	// RVA: 0x89DC518 Offset: 0x89DC518 VA: 0x89DC518 Slot: 8
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x89DDFC8 Offset: 0x89DDFC8 VA: 0x89DDFC8 Slot: 9
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x89DE3A4 Offset: 0x89DE3A4 VA: 0x89DE3A4
	public void Reset() { }

	// RVA: 0x89DC828 Offset: 0x89DC828 VA: 0x89DC828
	private int EncryptData(byte[] inputBuffer, int inputOffset, int inputCount, ref byte[] outputBuffer, int outputOffset, PaddingMode paddingMode, bool fLast) { }

	// RVA: 0x89DD4E4 Offset: 0x89DD4E4 VA: 0x89DD4E4
	private int DecryptData(byte[] inputBuffer, int inputOffset, int inputCount, ref byte[] outputBuffer, int outputOffset, PaddingMode paddingMode, bool fLast) { }

	// RVA: 0x89DE42C Offset: 0x89DE42C VA: 0x89DE42C
	private void Enc(int* encryptindex, int* encryptKeyExpansion, int* T, int* TF, int* work, int* temp) { }

	// RVA: 0x89DE5FC Offset: 0x89DE5FC VA: 0x89DE5FC
	private void Dec(int* decryptindex, int* decryptKeyExpansion, int* iT, int* iTF, int* work, int* temp) { }

	// RVA: 0x89DBE54 Offset: 0x89DBE54 VA: 0x89DBE54
	private void GenerateKeyExpansion(byte[] rgbKey) { }

	// RVA: 0x89DE8EC Offset: 0x89DE8EC VA: 0x89DE8EC
	private static int rot1(int val) { }

	// RVA: 0x89DE8E4 Offset: 0x89DE8E4 VA: 0x89DE8E4
	private static int rot2(int val) { }

	// RVA: 0x89DE7D4 Offset: 0x89DE7D4 VA: 0x89DE7D4
	private static int rot3(int val) { }

	// RVA: 0x89DE7DC Offset: 0x89DE7DC VA: 0x89DE7DC
	private static int SubWord(int a) { }

	// RVA: 0x89DE8C0 Offset: 0x89DE8C0 VA: 0x89DE8C0
	private static int MulX(int x) { }

	// RVA: 0x89DE8F4 Offset: 0x89DE8F4 VA: 0x89DE8F4
	private static void .cctor() { }
}
