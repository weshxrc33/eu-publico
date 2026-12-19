// Dll : mscorlib.dll
// Namespace: System.Text
[ComVisible(true)]
[Serializable]
public abstract class Encoding : ICloneable // TypeDefIndex: 40446
{

	// Fields
	private static Encoding defaultEncoding; // 0x0
	private static Encoding unicodeEncoding; // 0x8
	private static Encoding bigEndianUnicode; // 0x10
	private static Encoding utf7Encoding; // 0x18
	private static Encoding utf8Encoding; // 0x20
	private static Encoding utf32Encoding; // 0x28
	private static Encoding asciiEncoding; // 0x30
	private static Encoding latin1Encoding; // 0x38
	private static Dictionary<int, Encoding> encodings; // 0x40
	private const int MIMECONTF_MAILNEWS = 1;
	private const int MIMECONTF_BROWSER = 2;
	private const int MIMECONTF_SAVABLE_MAILNEWS = 256;
	private const int MIMECONTF_SAVABLE_BROWSER = 512;
	private const int CodePageDefault = 0;
	private const int CodePageNoOEM = 1;
	private const int CodePageNoMac = 2;
	private const int CodePageNoThread = 3;
	private const int CodePageNoSymbol = 42;
	private const int CodePageUnicode = 1200;
	private const int CodePageBigEndian = 1201;
	private const int CodePageWindows1252 = 1252;
	private const int CodePageMacGB2312 = 10008;
	private const int CodePageGB2312 = 20936;
	private const int CodePageMacKorean = 10003;
	private const int CodePageDLLKorean = 20949;
	private const int ISO2022JP = 50220;
	private const int ISO2022JPESC = 50221;
	private const int ISO2022JPSISO = 50222;
	private const int ISOKorean = 50225;
	private const int ISOSimplifiedCN = 50227;
	private const int EUCJP = 51932;
	private const int ChineseHZ = 52936;
	private const int DuplicateEUCCN = 51936;
	private const int EUCCN = 936;
	private const int EUCKR = 51949;
	internal const int CodePageASCII = 20127;
	internal const int ISO_8859_1 = 28591;
	private const int ISCIIAssemese = 57006;
	private const int ISCIIBengali = 57003;
	private const int ISCIIDevanagari = 57002;
	private const int ISCIIGujarathi = 57010;
	private const int ISCIIKannada = 57008;
	private const int ISCIIMalayalam = 57009;
	private const int ISCIIOriya = 57007;
	private const int ISCIIPanjabi = 57011;
	private const int ISCIITamil = 57004;
	private const int ISCIITelugu = 57005;
	private const int GB18030 = 54936;
	private const int ISO_8859_8I = 38598;
	private const int ISO_8859_8_Visual = 28598;
	private const int ENC50229 = 50229;
	private const int CodePageUTF7 = 65000;
	private const int CodePageUTF8 = 65001;
	private const int CodePageUTF32 = 12000;
	private const int CodePageUTF32BE = 12001;
	internal int m_codePage; // 0x10
	internal CodePageDataItem dataItem; // 0x18
	internal bool m_deserializedFromEverett; // 0x20
	[OptionalField(VersionAdded = 2)]
	private bool m_isReadOnly; // 0x21
	[OptionalField(VersionAdded = 2)]
	internal EncoderFallback encoderFallback; // 0x28
	[OptionalField(VersionAdded = 2)]
	internal DecoderFallback decoderFallback; // 0x30
	private static object s_InternalSyncObject; // 0x48

	// Properties
	private static object InternalSyncObject { get; }
	public virtual ReadOnlySpan<byte> Preamble { get; }
	public virtual string EncodingName { get; }
	public virtual string WebName { get; }
	[ComVisible(false)]
	public EncoderFallback EncoderFallback { get; set; }
	[ComVisible(false)]
	public DecoderFallback DecoderFallback { get; set; }
	[ComVisible(false)]
	public bool IsReadOnly { get; }
	public static Encoding ASCII { get; }
	private static Encoding Latin1 { get; }
	public virtual int CodePage { get; }
	public static Encoding Default { get; }
	public static Encoding Unicode { get; }
	public static Encoding BigEndianUnicode { get; }
	public static Encoding UTF7 { get; }
	public static Encoding UTF8 { get; }
	public static Encoding UTF32 { get; }

	// Methods

	// RVA: 0x89C33B8 Offset: 0x89C33B8 VA: 0x89C33B8
	protected void .ctor() { }

	// RVA: 0x89C33FC Offset: 0x89C33FC VA: 0x89C33FC
	protected void .ctor(int codePage) { }

