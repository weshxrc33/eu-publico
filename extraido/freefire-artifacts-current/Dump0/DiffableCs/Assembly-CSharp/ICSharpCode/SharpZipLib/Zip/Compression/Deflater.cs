// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression
public class Deflater // TypeDefIndex: 1221
{

	// Fields
	public const int BEST_COMPRESSION = 9;
	public const int BEST_SPEED = 1;
	public const int DEFAULT_COMPRESSION = -1;
	public const int NO_COMPRESSION = 0;
	public const int DEFLATED = 8;
	private const int IS_SETDICT = 1;
	private const int IS_FLUSHING = 4;
	private const int IS_FINISHING = 8;
	private const int INIT_STATE = 0;
	private const int SETDICT_STATE = 1;
	private const int BUSY_STATE = 16;
	private const int FLUSHING_STATE = 20;
	private const int FINISHING_STATE = 28;
	private const int FINISHED_STATE = 30;
	private const int CLOSED_STATE = 127;
	private int level; // 0x10
	private bool noZlibHeaderOrFooter; // 0x14
	private int state; // 0x18
	private long totalOut; // 0x20
	private DeflaterPending pending; // 0x28
	private DeflaterEngine engine; // 0x30

	// Properties
	public int Adler { get; }
	public long TotalIn { get; }
	public long TotalOut { get; }
	public bool IsFinished { get; }
	public bool IsNeedingInput { get; }

	// Methods

	// RVA: 0x1CD2448 Offset: 0x1CD2448 VA: 0x1CD2448
	public void .ctor() { }

	// RVA: 0x1CD2454 Offset: 0x1CD2454 VA: 0x1CD2454
	public void .ctor(int level) { }

	// RVA: 0x1CCEC10 Offset: 0x1CCEC10 VA: 0x1CCEC10
	public void .ctor(int level, bool noZlibHeaderOrFooter) { }

	// RVA: 0x1CD09C4 Offset: 0x1CD09C4 VA: 0x1CD09C4
	public void Reset() { }

	// RVA: 0x1CD27B8 Offset: 0x1CD27B8 VA: 0x1CD27B8
	public int get_Adler() { }

	// RVA: 0x1CD2808 Offset: 0x1CD2808 VA: 0x1CD2808
	public long get_TotalIn() { }

	// RVA: 0x1CD2824 Offset: 0x1CD2824 VA: 0x1CD2824
	public long get_TotalOut() { }

	// RVA: 0x1CD282C Offset: 0x1CD282C VA: 0x1CD282C
	public void Flush() { }

	// RVA: 0x1CD283C Offset: 0x1CD283C VA: 0x1CD283C
	public void Finish() { }

	// RVA: 0x1CD284C Offset: 0x1CD284C VA: 0x1CD284C
	public bool get_IsFinished() { }

	// RVA: 0x1CD2894 Offset: 0x1CD2894 VA: 0x1CD2894
	public bool get_IsNeedingInput() { }

	// RVA: 0x1CD28C8 Offset: 0x1CD28C8 VA: 0x1CD28C8
	public void SetInput(byte[] input) { }

	// RVA: 0x1CD28E4 Offset: 0x1CD28E4 VA: 0x1CD28E4
	public void SetInput(byte[] input, int offset, int count) { }

	// RVA: 0x1CCF29C Offset: 0x1CCF29C VA: 0x1CCF29C
	public void SetLevel(int level) { }

	// RVA: 0x1CD2D6C Offset: 0x1CD2D6C VA: 0x1CD2D6C
	public int GetLevel() { }

	// RVA: 0x1CD264C Offset: 0x1CD264C VA: 0x1CD264C
	public void SetStrategy(DeflateStrategy strategy) { }

	// RVA: 0x1CD2D74 Offset: 0x1CD2D74 VA: 0x1CD2D74
	public int Deflate(byte[] output) { }

	// RVA: 0x1CD2D90 Offset: 0x1CD2D90 VA: 0x1CD2D90
	public int Deflate(byte[] output, int offset, int length) { }

	// RVA: 0x1CD3644 Offset: 0x1CD3644 VA: 0x1CD3644
	public void SetDictionary(byte[] dictionary) { }

	// RVA: 0x1CD3660 Offset: 0x1CD3660 VA: 0x1CD3660
	public void SetDictionary(byte[] dictionary, int index, int count) { }
}
