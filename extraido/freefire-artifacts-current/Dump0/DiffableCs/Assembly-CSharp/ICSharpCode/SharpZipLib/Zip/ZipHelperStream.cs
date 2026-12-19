// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip
internal class ZipHelperStream : Stream // TypeDefIndex: 1219
{

	// Fields
	private bool isOwner_; // 0x28
	private Stream stream_; // 0x30

	// Properties
	public bool IsStreamOwner { get; set; }
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanTimeout { get; }
	public override long Length { get; }
	public override long Position { get; set; }
	public override bool CanWrite { get; }

	// Methods

	// RVA: 0x1CCD580 Offset: 0x1CCD580 VA: 0x1CCD580
	public void .ctor(string name) { }

	// RVA: 0x1CCA824 Offset: 0x1CCA824 VA: 0x1CCA824
	public void .ctor(Stream stream) { }

	// RVA: 0x1CCD638 Offset: 0x1CCD638 VA: 0x1CCD638
	public bool get_IsStreamOwner() { }

	// RVA: 0x1CCD640 Offset: 0x1CCD640 VA: 0x1CCD640
	public void set_IsStreamOwner(bool value) { }

	// RVA: 0x1CCD648 Offset: 0x1CCD648 VA: 0x1CCD648 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1CCD680 Offset: 0x1CCD680 VA: 0x1CCD680 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1CCD6B8 Offset: 0x1CCD6B8 VA: 0x1CCD6B8 Slot: 9
	public override bool get_CanTimeout() { }

	// RVA: 0x1CCD6F0 Offset: 0x1CCD6F0 VA: 0x1CCD6F0 Slot: 11
	public override long get_Length() { }

	// RVA: 0x1CCD728 Offset: 0x1CCD728 VA: 0x1CCD728 Slot: 12
	public override long get_Position() { }

	// RVA: 0x1CCD760 Offset: 0x1CCD760 VA: 0x1CCD760 Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x1CCD7A4 Offset: 0x1CCD7A4 VA: 0x1CCD7A4 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x1CCD7DC Offset: 0x1CCD7DC VA: 0x1CCD7DC Slot: 16
	public override void Flush() { }

	// RVA: 0x1CCD818 Offset: 0x1CCD818 VA: 0x1CCD818 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x1CCD86C Offset: 0x1CCD86C VA: 0x1CCD86C Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x1CCD8B0 Offset: 0x1CCD8B0 VA: 0x1CCD8B0 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x1CCD90C Offset: 0x1CCD90C VA: 0x1CCD90C Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x1CCD968 Offset: 0x1CCD968 VA: 0x1CCD968 Slot: 14
	public override void Close() { }

	// RVA: 0x1CCD9E0 Offset: 0x1CCD9E0 VA: 0x1CCD9E0
	private void WriteLocalHeader(ZipEntry entry, EntryPatchData patchData) { }

	// RVA: 0x1CCDFB4 Offset: 0x1CCDFB4 VA: 0x1CCDFB4
	public long LocateBlockWithSignature(int signature, long endLocation, int minimumBlockSize, int maximumVariableData) { }

	// RVA: 0x1CCE0C4 Offset: 0x1CCE0C4 VA: 0x1CCE0C4
	public void WriteZip64EndOfCentralDirectory(long noOfEntries, long sizeEntries, long centralDirOffset) { }

	// RVA: 0x1CCE2A4 Offset: 0x1CCE2A4 VA: 0x1CCE2A4
	public void WriteEndOfCentralDirectory(long noOfEntries, long sizeEntries, long startOfCentralDirectory, byte[] comment) { }

	// RVA: 0x1CCB830 Offset: 0x1CCB830 VA: 0x1CCB830
	public int ReadLEShort() { }

	// RVA: 0x1CCA89C Offset: 0x1CCA89C VA: 0x1CCA89C
	public int ReadLEInt() { }

	// RVA: 0x1CCB8DC Offset: 0x1CCB8DC VA: 0x1CCB8DC
	public long ReadLELong() { }

	// RVA: 0x1CCBDD0 Offset: 0x1CCBDD0 VA: 0x1CCBDD0
	public void WriteLEShort(int value) { }

	// RVA: 0x1CCE6A4 Offset: 0x1CCE6A4 VA: 0x1CCE6A4
	public void WriteLEUshort(ushort value) { }

	// RVA: 0x1CCAED0 Offset: 0x1CCAED0 VA: 0x1CCAED0
	public void WriteLEInt(int value) { }

	// RVA: 0x1CCE720 Offset: 0x1CCE720 VA: 0x1CCE720
	public void WriteLEUint(uint value) { }

	// RVA: 0x1CCBE48 Offset: 0x1CCBE48 VA: 0x1CCBE48
	public void WriteLELong(long value) { }

	// RVA: 0x1CCE7EC Offset: 0x1CCE7EC VA: 0x1CCE7EC
	public void WriteLEUlong(ulong value) { }

	// RVA: 0x1CCE818 Offset: 0x1CCE818 VA: 0x1CCE818
	public int WriteDataDescriptor(ZipEntry entry) { }

	// RVA: 0x1CCE968 Offset: 0x1CCE968 VA: 0x1CCE968
	public void ReadDataDescriptor(bool zip64, DescriptorData data) { }
}