	// RVA: 0x89C3490 Offset: 0x89C3490 VA: 0x89C3490 Slot: 5
	internal virtual void SetDefaultFallbacks() { }

	// RVA: 0x89C353C Offset: 0x89C353C VA: 0x89C353C
	internal void OnDeserializing() { }

	// RVA: 0x89C357C Offset: 0x89C357C VA: 0x89C357C
	internal void OnDeserialized() { }

	[OnDeserializing]
	// RVA: 0x89C35EC Offset: 0x89C35EC VA: 0x89C35EC
	private void OnDeserializing(StreamingContext ctx) { }

	[OnDeserialized]
	// RVA: 0x89C362C Offset: 0x89C362C VA: 0x89C362C
	private void OnDeserialized(StreamingContext ctx) { }

	[OnSerializing]
	// RVA: 0x89C369C Offset: 0x89C369C VA: 0x89C369C
	private void OnSerializing(StreamingContext ctx) { }

	// RVA: 0x89C36A8 Offset: 0x89C36A8 VA: 0x89C36A8
	internal void DeserializeEncoding(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89C3B0C Offset: 0x89C3B0C VA: 0x89C3B0C
	internal void SerializeEncoding(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89C3CB8 Offset: 0x89C3CB8 VA: 0x89C3CB8
	private static object get_InternalSyncObject() { }

	// RVA: 0x89C3D70 Offset: 0x89C3D70 VA: 0x89C3D70
	public static Encoding GetEncoding(int codepage) { }

	// RVA: 0x89C52AC Offset: 0x89C52AC VA: 0x89C52AC
	public static Encoding GetEncoding(int codepage, EncoderFallback encoderFallback, DecoderFallback decoderFallback) { }

	// RVA: 0x89C5584 Offset: 0x89C5584 VA: 0x89C5584
	public static Encoding GetEncoding(string name) { }

	// RVA: 0x89C564C Offset: 0x89C564C VA: 0x89C564C Slot: 6
	public virtual byte[] GetPreamble() { }

	// RVA: 0x89C56C8 Offset: 0x89C56C8 VA: 0x89C56C8 Slot: 7
	public virtual ReadOnlySpan<byte> get_Preamble() { }

	// RVA: 0x89C5730 Offset: 0x89C5730 VA: 0x89C5730
	private void GetDataItem() { }

	// RVA: 0x89C5878 Offset: 0x89C5878 VA: 0x89C5878 Slot: 8
	public virtual string get_EncodingName() { }

	// RVA: 0x89C5884 Offset: 0x89C5884 VA: 0x89C5884 Slot: 9
	public virtual string get_WebName() { }

	// RVA: 0x89C58C0 Offset: 0x89C58C0 VA: 0x89C58C0
	public EncoderFallback get_EncoderFallback() { }

	// RVA: 0x89C53FC Offset: 0x89C53FC VA: 0x89C53FC
	public void set_EncoderFallback(EncoderFallback value) { }

	// RVA: 0x89C58C8 Offset: 0x89C58C8 VA: 0x89C58C8
	public DecoderFallback get_DecoderFallback() { }

	// RVA: 0x89C54C0 Offset: 0x89C54C0 VA: 0x89C54C0
	public void set_DecoderFallback(DecoderFallback value) { }

	[ComVisible(false)]
	// RVA: 0x89C58D0 Offset: 0x89C58D0 VA: 0x89C58D0 Slot: 10
	public virtual object Clone() { }

	// RVA: 0x89C5960 Offset: 0x89C5960 VA: 0x89C5960
	public bool get_IsReadOnly() { }

	// RVA: 0x89C4A60 Offset: 0x89C4A60 VA: 0x89C4A60
	public static Encoding get_ASCII() { }

	// RVA: 0x89C4B08 Offset: 0x89C4B08 VA: 0x89C4B08
	private static Encoding get_Latin1() { }

	// RVA: 0x89C5968 Offset: 0x89C5968 VA: 0x89C5968 Slot: 11
	public virtual int GetByteCount(char[] chars) { }

	// RVA: 0x89C5A24 Offset: 0x89C5A24 VA: 0x89C5A24 Slot: 12
	public virtual int GetByteCount(string s) { }

	//  Slot: 13
	public abstract int GetByteCount(char[] chars, int index, int count);

	[ComVisible(false)]
	[CLSCompliant(false)]
	// RVA: 0x89C5AD4 Offset: 0x89C5AD4 VA: 0x89C5AD4 Slot: 14
	public virtual int GetByteCount(char* chars, int count) { }

	// RVA: 0x89C5CB4 Offset: 0x89C5CB4 VA: 0x89C5CB4 Slot: 15
	internal virtual int GetByteCount(char* chars, int count, EncoderNLS encoder) { }

	// RVA: 0x89C5D00 Offset: 0x89C5D00 VA: 0x89C5D00 Slot: 16
	public virtual byte[] GetBytes(char[] chars) { }

	// RVA: 0x89C5DBC Offset: 0x89C5DBC VA: 0x89C5DBC Slot: 17
	public virtual byte[] GetBytes(char[] chars, int index, int count) { }

	//  Slot: 18
	public abstract int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex);

	// RVA: 0x89C5E88 Offset: 0x89C5E88 VA: 0x89C5E88 Slot: 19
	public virtual byte[] GetBytes(string s) { }

	// RVA: 0x89C5FA4 Offset: 0x89C5FA4 VA: 0x89C5FA4 Slot: 20
	public virtual int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x89C6068 Offset: 0x89C6068 VA: 0x89C6068 Slot: 21
	internal virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	[ComVisible(false)]
	[CLSCompliant(false)]
	// RVA: 0x89C60CC Offset: 0x89C60CC VA: 0x89C60CC Slot: 22
	public virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	//  Slot: 23
	public abstract int GetCharCount(byte[] bytes, int index, int count);

	[ComVisible(false)]
	[CLSCompliant(false)]
	// RVA: 0x89C6354 Offset: 0x89C6354 VA: 0x89C6354 Slot: 24
	public virtual int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x89C64E8 Offset: 0x89C64E8 VA: 0x89C64E8 Slot: 25
	internal virtual int GetCharCount(byte* bytes, int count, DecoderNLS decoder) { }

	// RVA: 0x89C6534 Offset: 0x89C6534 VA: 0x89C6534 Slot: 26
	public virtual char[] GetChars(byte[] bytes, int index, int count) { }

	//  Slot: 27
	public abstract int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex);

