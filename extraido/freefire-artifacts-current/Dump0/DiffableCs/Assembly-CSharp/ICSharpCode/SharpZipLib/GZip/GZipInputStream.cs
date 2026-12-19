// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.GZip
public class GZipInputStream : InflaterInputStream // TypeDefIndex: 1239
{

	// Fields
	protected Crc32 crc; // 0x58
	private bool readGZIPHeader; // 0x60

	// Methods

	// RVA: 0x1DC2994 Offset: 0x1DC2994 VA: 0x1DC2994
	public void .ctor(Stream baseInputStream) { }

	// RVA: 0x1DC2A10 Offset: 0x1DC2A10 VA: 0x1DC2A10
	public void .ctor(Stream baseInputStream, int size) { }

	// RVA: 0x1DC2A98 Offset: 0x1DC2A98 VA: 0x1DC2A98
	public void Reset(Stream baseInputStream) { }

	// RVA: 0x1DC2AA4 Offset: 0x1DC2AA4 VA: 0x1DC2AA4 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x1DC3564 Offset: 0x1DC3564 VA: 0x1DC3564 Slot: 35
	public override int OptimizeRead(byte[] buffer, int offset, int count) { }

	// RVA: 0x1DC2B64 Offset: 0x1DC2B64 VA: 0x1DC2B64
	private bool ReadHeader() { }

	// RVA: 0x1DC32B8 Offset: 0x1DC32B8 VA: 0x1DC32B8
	private void ReadFooter() { }
}
