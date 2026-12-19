// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Encryption
public sealed class PkzipClassicManaged : PkzipClassic // TypeDefIndex: 1246
{

	// Fields
	private byte[] key_; // 0x48

	// Properties
	public override int BlockSize { get; set; }
	public override KeySizes[] LegalKeySizes { get; }
	public override KeySizes[] LegalBlockSizes { get; }
	public override byte[] Key { get; set; }

	// Methods

	// RVA: 0x1DC4A64 Offset: 0x1DC4A64 VA: 0x1DC4A64 Slot: 6
	public override int get_BlockSize() { }

	// RVA: 0x1DC4A6C Offset: 0x1DC4A6C VA: 0x1DC4A6C Slot: 7
	public override void set_BlockSize(int value) { }

	// RVA: 0x1DC4ACC Offset: 0x1DC4ACC VA: 0x1DC4ACC Slot: 15
	public override KeySizes[] get_LegalKeySizes() { }

	// RVA: 0x1DC4B80 Offset: 0x1DC4B80 VA: 0x1DC4B80 Slot: 27
	public override void GenerateIV() { }

	// RVA: 0x1DC4B84 Offset: 0x1DC4B84 VA: 0x1DC4B84 Slot: 14
	public override KeySizes[] get_LegalBlockSizes() { }

	// RVA: 0x1DC4C38 Offset: 0x1DC4C38 VA: 0x1DC4C38 Slot: 12
	public override byte[] get_Key() { }

	// RVA: 0x1DC4CD8 Offset: 0x1DC4CD8 VA: 0x1DC4CD8 Slot: 13
	public override void set_Key(byte[] value) { }

	// RVA: 0x1DC4E34 Offset: 0x1DC4E34 VA: 0x1DC4E34 Slot: 26
	public override void GenerateKey() { }

	// RVA: 0x1DC4EE8 Offset: 0x1DC4EE8 VA: 0x1DC4EE8 Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x1DC4F88 Offset: 0x1DC4F88 VA: 0x1DC4F88 Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x1DC5028 Offset: 0x1DC5028 VA: 0x1DC5028
	public void .ctor() { }
}