	[ComVisible(false)]
	[CLSCompliant(false)]
	// RVA: 0x89C6600 Offset: 0x89C6600 VA: 0x89C6600 Slot: 28
	public virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	// RVA: 0x89C6884 Offset: 0x89C6884 VA: 0x89C6884 Slot: 29
	internal virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder) { }

	[CLSCompliant(false)]
	[ComVisible(false)]
	// RVA: 0x89C68E8 Offset: 0x89C68E8 VA: 0x89C68E8
	public string GetString(byte* bytes, int byteCount) { }

	// RVA: 0x89C69E4 Offset: 0x89C69E4 VA: 0x89C69E4 Slot: 30
	public virtual int GetChars(ReadOnlySpan<byte> bytes, Span<char> chars) { }

	// RVA: 0x89C6B38 Offset: 0x89C6B38 VA: 0x89C6B38
	public string GetString(ReadOnlySpan<byte> bytes) { }

	// RVA: 0x89C6BF0 Offset: 0x89C6BF0 VA: 0x89C6BF0 Slot: 31
	public virtual int get_CodePage() { }

	// RVA: 0x89C6BF8 Offset: 0x89C6BF8 VA: 0x89C6BF8 Slot: 32
	public virtual Decoder GetDecoder() { }

	// RVA: 0x89C6CB4 Offset: 0x89C6CB4 VA: 0x89C6CB4
	private static Encoding CreateDefaultEncoding() { }

	// RVA: 0x89C6F00 Offset: 0x89C6F00 VA: 0x89C6F00
	internal void setReadOnly(bool value = true) { }

	// RVA: 0x89C46BC Offset: 0x89C46BC VA: 0x89C46BC
	public static Encoding get_Default() { }

	// RVA: 0x89C6F08 Offset: 0x89C6F08 VA: 0x89C6F08 Slot: 33
	public virtual Encoder GetEncoder() { }

	//  Slot: 34
	public abstract int GetMaxByteCount(int charCount);

	//  Slot: 35
	public abstract int GetMaxCharCount(int byteCount);

	// RVA: 0x89C6FC4 Offset: 0x89C6FC4 VA: 0x89C6FC4 Slot: 36
	public virtual string GetString(byte[] bytes) { }

	// RVA: 0x89C7080 Offset: 0x89C7080 VA: 0x89C7080 Slot: 37
	public virtual string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x89C47A8 Offset: 0x89C47A8 VA: 0x89C47A8
	public static Encoding get_Unicode() { }

	// RVA: 0x89C4858 Offset: 0x89C4858 VA: 0x89C4858
	public static Encoding get_BigEndianUnicode() { }

	// RVA: 0x89C4908 Offset: 0x89C4908 VA: 0x89C4908
	public static Encoding get_UTF7() { }

	// RVA: 0x89C324C Offset: 0x89C324C VA: 0x89C324C
	public static Encoding get_UTF8() { }

	// RVA: 0x89C49B0 Offset: 0x89C49B0 VA: 0x89C49B0
	public static Encoding get_UTF32() { }

	// RVA: 0x89C70E4 Offset: 0x89C70E4 VA: 0x89C70E4 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x89C71DC Offset: 0x89C71DC VA: 0x89C71DC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x89C7254 Offset: 0x89C7254 VA: 0x89C7254 Slot: 38
	internal virtual char[] GetBestFitUnicodeToBytesData() { }

	// RVA: 0x89C72D0 Offset: 0x89C72D0 VA: 0x89C72D0 Slot: 39
	internal virtual char[] GetBestFitBytesToUnicodeData() { }

	// RVA: 0x89C734C Offset: 0x89C734C VA: 0x89C734C
	internal void ThrowBytesOverflow() { }

	// RVA: 0x89C7454 Offset: 0x89C7454 VA: 0x89C7454
	internal void ThrowBytesOverflow(EncoderNLS encoder, bool nothingEncoded) { }

	// RVA: 0x89C74BC Offset: 0x89C74BC VA: 0x89C74BC
	internal void ThrowCharsOverflow() { }

	// RVA: 0x89C75C4 Offset: 0x89C75C4 VA: 0x89C75C4
	internal void ThrowCharsOverflow(DecoderNLS decoder, bool nothingDecoded) { }

	// RVA: 0x89C762C Offset: 0x89C762C VA: 0x89C762C Slot: 40
	public virtual int GetBytes(ReadOnlySpan<char> chars, Span<byte> bytes) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
