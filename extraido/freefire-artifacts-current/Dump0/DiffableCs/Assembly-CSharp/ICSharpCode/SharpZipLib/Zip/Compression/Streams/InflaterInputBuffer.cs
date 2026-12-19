// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression.Streams
public class InflaterInputBuffer // TypeDefIndex: 1233
{

	// Fields
	private int rawLength; // 0x10
	private byte[] rawData; // 0x18
	private int clearTextLength; // 0x20
	private byte[] clearText; // 0x28
	private byte[] internalClearText; // 0x30
	private int available; // 0x38
	private ICryptoTransform cryptoTransform; // 0x40
	private Stream inputStream; // 0x48

	// Properties
	public int RawLength { get; }
	public byte[] RawData { get; }
	public int ClearTextLength { get; }
	public byte[] ClearText { get; }
	public int Available { get; set; }
	public ICryptoTransform CryptoTransform { set; }

	// Methods

	// RVA: 0x1CDCAE8 Offset: 0x1CDCAE8 VA: 0x1CDCAE8
	public void .ctor(Stream stream) { }

	// RVA: 0x1CDCAF0 Offset: 0x1CDCAF0 VA: 0x1CDCAF0
	public void .ctor(Stream stream, int bufferSize) { }

	// RVA: 0x1CDCBA8 Offset: 0x1CDCBA8 VA: 0x1CDCBA8
	public void Reset(Stream stream, int bufferSize) { }

	// RVA: 0x1CDCC58 Offset: 0x1CDCC58 VA: 0x1CDCC58
	public int get_RawLength() { }

	// RVA: 0x1CDCC60 Offset: 0x1CDCC60 VA: 0x1CDCC60
	public byte[] get_RawData() { }

	// RVA: 0x1CDCC68 Offset: 0x1CDCC68 VA: 0x1CDCC68
	public int get_ClearTextLength() { }

	// RVA: 0x1CDCC70 Offset: 0x1CDCC70 VA: 0x1CDCC70
	public byte[] get_ClearText() { }

	// RVA: 0x1CDCC78 Offset: 0x1CDCC78 VA: 0x1CDCC78
	public int get_Available() { }

	// RVA: 0x1CDCC80 Offset: 0x1CDCC80 VA: 0x1CDCC80
	public void set_Available(int value) { }

	// RVA: 0x1CDCC88 Offset: 0x1CDCC88 VA: 0x1CDCC88
	public void SetInflaterInput(Inflater inflater) { }

	// RVA: 0x1CDCCF4 Offset: 0x1CDCCF4 VA: 0x1CDCCF4
	public void Fill() { }

	// RVA: 0x1CDCE60 Offset: 0x1CDCE60 VA: 0x1CDCE60
	public int ReadRawBuffer(byte[] buffer) { }

	// RVA: 0x1CDCE7C Offset: 0x1CDCE7C VA: 0x1CDCE7C
	public int ReadRawBuffer(byte[] outBuffer, int offset, int length) { }

	// RVA: 0x1CDCFCC Offset: 0x1CDCFCC VA: 0x1CDCFCC
	public int ReadClearTextBuffer(byte[] outBuffer, int offset, int length) { }

	// RVA: 0x1CDD11C Offset: 0x1CDD11C VA: 0x1CDD11C
	public int ReadLeByte() { }

	// RVA: 0x1CDD1D0 Offset: 0x1CDD1D0 VA: 0x1CDD1D0
	public int ReadLeShort() { }

	// RVA: 0x1CDD200 Offset: 0x1CDD200 VA: 0x1CDD200
	public int ReadLeInt() { }

	// RVA: 0x1CDD258 Offset: 0x1CDD258 VA: 0x1CDD258
	public long ReadLeLong() { }

	// RVA: 0x1CDD2EC Offset: 0x1CDD2EC VA: 0x1CDD2EC
	public void set_CryptoTransform(ICryptoTransform value) { }
}
