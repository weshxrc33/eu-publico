// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public interface ICryptoTransform : IDisposable // TypeDefIndex: 40504
{

	// Properties
	public abstract int InputBlockSize { get; }
	public abstract int OutputBlockSize { get; }
	public abstract bool CanTransformMultipleBlocks { get; }
	public abstract bool CanReuseTransform { get; }

	// Methods

	//  Slot: 0
	public abstract int get_InputBlockSize();

	//  Slot: 1
	public abstract int get_OutputBlockSize();

	//  Slot: 2
	public abstract bool get_CanTransformMultipleBlocks();

	//  Slot: 3
	public abstract bool get_CanReuseTransform();

	//  Slot: 4
	public abstract int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset);

	//  Slot: 5
	public abstract byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount);
}
