// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip
public sealed class ZipConstants // TypeDefIndex: 1205
{

	// Fields
	public const int VersionMadeBy = 51;
	[Obsolete("Use VersionMadeBy instead")]
	public const int VERSION_MADE_BY = 51;
	public const int VersionStrongEncryption = 50;
	[Obsolete("Use VersionStrongEncryption instead")]
	public const int VERSION_STRONG_ENCRYPTION = 50;
	public const int VERSION_AES = 51;
	public const int VersionZip64 = 45;
	public const int LocalHeaderBaseSize = 30;
	[Obsolete("Use LocalHeaderBaseSize instead")]
	public const int LOCHDR = 30;
	public const int Zip64DataDescriptorSize = 24;
	public const int DataDescriptorSize = 16;
	[Obsolete("Use DataDescriptorSize instead")]
	public const int EXTHDR = 16;
	public const int CentralHeaderBaseSize = 46;
	[Obsolete("Use CentralHeaderBaseSize instead")]
	public const int CENHDR = 46;
	public const int EndOfCentralRecordBaseSize = 22;
	[Obsolete("Use EndOfCentralRecordBaseSize instead")]
	public const int ENDHDR = 22;
	public const int CryptoHeaderSize = 12;
	[Obsolete("Use CryptoHeaderSize instead")]
	public const int CRYPTO_HEADER_SIZE = 12;
	public const int LocalHeaderSignature = 67324752;
	[Obsolete("Use LocalHeaderSignature instead")]
	public const int LOCSIG = 67324752;
	public const int SpanningSignature = 134695760;
	[Obsolete("Use SpanningSignature instead")]
	public const int SPANNINGSIG = 134695760;
	public const int SpanningTempSignature = 139479856;
	[Obsolete("Use SpanningTempSignature instead")]
	public const int SPANTEMPSIG = 139479856;
	public const int DataDescriptorSignature = 134695760;
	[Obsolete("Use DataDescriptorSignature instead")]
	public const int EXTSIG = 134695760;
	[Obsolete("Use CentralHeaderSignature instead")]
	public const int CENSIG = 33639248;
	public const int CentralHeaderSignature = 33639248;
	public const int Zip64CentralFileHeaderSignature = 101075792;
	[Obsolete("Use Zip64CentralFileHeaderSignature instead")]
	public const int CENSIG64 = 101075792;
	public const int Zip64CentralDirLocatorSignature = 117853008;
	public const int ArchiveExtraDataSignature = 117853008;
	public const int CentralHeaderDigitalSignature = 84233040;
	[Obsolete("Use CentralHeaderDigitalSignaure instead")]
	public const int CENDIGITALSIG = 84233040;
	public const int EndOfCentralDirectorySignature = 101010256;
	[Obsolete("Use EndOfCentralDirectorySignature instead")]
	public const int ENDSIG = 101010256;
	private static int defaultCodePage; // 0x0

	// Properties
	public static int DefaultCodePage { get; set; }

	// Methods

	// RVA: 0x1BDF464 Offset: 0x1BDF464 VA: 0x1BDF464
	public static int get_DefaultCodePage() { }

	// RVA: 0x1BDF4E0 Offset: 0x1BDF4E0 VA: 0x1BDF4E0
	public static void set_DefaultCodePage(int value) { }

	// RVA: 0x1BDF56C Offset: 0x1BDF56C VA: 0x1BDF56C
	public static string ConvertToString(byte[] data, int count) { }

	// RVA: 0x1BDF618 Offset: 0x1BDF618 VA: 0x1BDF618
	public static string ConvertToString(byte[] data) { }

	// RVA: 0x1BDF724 Offset: 0x1BDF724 VA: 0x1BDF724
	public static string ConvertToStringExt(int flags, byte[] data, int count) { }

	// RVA: 0x1BDF844 Offset: 0x1BDF844 VA: 0x1BDF844
	public static string ConvertToStringExt(int flags, byte[] data) { }

	// RVA: 0x1BDF970 Offset: 0x1BDF970 VA: 0x1BDF970
	public static byte[] ConvertToArray(string str) { }

	// RVA: 0x1BDFA00 Offset: 0x1BDFA00 VA: 0x1BDFA00
	public static byte[] ConvertToArray(int flags, string str) { }

	// RVA: 0x1BDFB10 Offset: 0x1BDFB10 VA: 0x1BDFB10
	private void .ctor() { }

	// RVA: 0x1BDFB18 Offset: 0x1BDFB18 VA: 0x1BDFB18
	private static void .cctor() { }
}
