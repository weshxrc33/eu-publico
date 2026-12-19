// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip
public class ZipEntry : ICloneable // TypeDefIndex: 1208
{

	// Fields
	private ZipEntry.Known known; // 0x10
	private int externalFileAttributes; // 0x14
	private ushort versionMadeBy; // 0x18
	private string name; // 0x20
	private ulong size; // 0x28
	private ulong compressedSize; // 0x30
	private ushort versionToExtract; // 0x38
	private uint crc; // 0x3C
	private uint dosTime; // 0x40
	private CompressionMethod method; // 0x44
	private byte[] extra; // 0x48
	private string comment; // 0x50
	private int flags; // 0x58
	private long zipFileIndex; // 0x60
	private long offset; // 0x68
	private bool forceZip64_; // 0x70
	private byte cryptoCheckValue_; // 0x71
	private int _aesVer; // 0x74
	private int _aesEncryptionStrength; // 0x78

	// Properties
	public bool HasCrc { get; }
	public bool IsCrypted { get; set; }
	public bool IsUnicodeText { get; set; }
	internal byte CryptoCheckValue { get; set; }
	public int Flags { get; set; }
	public long ZipFileIndex { get; set; }
	public long Offset { get; set; }
	public int ExternalFileAttributes { get; set; }
	public int VersionMadeBy { get; }
	public bool IsDOSEntry { get; }
	public int HostSystem { get; set; }
	public int Version { get; }
	public bool CanDecompress { get; }
	public bool LocalHeaderRequiresZip64 { get; }
	public bool CentralHeaderRequiresZip64 { get; }
	public long DosTime { get; set; }
	public DateTime DateTime { get; set; }
	public string Name { get; }
	public long Size { get; set; }
	public long CompressedSize { get; set; }
	public long Crc { get; set; }
	public CompressionMethod CompressionMethod { get; set; }
	internal CompressionMethod CompressionMethodForHeader { get; }
	public byte[] ExtraData { get; set; }
	public int AESKeySize { get; set; }
	internal byte AESEncryptionStrength { get; }
	internal int AESSaltLen { get; }
	internal int AESOverheadSize { get; }
	public string Comment { get; set; }
	public bool IsDirectory { get; }
	public bool IsFile { get; }

	// Methods

	// RVA: 0x1BDFBC4 Offset: 0x1BDFBC4 VA: 0x1BDFBC4
	public void .ctor(string name) { }

	// RVA: 0x1BDFDA4 Offset: 0x1BDFDA4 VA: 0x1BDFDA4
	internal void .ctor(string name, int versionRequiredToExtract) { }

	// RVA: 0x1BDFBD4 Offset: 0x1BDFBD4 VA: 0x1BDFBD4
	internal void .ctor(string name, int versionRequiredToExtract, int madeByInfo, CompressionMethod method) { }

	[Obsolete("Use Clone instead")]
	// RVA: 0x1BDFF00 Offset: 0x1BDFF00 VA: 0x1BDFF00
	public void .ctor(ZipEntry entry) { }

	// RVA: 0x1BE0088 Offset: 0x1BE0088 VA: 0x1BE0088
	public bool get_HasCrc() { }

	// RVA: 0x1BE0094 Offset: 0x1BE0094 VA: 0x1BE0094
	public bool get_IsCrypted() { }

	// RVA: 0x1BE00A0 Offset: 0x1BE00A0 VA: 0x1BE00A0
	public void set_IsCrypted(bool value) { }

	// RVA: 0x1BE00B4 Offset: 0x1BE00B4 VA: 0x1BE00B4
	public bool get_IsUnicodeText() { }

	// RVA: 0x1BE00C0 Offset: 0x1BE00C0 VA: 0x1BE00C0
	public void set_IsUnicodeText(bool value) { }

	// RVA: 0x1BE00E0 Offset: 0x1BE00E0 VA: 0x1BE00E0
	internal byte get_CryptoCheckValue() { }

	// RVA: 0x1BE00E8 Offset: 0x1BE00E8 VA: 0x1BE00E8
	internal void set_CryptoCheckValue(byte value) { }

