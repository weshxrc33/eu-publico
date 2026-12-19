// Dll : zxing.unity.dll
// Namespace: ZXing
public sealed class Result // TypeDefIndex: 42880
{

	// Fields
	[CompilerGenerated]
	private string <Text>k__BackingField; // 0x10
	[CompilerGenerated]
	private byte[] <RawBytes>k__BackingField; // 0x18
	[CompilerGenerated]
	private ResultPoint[] <ResultPoints>k__BackingField; // 0x20
	[CompilerGenerated]
	private BarcodeFormat <BarcodeFormat>k__BackingField; // 0x28
	[CompilerGenerated]
	private IDictionary<ResultMetadataType, object> <ResultMetadata>k__BackingField; // 0x30
	[CompilerGenerated]
	private long <Timestamp>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <NumBits>k__BackingField; // 0x40

	// Properties
	public string Text { get; set; }
	public byte[] RawBytes { get; set; }
	public ResultPoint[] ResultPoints { get; set; }
	public BarcodeFormat BarcodeFormat { get; set; }
	public IDictionary<ResultMetadataType, object> ResultMetadata { get; set; }
	private long Timestamp { set; }
	private int NumBits { set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8E522BC Offset: 0x8E522BC VA: 0x8E522BC
	public string get_Text() { }

	[CompilerGenerated]
	// RVA: 0x8E522C4 Offset: 0x8E522C4 VA: 0x8E522C4
	private void set_Text(string value) { }

	[CompilerGenerated]
	// RVA: 0x8E522CC Offset: 0x8E522CC VA: 0x8E522CC
	public byte[] get_RawBytes() { }

	[CompilerGenerated]
	// RVA: 0x8E522D4 Offset: 0x8E522D4 VA: 0x8E522D4
	private void set_RawBytes(byte[] value) { }

	[CompilerGenerated]
	// RVA: 0x8E522DC Offset: 0x8E522DC VA: 0x8E522DC
	public ResultPoint[] get_ResultPoints() { }

	[CompilerGenerated]
	// RVA: 0x8E522E4 Offset: 0x8E522E4 VA: 0x8E522E4
	private void set_ResultPoints(ResultPoint[] value) { }

	[CompilerGenerated]
	// RVA: 0x8E522EC Offset: 0x8E522EC VA: 0x8E522EC
	public BarcodeFormat get_BarcodeFormat() { }

	[CompilerGenerated]
	// RVA: 0x8E522F4 Offset: 0x8E522F4 VA: 0x8E522F4
	private void set_BarcodeFormat(BarcodeFormat value) { }

	[CompilerGenerated]
	// RVA: 0x8E522FC Offset: 0x8E522FC VA: 0x8E522FC
	public IDictionary<ResultMetadataType, object> get_ResultMetadata() { }

	[CompilerGenerated]
	// RVA: 0x8E52304 Offset: 0x8E52304 VA: 0x8E52304
	private void set_ResultMetadata(IDictionary<ResultMetadataType, object> value) { }

	[CompilerGenerated]
	// RVA: 0x8E5230C Offset: 0x8E5230C VA: 0x8E5230C
	private void set_Timestamp(long value) { }

	[CompilerGenerated]
	// RVA: 0x8E52314 Offset: 0x8E52314 VA: 0x8E52314
	private void set_NumBits(int value) { }

	// RVA: 0x8E5231C Offset: 0x8E5231C VA: 0x8E5231C
	public void .ctor(string text, byte[] rawBytes, ResultPoint[] resultPoints, BarcodeFormat format) { }

	// RVA: 0x8E524E0 Offset: 0x8E524E0 VA: 0x8E524E0
	public void .ctor(string text, byte[] rawBytes, int numBits, ResultPoint[] resultPoints, BarcodeFormat format) { }

	// RVA: 0x8E523F0 Offset: 0x8E523F0 VA: 0x8E523F0
	public void .ctor(string text, byte[] rawBytes, int numBits, ResultPoint[] resultPoints, BarcodeFormat format, long timestamp) { }

	// RVA: 0x8E4D218 Offset: 0x8E4D218 VA: 0x8E4D218
	public void putMetadata(ResultMetadataType type, object value) { }

	// RVA: 0x8E525A0 Offset: 0x8E525A0 VA: 0x8E525A0
	public void putAllMetadata(IDictionary<ResultMetadataType, object> metadata) { }

	// RVA: 0x8E52970 Offset: 0x8E52970 VA: 0x8E52970
	public void addResultPoints(ResultPoint[] newPoints) { }

	// RVA: 0x8E52A40 Offset: 0x8E52A40 VA: 0x8E52A40 Slot: 3
	public override string ToString() { }
}
