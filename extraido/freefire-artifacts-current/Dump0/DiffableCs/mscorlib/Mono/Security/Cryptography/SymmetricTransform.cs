// Dll : mscorlib.dll
// Namespace: Mono.Security.Cryptography
internal abstract class SymmetricTransform : ICryptoTransform, IDisposable // TypeDefIndex: 39890
{

	// Fields
	protected SymmetricAlgorithm algo; // 0x10
	protected bool encrypt; // 0x18
	protected int BlockSizeByte; // 0x1C
	protected byte[] temp; // 0x20
	protected byte[] temp2; // 0x28
	private byte[] workBuff; // 0x30
	private byte[] workout; // 0x38
	protected PaddingMode padmode; // 0x40
	protected int FeedBackByte; // 0x44
	private bool m_disposed; // 0x48
	protected bool lastBlock; // 0x49
	private RandomNumberGenerator _rng; // 0x50

	// Properties
	public virtual bool CanTransformMultipleBlocks { get; }
	public virtual bool CanReuseTransform { get; }
	public virtual int InputBlockSize { get; }
	public virtual int OutputBlockSize { get; }
	private bool KeepLastBlock { get; }

	// Methods

	// RVA: 0x8998A58 Offset: 0x8998A58 VA: 0x8998A58
	public void .ctor(SymmetricAlgorithm symmAlgo, bool encryption, byte[] rgbIV) { }

	// RVA: 0x8998D80 Offset: 0x8998D80 VA: 0x8998D80 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8998E2C Offset: 0x8998E2C VA: 0x8998E2C Slot: 10
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8998EC4 Offset: 0x8998EC4 VA: 0x8998EC4 Slot: 11
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8998F44 Offset: 0x8998F44 VA: 0x8998F44 Slot: 12
	public virtual bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x8998F4C Offset: 0x8998F4C VA: 0x8998F4C Slot: 13
	public virtual bool get_CanReuseTransform() { }

	// RVA: 0x8998F54 Offset: 0x8998F54 VA: 0x8998F54 Slot: 14
	public virtual int get_InputBlockSize() { }

	// RVA: 0x8998F5C Offset: 0x8998F5C VA: 0x8998F5C Slot: 15
	public virtual int get_OutputBlockSize() { }

	// RVA: 0x8998F64 Offset: 0x8998F64 VA: 0x8998F64 Slot: 16
	protected virtual void Transform(byte[] input, byte[] output) { }

	//  Slot: 17
	protected abstract void ECB(byte[] input, byte[] output);

	// RVA: 0x89990A0 Offset: 0x89990A0 VA: 0x89990A0 Slot: 18
	protected virtual void CBC(byte[] input, byte[] output) { }

	// RVA: 0x8999248 Offset: 0x8999248 VA: 0x8999248 Slot: 19
	protected virtual void CFB(byte[] input, byte[] output) { }

	// RVA: 0x89995A8 Offset: 0x89995A8 VA: 0x89995A8 Slot: 20
	protected virtual void OFB(byte[] input, byte[] output) { }

	// RVA: 0x89995FC Offset: 0x89995FC VA: 0x89995FC Slot: 21
	protected virtual void CTS(byte[] input, byte[] output) { }

	// RVA: 0x8999650 Offset: 0x8999650 VA: 0x8999650
	private void CheckInput(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x89997AC Offset: 0x89997AC VA: 0x89997AC Slot: 22
	public virtual int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x89999E0 Offset: 0x89999E0 VA: 0x89999E0
	private bool get_KeepLastBlock() { }

	// RVA: 0x8999A04 Offset: 0x8999A04 VA: 0x8999A04
	private int InternalTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x8999BFC Offset: 0x8999BFC VA: 0x8999BFC
	private void Random(byte[] buffer, int start, int length) { }

	// RVA: 0x8999CF0 Offset: 0x8999CF0 VA: 0x8999CF0
	private void ThrowBadPaddingException(PaddingMode padding, int length, int position) { }

	// RVA: 0x8999FA4 Offset: 0x8999FA4 VA: 0x8999FA4 Slot: 23
	protected virtual byte[] FinalEncrypt(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x899A26C Offset: 0x899A26C VA: 0x899A26C Slot: 24
	protected virtual byte[] FinalDecrypt(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x899A570 Offset: 0x899A570 VA: 0x899A570 Slot: 25
	public virtual byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }
}