	// RVA: 0x1BE00F0 Offset: 0x1BE00F0 VA: 0x1BE00F0
	public int get_Flags() { }

	// RVA: 0x1BE00F8 Offset: 0x1BE00F8 VA: 0x1BE00F8
	public void set_Flags(int value) { }

	// RVA: 0x1BE0100 Offset: 0x1BE0100 VA: 0x1BE0100
	public long get_ZipFileIndex() { }

	// RVA: 0x1BE0108 Offset: 0x1BE0108 VA: 0x1BE0108
	public void set_ZipFileIndex(long value) { }

	// RVA: 0x1BE0110 Offset: 0x1BE0110 VA: 0x1BE0110
	public long get_Offset() { }

	// RVA: 0x1BE0118 Offset: 0x1BE0118 VA: 0x1BE0118
	public void set_Offset(long value) { }

	// RVA: 0x1BE0120 Offset: 0x1BE0120 VA: 0x1BE0120
	public int get_ExternalFileAttributes() { }

	// RVA: 0x1BE0138 Offset: 0x1BE0138 VA: 0x1BE0138
	public void set_ExternalFileAttributes(int value) { }

	// RVA: 0x1BE014C Offset: 0x1BE014C VA: 0x1BE014C
	public int get_VersionMadeBy() { }

	// RVA: 0x1BE0154 Offset: 0x1BE0154 VA: 0x1BE0154
	public bool get_IsDOSEntry() { }

	// RVA: 0x1BE0178 Offset: 0x1BE0178 VA: 0x1BE0178
	private bool HasDosAttributes(int attributes) { }

	// RVA: 0x1BE0170 Offset: 0x1BE0170 VA: 0x1BE0170
	public int get_HostSystem() { }

	// RVA: 0x1BE01B8 Offset: 0x1BE01B8 VA: 0x1BE01B8
	public void set_HostSystem(int value) { }

	// RVA: 0x1BE01C0 Offset: 0x1BE01C0 VA: 0x1BE01C0
	public int get_Version() { }

	// RVA: 0x1BE0530 Offset: 0x1BE0530 VA: 0x1BE0530
	public bool get_CanDecompress() { }

	// RVA: 0x1BE05D4 Offset: 0x1BE05D4 VA: 0x1BE05D4
	public void ForceZip64() { }

	// RVA: 0x1BE05E0 Offset: 0x1BE05E0 VA: 0x1BE05E0
	public bool IsZip64Forced() { }

	// RVA: 0x1BE05E8 Offset: 0x1BE05E8 VA: 0x1BE05E8
	public bool get_LocalHeaderRequiresZip64() { }

	// RVA: 0x1BE03F8 Offset: 0x1BE03F8 VA: 0x1BE03F8
	public bool get_CentralHeaderRequiresZip64() { }

	// RVA: 0x1BE063C Offset: 0x1BE063C VA: 0x1BE063C
	public long get_DosTime() { }

	// RVA: 0x1BE0654 Offset: 0x1BE0654 VA: 0x1BE0654
	public void set_DosTime(long value) { }

	// RVA: 0x1BE0668 Offset: 0x1BE0668 VA: 0x1BE0668
	public DateTime get_DateTime() { }

	// RVA: 0x1BDFDB0 Offset: 0x1BDFDB0 VA: 0x1BDFDB0
	public void set_DateTime(DateTime value) { }

	// RVA: 0x1BE07D4 Offset: 0x1BE07D4 VA: 0x1BE07D4
	public string get_Name() { }

	// RVA: 0x1BE07DC Offset: 0x1BE07DC VA: 0x1BE07DC
	public long get_Size() { }

	// RVA: 0x1BE07F4 Offset: 0x1BE07F4 VA: 0x1BE07F4
	public void set_Size(long value) { }

	// RVA: 0x1BE0808 Offset: 0x1BE0808 VA: 0x1BE0808
	public long get_CompressedSize() { }

