// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip
public class ZipOutputStream : DeflaterOutputStream // TypeDefIndex: 1220
{

	// Fields
	private ArrayList entries; // 0x60
	private Crc32 crc; // 0x68
	private ZipEntry curEntry; // 0x70
	private int defaultCompressionLevel; // 0x78
	private CompressionMethod curMethod; // 0x7C
	private long size; // 0x80
	private long offset; // 0x88
	private byte[] zipComment; // 0x90
	private bool patchEntryHeader; // 0x98
	private long crcPatchPos; // 0xA0
	private long sizePatchPos; // 0xA8
	private UseZip64 useZip64_; // 0xB0

	// Properties
	public bool IsFinished { get; }
	public UseZip64 UseZip64 { get; set; }

	// Methods

	// RVA: 0x1CCEACC Offset: 0x1CCEACC VA: 0x1CCEACC
	public void .ctor(Stream baseOutputStream) { }

	// RVA: 0x1CCEDE4 Offset: 0x1CCEDE4 VA: 0x1CCEDE4
	public void .ctor(Stream baseOutputStream, int bufferSize) { }

	// RVA: 0x1CCF168 Offset: 0x1CCF168 VA: 0x1CCF168
	public bool get_IsFinished() { }

	// RVA: 0x1CCF178 Offset: 0x1CCF178 VA: 0x1CCF178
	public void SetComment(string comment) { }

	// RVA: 0x1CCF268 Offset: 0x1CCF268 VA: 0x1CCF268
	public void SetLevel(int level) { }

	// RVA: 0x1CCF344 Offset: 0x1CCF344 VA: 0x1CCF344
	public int GetLevel() { }

	// RVA: 0x1CCF360 Offset: 0x1CCF360 VA: 0x1CCF360
	public UseZip64 get_UseZip64() { }

	// RVA: 0x1CCF368 Offset: 0x1CCF368 VA: 0x1CCF368
	public void set_UseZip64(UseZip64 value) { }

	// RVA: 0x1CCF370 Offset: 0x1CCF370 VA: 0x1CCF370
	private void WriteLeShort(int value) { }

	// RVA: 0x1CCF3E8 Offset: 0x1CCF3E8 VA: 0x1CCF3E8
	private void WriteLeInt(int value) { }

	// RVA: 0x1CCF4B4 Offset: 0x1CCF4B4 VA: 0x1CCF4B4
	private void WriteLeLong(long value) { }

	// RVA: 0x1CCF4E0 Offset: 0x1CCF4E0 VA: 0x1CCF4E0
	public void PutNextEntry(ZipEntry entry) { }

	// RVA: 0x1CD0024 Offset: 0x1CD0024 VA: 0x1CD0024
	public void CloseEntry() { }

	// RVA: 0x1CD0AC8 Offset: 0x1CD0AC8 VA: 0x1CD0AC8
	private void WriteEncryptionHeader(long crcValue) { }

	// RVA: 0x1CD07C8 Offset: 0x1CD07C8 VA: 0x1CD07C8
	private static void AddExtraDataAES(ZipEntry entry, ZipExtraData extraData) { }

	// RVA: 0x1CD0A0C Offset: 0x1CD0A0C VA: 0x1CD0A0C
	private void WriteAESHeader(ZipEntry entry) { }

	// RVA: 0x1CD1204 Offset: 0x1CD1204 VA: 0x1CD1204 Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x1CD14A8 Offset: 0x1CD14A8 VA: 0x1CD14A8
	private void CopyAndEncrypt(byte[] buffer, int offset, int count) { }

	// RVA: 0x1CD15A0 Offset: 0x1CD15A0 VA: 0x1CD15A0 Slot: 34
	public override void Finish() { }
}