internal class DefaultEncoder : Encoder, ISerializable, IObjectReference // TypeDefIndex: 40442
{

	// Fields
	private Encoding m_encoding; // 0x20
	private bool m_hasInitializedEncoding; // 0x28
	internal char charLeftOver; // 0x2A

	// Methods

	// RVA: 0x89C6F84 Offset: 0x89C6F84 VA: 0x89C6F84
	public void .ctor(Encoding encoding) { }

	// RVA: 0x89C7780 Offset: 0x89C7780 VA: 0x89C7780
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89C7B28 Offset: 0x89C7B28 VA: 0x89C7B28 Slot: 10
	public object GetRealObject(StreamingContext context) { }

	// RVA: 0x89C7C0C Offset: 0x89C7C0C VA: 0x89C7C0C Slot: 9
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89C7CB8 Offset: 0x89C7CB8 VA: 0x89C7CB8 Slot: 5
	public override int GetByteCount(char[] chars, int index, int count, bool flush) { }

	// RVA: 0x89C7D14 Offset: 0x89C7D14 VA: 0x89C7D14 Slot: 6
	public override int GetByteCount(char* chars, int count, bool flush) { }

	// RVA: 0x89C7D68 Offset: 0x89C7D68 VA: 0x89C7D68 Slot: 7
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush) { }

	// RVA: 0x89C7DDC Offset: 0x89C7DDC VA: 0x89C7DDC Slot: 8
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
internal class DefaultDecoder : Decoder, ISerializable, IObjectReference // TypeDefIndex: 40443
{

	// Fields
	private Encoding m_encoding; // 0x20
	private bool m_hasInitializedEncoding; // 0x28

	// Methods

	// RVA: 0x89C6C74 Offset: 0x89C6C74 VA: 0x89C6C74
	public void .ctor(Encoding encoding) { }

	// RVA: 0x89C7E48 Offset: 0x89C7E48 VA: 0x89C7E48
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89C8164 Offset: 0x89C8164 VA: 0x89C8164 Slot: 14
	public object GetRealObject(StreamingContext context) { }

	// RVA: 0x89C81D4 Offset: 0x89C81D4 VA: 0x89C81D4 Slot: 13
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89C8280 Offset: 0x89C8280 VA: 0x89C8280 Slot: 5
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	// RVA: 0x89C82D4 Offset: 0x89C82D4 VA: 0x89C82D4 Slot: 6
	public override int GetCharCount(byte[] bytes, int index, int count, bool flush) { }

	// RVA: 0x89C8330 Offset: 0x89C8330 VA: 0x89C8330 Slot: 7
	public override int GetCharCount(byte* bytes, int count, bool flush) { }

