// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
public abstract class HashAlgorithm : IDisposable, ICryptoTransform // TypeDefIndex: 40474
{

	// Fields
	private bool _disposed; // 0x10
	protected int HashSizeValue; // 0x14
	protected internal byte[] HashValue; // 0x18
	protected int State; // 0x20

	// Properties
	public virtual int HashSize { get; }
	public virtual byte[] Hash { get; }
	public virtual int InputBlockSize { get; }
	public virtual int OutputBlockSize { get; }
	public virtual bool CanTransformMultipleBlocks { get; }
	public virtual bool CanReuseTransform { get; }

	// Methods

	// RVA: 0x89D4A44 Offset: 0x89D4A44 VA: 0x89D4A44
	protected void .ctor() { }

	// RVA: 0x89D4A4C Offset: 0x89D4A4C VA: 0x89D4A4C
	public static HashAlgorithm Create(string hashName) { }

	// RVA: 0x89D4AD4 Offset: 0x89D4AD4 VA: 0x89D4AD4 Slot: 11
	public virtual int get_HashSize() { }

	// RVA: 0x89D4ADC Offset: 0x89D4ADC VA: 0x89D4ADC Slot: 12
	public virtual byte[] get_Hash() { }

	// RVA: 0x89D4C30 Offset: 0x89D4C30 VA: 0x89D4C30
	public byte[] ComputeHash(byte[] buffer) { }

	// RVA: 0x89CFA40 Offset: 0x89CFA40 VA: 0x89CFA40
	public bool TryComputeHash(ReadOnlySpan<byte> source, Span<byte> destination, out int bytesWritten) { }

	// RVA: 0x89D4DF8 Offset: 0x89D4DF8 VA: 0x89D4DF8
	public byte[] ComputeHash(byte[] buffer, int offset, int count) { }

	// RVA: 0x89D4FC8 Offset: 0x89D4FC8 VA: 0x89D4FC8
	public byte[] ComputeHash(Stream inputStream) { }

	// RVA: 0x89D4D1C Offset: 0x89D4D1C VA: 0x89D4D1C
	private byte[] CaptureHashCodeAndReinitialize() { }

	// RVA: 0x89CEE24 Offset: 0x89CEE24 VA: 0x89CEE24 Slot: 4
	public void Dispose() { }

	// RVA: 0x89D52DC Offset: 0x89D52DC VA: 0x89D52DC
	public void Clear() { }

	// RVA: 0x89D539C Offset: 0x89D539C VA: 0x89D539C Slot: 13
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x89D53AC Offset: 0x89D53AC VA: 0x89D53AC Slot: 14
	public virtual int get_InputBlockSize() { }

	// RVA: 0x89D53B4 Offset: 0x89D53B4 VA: 0x89D53B4 Slot: 15
	public virtual int get_OutputBlockSize() { }

	// RVA: 0x89D53BC Offset: 0x89D53BC VA: 0x89D53BC Slot: 16
	public virtual bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x89D53C4 Offset: 0x89D53C4 VA: 0x89D53C4 Slot: 17
	public virtual bool get_CanReuseTransform() { }

	// RVA: 0x89D53CC Offset: 0x89D53CC VA: 0x89D53CC Slot: 9
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x89D5614 Offset: 0x89D5614 VA: 0x89D5614 Slot: 10
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x89D548C Offset: 0x89D548C VA: 0x89D548C
	private void ValidateTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	//  Slot: 18
	protected abstract void HashCore(byte[] array, int ibStart, int cbSize);

	//  Slot: 19
	protected abstract byte[] HashFinal();

	//  Slot: 20
	public abstract void Initialize();

	// RVA: 0x89D5734 Offset: 0x89D5734 VA: 0x89D5734 Slot: 21
	protected virtual void HashCore(ReadOnlySpan<byte> source) { }

	// RVA: 0x89D5A14 Offset: 0x89D5A14 VA: 0x89D5A14 Slot: 22
	protected virtual bool TryHashFinal(Span<byte> destination, out int bytesWritten) { }
}
