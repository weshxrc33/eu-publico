// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression
public class DeflaterEngine : DeflaterConstants // TypeDefIndex: 1224
{

	// Fields
	private const int TooFar = 4096;
	private int ins_h; // 0x10
	private short[] head; // 0x18
	private short[] prev; // 0x20
	private int matchStart; // 0x28
	private int matchLen; // 0x2C
	private bool prevAvailable; // 0x30
	private int blockStart; // 0x34
	private int strstart; // 0x38
	private int lookahead; // 0x3C
	private byte[] window; // 0x40
	private DeflateStrategy strategy; // 0x48
	private int max_chain; // 0x4C
	private int max_lazy; // 0x50
	private int niceLength; // 0x54
	private int goodLength; // 0x58
	private int compressionFunction; // 0x5C
	private byte[] inputBuf; // 0x60
	private long totalIn; // 0x68
	private int inputOff; // 0x70
	private int inputEnd; // 0x74
	private DeflaterPending pending; // 0x78
	private DeflaterHuffman huffman; // 0x80
	private Adler32 adler; // 0x88

	// Properties
	public int Adler { get; }
	public long TotalIn { get; }
	public DeflateStrategy Strategy { get; set; }

	// Methods

	// RVA: 0x1CD24CC Offset: 0x1CD24CC VA: 0x1CD24CC
	public void .ctor(DeflaterPending pending) { }

	// RVA: 0x1CD33AC Offset: 0x1CD33AC VA: 0x1CD33AC
	public bool Deflate(bool flush, bool finish) { }

	// RVA: 0x1CD2958 Offset: 0x1CD2958 VA: 0x1CD2958
	public void SetInput(byte[] buffer, int offset, int count) { }

	// RVA: 0x1CD28B8 Offset: 0x1CD28B8 VA: 0x1CD28B8
	public bool NeedsInput() { }

	// RVA: 0x1CD36C8 Offset: 0x1CD36C8 VA: 0x1CD36C8
	public void SetDictionary(byte[] buffer, int offset, int length) { }

	// RVA: 0x1CD2674 Offset: 0x1CD2674 VA: 0x1CD2674
	public void Reset() { }

	// RVA: 0x1CD32AC Offset: 0x1CD32AC VA: 0x1CD32AC
	public void ResetAdler() { }

	// RVA: 0x1CD27E4 Offset: 0x1CD27E4 VA: 0x1CD27E4
	public int get_Adler() { }

	// RVA: 0x1CD44F0 Offset: 0x1CD44F0 VA: 0x1CD44F0
	public long get_TotalIn() { }

	// RVA: 0x1CD44F8 Offset: 0x1CD44F8 VA: 0x1CD44F8
	public DeflateStrategy get_Strategy() { }

	// RVA: 0x1CD4500 Offset: 0x1CD4500 VA: 0x1CD4500
	public void set_Strategy(DeflateStrategy value) { }

	// RVA: 0x1CD2AB8 Offset: 0x1CD2AB8 VA: 0x1CD2AB8
	public void SetLevel(int level) { }

	// RVA: 0x1CD3B18 Offset: 0x1CD3B18 VA: 0x1CD3B18
	public void FillWindow() { }

	// RVA: 0x1CD4318 Offset: 0x1CD4318 VA: 0x1CD4318
	private void UpdateHash() { }

	// RVA: 0x1CD4368 Offset: 0x1CD4368 VA: 0x1CD4368
	private int InsertString() { }

	// RVA: 0x1CD5058 Offset: 0x1CD5058 VA: 0x1CD5058
	private void SlideWindow() { }

	// RVA: 0x1CD51CC Offset: 0x1CD51CC VA: 0x1CD51CC
	private bool FindLongestMatch(int curMatch) { }

	// RVA: 0x1CD3C30 Offset: 0x1CD3C30 VA: 0x1CD3C30
	private bool DeflateStored(bool flush, bool finish) { }

	// RVA: 0x1CD3DC8 Offset: 0x1CD3DC8 VA: 0x1CD3DC8
	private bool DeflateFast(bool flush, bool finish) { }

	// RVA: 0x1CD4040 Offset: 0x1CD4040 VA: 0x1CD4040
	private bool DeflateSlow(bool flush, bool finish) { }
}