	// RVA: 0x89C8384 Offset: 0x89C8384 VA: 0x89C8384 Slot: 8
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	// RVA: 0x89C83F0 Offset: 0x89C83F0 VA: 0x89C83F0 Slot: 9
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush) { }

	// RVA: 0x89C8464 Offset: 0x89C8464 VA: 0x89C8464 Slot: 10
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush) { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class EncodingCharBuffer // TypeDefIndex: 40444
{

	// Fields
	private char* chars; // 0x10
	private char* charStart; // 0x18
	private char* charEnd; // 0x20
	private int charCountResult; // 0x28
	private Encoding enc; // 0x30
	private DecoderNLS decoder; // 0x38
	private byte* byteStart; // 0x40
	private byte* byteEnd; // 0x48
	private byte* bytes; // 0x50
	private DecoderFallbackBuffer fallbackBuffer; // 0x58

	// Properties
	internal bool MoreData { get; }
	internal int BytesUsed { get; }
	internal int Count { get; }

	// Methods

	// RVA: 0x89C84D0 Offset: 0x89C84D0 VA: 0x89C84D0
	internal void .ctor(Encoding enc, DecoderNLS decoder, char* charStart, int charCount, byte* byteStart, int byteCount) { }

	// RVA: 0x89C85C4 Offset: 0x89C85C4 VA: 0x89C85C4
	internal bool AddChar(char ch, int numBytes) { }

	// RVA: 0x89C8638 Offset: 0x89C8638 VA: 0x89C8638
	internal bool AddChar(char ch) { }

	// RVA: 0x89C86AC Offset: 0x89C86AC VA: 0x89C86AC
	internal void AdjustBytes(int count) { }

	// RVA: 0x89C86BC Offset: 0x89C86BC VA: 0x89C86BC
	internal bool get_MoreData() { }

	// RVA: 0x89C86CC Offset: 0x89C86CC VA: 0x89C86CC
	internal byte GetNextByte() { }

	// RVA: 0x89C86F0 Offset: 0x89C86F0 VA: 0x89C86F0
	internal int get_BytesUsed() { }

	// RVA: 0x89C8700 Offset: 0x89C8700 VA: 0x89C8700
	internal bool Fallback(byte fallbackByte) { }

	// RVA: 0x89C877C Offset: 0x89C877C VA: 0x89C877C
	internal bool Fallback(byte[] byteBuffer) { }

	// RVA: 0x89C8898 Offset: 0x89C8898 VA: 0x89C8898
	internal int get_Count() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class EncodingByteBuffer // TypeDefIndex: 40445
{

	// Fields
	private byte* bytes; // 0x10
	private byte* byteStart; // 0x18
	private byte* byteEnd; // 0x20
	private char* chars; // 0x28
	private char* charStart; // 0x30
	private char* charEnd; // 0x38
	private int byteCountResult; // 0x40
	private Encoding enc; // 0x48
	private EncoderNLS encoder; // 0x50
	internal EncoderFallbackBuffer fallbackBuffer; // 0x58

	// Properties
	internal bool MoreData { get; }
	internal int CharsUsed { get; }
	internal int Count { get; }

	// Methods

	// RVA: 0x89C88A0 Offset: 0x89C88A0 VA: 0x89C88A0
	internal void .ctor(Encoding inEncoding, EncoderNLS inEncoder, byte* inByteStart, int inByteCount, char* inCharStart, int inCharCount) { }

	// RVA: 0x89C8B00 Offset: 0x89C8B00 VA: 0x89C8B00
	internal bool AddByte(byte b, int moreBytesExpected) { }

	// RVA: 0x89C8C6C Offset: 0x89C8C6C VA: 0x89C8C6C
	internal bool AddByte(byte b1) { }

	// RVA: 0x89C8C74 Offset: 0x89C8C74 VA: 0x89C8C74
	internal bool AddByte(byte b1, byte b2) { }

	// RVA: 0x89C8CB8 Offset: 0x89C8CB8 VA: 0x89C8CB8
	internal bool AddByte(byte b1, byte b2, int moreBytesExpected) { }

	// RVA: 0x89C8BD0 Offset: 0x89C8BD0 VA: 0x89C8BD0
	internal void MovePrevious(bool bThrow) { }

	// RVA: 0x89C8D0C Offset: 0x89C8D0C VA: 0x89C8D0C
	internal bool get_MoreData() { }

	// RVA: 0x89C8D74 Offset: 0x89C8D74 VA: 0x89C8D74
	internal char GetNextChar() { }

	// RVA: 0x89C8DDC Offset: 0x89C8DDC VA: 0x89C8DDC
	internal int get_CharsUsed() { }

	// RVA: 0x89C8DF0 Offset: 0x89C8DF0 VA: 0x89C8DF0
	internal int get_Count() { }
}
