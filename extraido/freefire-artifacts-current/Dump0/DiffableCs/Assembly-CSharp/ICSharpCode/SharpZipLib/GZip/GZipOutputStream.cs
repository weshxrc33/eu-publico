// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.GZip
public class GZipOutputStream : DeflaterOutputStream // TypeDefIndex: 1241
{

	// Fields
	protected Crc32 crc; // 0x60
	private GZipOutputStream.OutputState state_; // 0x68

	// Methods

	// RVA: 0x1DC3710 Offset: 0x1DC3710 VA: 0x1DC3710
	public void .ctor(Stream baseOutputStream) { }

	// RVA: 0x1DC3718 Offset: 0x1DC3718 VA: 0x1DC3718
	public void .ctor(Stream baseOutputStream, int size) { }

	// RVA: 0x1DC37DC Offset: 0x1DC37DC VA: 0x1DC37DC
	public void SetLevel(int level) { }

	// RVA: 0x1DC3854 Offset: 0x1DC3854 VA: 0x1DC3854
	public int GetLevel() { }

	// RVA: 0x1DC3870 Offset: 0x1DC3870 VA: 0x1DC3870 Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x1DC3A08 Offset: 0x1DC3A08 VA: 0x1DC3A08 Slot: 14
	public override void Close() { }

	// RVA: 0x1DC3B84 Offset: 0x1DC3B84 VA: 0x1DC3B84 Slot: 34
	public override void Finish() { }

	// RVA: 0x1DC3934 Offset: 0x1DC3934 VA: 0x1DC3934
	private void WriteHeader() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OutputState // TypeDefIndex: 1240
{

	// Fields
	public int value__; // 0x0
	public const GZipOutputStream.OutputState Header = 0;
	public const GZipOutputStream.OutputState Footer = 1;
	public const GZipOutputStream.OutputState Finished = 2;
	public const GZipOutputStream.OutputState Closed = 3;
}