	// RVA: 0x1BE0820 Offset: 0x1BE0820 VA: 0x1BE0820
	public void set_CompressedSize(long value) { }

	// RVA: 0x1BE0834 Offset: 0x1BE0834 VA: 0x1BE0834
	public long get_Crc() { }

	// RVA: 0x1BE084C Offset: 0x1BE084C VA: 0x1BE084C
	public void set_Crc(long value) { }

	// RVA: 0x1BE0860 Offset: 0x1BE0860 VA: 0x1BE0860
	public CompressionMethod get_CompressionMethod() { }

	// RVA: 0x1BE0868 Offset: 0x1BE0868 VA: 0x1BE0868
	public void set_CompressionMethod(CompressionMethod value) { }

	// RVA: 0x1BE08D8 Offset: 0x1BE08D8 VA: 0x1BE08D8
	internal CompressionMethod get_CompressionMethodForHeader() { }

	// RVA: 0x1BE0914 Offset: 0x1BE0914 VA: 0x1BE0914
	public byte[] get_ExtraData() { }

	// RVA: 0x1BE091C Offset: 0x1BE091C VA: 0x1BE091C
	public void set_ExtraData(byte[] value) { }

	// RVA: 0x1BE0370 Offset: 0x1BE0370 VA: 0x1BE0370
	public int get_AESKeySize() { }

	// RVA: 0x1BE0A10 Offset: 0x1BE0A10 VA: 0x1BE0A10
	public void set_AESKeySize(int value) { }

	// RVA: 0x1BE0ACC Offset: 0x1BE0ACC VA: 0x1BE0ACC
	internal byte get_AESEncryptionStrength() { }

	// RVA: 0x1BE0AD4 Offset: 0x1BE0AD4 VA: 0x1BE0AD4
	internal int get_AESSaltLen() { }

	// RVA: 0x1BE0AF8 Offset: 0x1BE0AF8 VA: 0x1BE0AF8
	internal int get_AESOverheadSize() { }

	// RVA: 0x1BE0B20 Offset: 0x1BE0B20 VA: 0x1BE0B20
	internal void ProcessExtraData(bool localHeader) { }

	// RVA: 0x1BE0F18 Offset: 0x1BE0F18 VA: 0x1BE0F18
	private void ProcessAESExtraData(ZipExtraData extraData) { }

	// RVA: 0x1BE108C Offset: 0x1BE108C VA: 0x1BE108C
	public string get_Comment() { }

	// RVA: 0x1BE1094 Offset: 0x1BE1094 VA: 0x1BE1094
	public void set_Comment(string value) { }

	// RVA: 0x1BE0464 Offset: 0x1BE0464 VA: 0x1BE0464
	public bool get_IsDirectory() { }

	// RVA: 0x1BE1114 Offset: 0x1BE1114 VA: 0x1BE1114
	public bool get_IsFile() { }

	// RVA: 0x1BE05C4 Offset: 0x1BE05C4 VA: 0x1BE05C4
	public bool IsCompressionMethodSupported() { }

	// RVA: 0x1BE11E4 Offset: 0x1BE11E4 VA: 0x1BE11E4 Slot: 4
	public object Clone() { }

	// RVA: 0x1BE12E0 Offset: 0x1BE12E0 VA: 0x1BE12E0 Slot: 3
	public override string ToString() { }

	// RVA: 0x1BE08CC Offset: 0x1BE08CC VA: 0x1BE08CC
	public static bool IsCompressionMethodSupported(CompressionMethod method) { }

	// RVA: 0x1BE12E8 Offset: 0x1BE12E8 VA: 0x1BE12E8
	public static string CleanName(string name) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
private enum Known // TypeDefIndex: 1207
{

	// Fields
	public byte value__; // 0x0
	public const ZipEntry.Known None = 0;
	public const ZipEntry.Known Size = 1;
	public const ZipEntry.Known CompressedSize = 2;
	public const ZipEntry.Known Crc = 4;
	public const ZipEntry.Known Time = 8;
	public const ZipEntry.Known ExternalAttributes = 16;
}
