// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCSerializer // TypeDefIndex: 33458
{

	// Fields
	public static bool DebugUseOldWayToDeserializeUGCVersionControlData; // 0x0
	private const int ProtobufWireTypeVarint = 0;
	private const int ProtobufWireTypeFixed64 = 1;
	private const int ProtobufWireTypeLengthDelimited = 2;
	private const int ProtobufWireTypeStartGroup = 3;
	private const int ProtobufWireTypeEndGroup = 4;
	private const int ProtobufWireTypeFixed32 = 5;
	private const int MaxProtobufFieldNumber = -142573568;

	// Methods

	// RVA: -1 Offset: -1
	public static bool ToBytes<T>(T data, out byte[] dataBytes) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CA288 Offset: 0x79CA288 VA: 0x79CA288
	|-UGCSerializer.ToBytes<object>
	|
	|-RVA: 0x79CA644 Offset: 0x79CA644 VA: 0x79CA644
	|-UGCSerializer.ToBytes<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool FromBytes<T>(byte[] dataBytes, out T data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C65E0 Offset: 0x79C65E0 VA: 0x79C65E0
	|-UGCSerializer.FromBytes<object>
	|
	|-RVA: 0x79C6968 Offset: 0x79C6968 VA: 0x79C6968
	|-UGCSerializer.FromBytes<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool ToVersionControlProtoData<T>(T data, byte[] downloadDesc, out IOHPNPIDMEK vcData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CBC60 Offset: 0x79CBC60 VA: 0x79CBC60
	|-UGCSerializer.ToVersionControlProtoData<object>
	|
	|-RVA: 0x79CBCD4 Offset: 0x79CBCD4 VA: 0x79CBCD4
	|-UGCSerializer.ToVersionControlProtoData<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool ToVersionControlProtoData<T>(T data, byte[] downloadDesc, IOHPNPIDMEK versionControlTemplate, out IOHPNPIDMEK vcData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CBE90 Offset: 0x79CBE90 VA: 0x79CBE90
	|-UGCSerializer.ToVersionControlProtoData<object>
	|
	|-RVA: 0x79CC078 Offset: 0x79CC078 VA: 0x79CC078
	|-UGCSerializer.ToVersionControlProtoData<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x595F8F8 Offset: 0x595F8F8 VA: 0x595F8F8
	public static byte[] CompressGzip(byte[] inputBytes) { }

	// RVA: 0x595FC64 Offset: 0x595FC64 VA: 0x595FC64
	public static byte[] UnGZip(byte[] byteArray) { }

	// RVA: -1 Offset: -1
	public static bool ToProtoBufBytes<T>(T data, out byte[] dataBytes) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CB450 Offset: 0x79CB450 VA: 0x79CB450
	|-UGCSerializer.ToProtoBufBytes<object>
	|
	|-RVA: 0x79CB7D0 Offset: 0x79CB7D0 VA: 0x79CB7D0
	|-UGCSerializer.ToProtoBufBytes<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool FromProbufBytes<T>(byte[] dataBytes, out T data, bool logError = true, T cachedObject) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C74B0 Offset: 0x79C74B0 VA: 0x79C74B0
	|-UGCSerializer.FromProbufBytes<object>
	|
	|-RVA: 0x79C789C Offset: 0x79C789C VA: 0x79C789C
	|-UGCSerializer.FromProbufBytes<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool FromProtobufBytes<T>(byte[] dataBytes, int startIndex, int length, out T data, bool logError = true, T cachedObject) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C814C Offset: 0x79C814C VA: 0x79C814C
	|-UGCSerializer.FromProtobufBytes<object>
	|
	|-RVA: 0x79C855C Offset: 0x79C855C VA: 0x79C855C
	|-UGCSerializer.FromProtobufBytes<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool FromVersionControlProtobufFileContent<T>(string localPath, out T data, out int compatibleVersion, out int publicVersion, out byte[] downloadDesc, bool logError = true, T cachedObject) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C8A44 Offset: 0x79C8A44 VA: 0x79C8A44
	|-UGCSerializer.FromVersionControlProtobufFileContent<object>
	|
	|-RVA: 0x79C9244 Offset: 0x79C9244 VA: 0x79C9244
	|-UGCSerializer.FromVersionControlProtobufFileContent<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private static bool FromVersionControlProtobufFileContentOldWay<T>(string localPath, out T data, out int compatibleVersion, out int publicVersion, out byte[] downloadDesc, bool logError, T cachedObject) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C9C84 Offset: 0x79C9C84 VA: 0x79C9C84
	|-UGCSerializer.FromVersionControlProtobufFileContentOldWay<object>
	|
	|-RVA: 0x79C9ED8 Offset: 0x79C9ED8 VA: 0x79C9ED8
	|-UGCSerializer.FromVersionControlProtobufFileContentOldWay<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5960034 Offset: 0x5960034 VA: 0x5960034
	private static bool TryScanVersionControlFileFields(Stream stream, out UGCSerializer.VersionControlFileFieldInfo fieldInfo) { }

	// RVA: 0x59602E0 Offset: 0x59602E0 VA: 0x59602E0
	private static bool TryReadProtobufVarint(Stream stream, out ulong value) { }

	// RVA: 0x596056C Offset: 0x596056C VA: 0x596056C
	private static bool TryReadProtobufLength(Stream stream, out long length) { }

	// RVA: 0x596075C Offset: 0x596075C VA: 0x596075C
	private static bool TryReadProtobufBytes(Stream stream, long length, out byte[] bytes) { }

	// RVA: 0x5960668 Offset: 0x5960668 VA: 0x5960668
	private static bool TryAdvanceStream(Stream stream, long length) { }

	// RVA: 0x5960900 Offset: 0x5960900 VA: 0x5960900
	private static bool TrySkipProtobufField(Stream stream, int fieldNumber, int wireType) { }

	// RVA: -1 Offset: -1
	public static bool FromProtobufByteStream<T>(Stream stream, out T data, bool logError = true, PrefixStyle prefixStyle = 3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C7D4C Offset: 0x79C7D4C VA: 0x79C7D4C
	|-UGCSerializer.FromProtobufByteStream<object>
	|
	|-RVA: 0x79C7EC8 Offset: 0x79C7EC8 VA: 0x79C7EC8
	|-UGCSerializer.FromProtobufByteStream<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5960B0C Offset: 0x5960B0C VA: 0x5960B0C
	private static bool CheckStreamDataSufficiency(Stream stream, PrefixStyle prefixStyle, bool logError) { }

	// RVA: 0x5961538 Offset: 0x5961538 VA: 0x5961538
	private static bool TryReadBase128Length(Stream stream, out int length, out int bytesRead, bool logError) { }

	// RVA: 0x59619E4 Offset: 0x59619E4 VA: 0x59619E4
	private static int GetPrefixLength(PrefixStyle prefixStyle) { }

	// RVA: 0x5961A50 Offset: 0x5961A50 VA: 0x5961A50
	private static int ParsePrefixLength(byte[] prefixBytes, PrefixStyle prefixStyle) { }

	// RVA: -1 Offset: -1
	public static bool ToJson<T>(T data, out string dataString, bool prettyPrint = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CAADC Offset: 0x79CAADC VA: 0x79CAADC
	|-UGCSerializer.ToJson<object>
	|
	|-RVA: 0x79CACAC Offset: 0x79CACAC VA: 0x79CACAC
	|-UGCSerializer.ToJson<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool FromJson<T>(string dataString, out T data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C6D20 Offset: 0x79C6D20 VA: 0x79C6D20
	|-UGCSerializer.FromJson<object>
	|
	|-RVA: 0x79C6EB0 Offset: 0x79C6EB0 VA: 0x79C6EB0
	|-UGCSerializer.FromJson<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool ToJsonBytes<T>(T data, out byte[] dataBytes) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CAFA8 Offset: 0x79CAFA8 VA: 0x79CAFA8
	|-UGCSerializer.ToJsonBytes<object>
	|
	|-RVA: 0x79CB158 Offset: 0x79CB158 VA: 0x79CB158
	|-UGCSerializer.ToJsonBytes<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool FromJsonBytes<T>(byte[] dataBytes, out T data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C7138 Offset: 0x79C7138 VA: 0x79C7138
	|-UGCSerializer.FromJsonBytes<object>
	|
	|-RVA: 0x79C72C8 Offset: 0x79C72C8 VA: 0x79C72C8
	|-UGCSerializer.FromJsonBytes<__Il2CppFullySharedGenericType>
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct VersionControlFileFieldInfo // TypeDefIndex: 33456
{

	// Fields
	public int CompatibleVersion; // 0x0
	public int PublicVersion; // 0x4
	public bool IsGzip; // 0x8
	public byte[] DownloadDesc; // 0x10
	public bool HasContentData; // 0x18
	public long ContentDataOffset; // 0x20
	public long ContentDataLength; // 0x28
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class BoundedReadStream : Stream // TypeDefIndex: 33457
{

	// Fields
	private readonly Stream m_BaseStream; // 0x28
	private readonly long m_Start; // 0x30
	private readonly long m_Length; // 0x38
	private long m_Position; // 0x40
	private bool m_IsDisposed; // 0x48

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x5961CFC Offset: 0x5961CFC VA: 0x5961CFC
	public void .ctor(Stream baseStream, long start, long length) { }

	// RVA: 0x5961F98 Offset: 0x5961F98 VA: 0x5961F98 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x5962028 Offset: 0x5962028 VA: 0x5962028 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x59620B8 Offset: 0x59620B8 VA: 0x59620B8 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x5962114 Offset: 0x5962114 VA: 0x5962114 Slot: 11
	public override long get_Length() { }

	// RVA: 0x596222C Offset: 0x596222C VA: 0x596222C Slot: 12
	public override long get_Position() { }

	// RVA: 0x5962294 Offset: 0x5962294 VA: 0x5962294 Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x5962318 Offset: 0x5962318 VA: 0x5962318 Slot: 16
	public override void Flush() { }

	// RVA: 0x5962378 Offset: 0x5962378 VA: 0x5962378 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x5962648 Offset: 0x5962648 VA: 0x5962648 Slot: 30
	public override int ReadByte() { }

	// RVA: 0x5962704 Offset: 0x5962704 VA: 0x5962704 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x5962880 Offset: 0x5962880 VA: 0x5962880 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x596290C Offset: 0x596290C VA: 0x596290C Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x59629B0 Offset: 0x59629B0 VA: 0x59629B0 Slot: 15
	protected override void Dispose(bool disposing) { }

	// RVA: 0x5962578 Offset: 0x5962578 VA: 0x5962578
	private void EnsureBaseStreamPosition() { }

	// RVA: 0x596217C Offset: 0x596217C VA: 0x596217C
	private void ThrowIfDisposed() { }

	// RVA: 0x5962A28 Offset: 0x5962A28 VA: 0x5962A28
	public int <>iFixBaseProxy_ReadByte() { }

	// RVA: 0x5962A30 Offset: 0x5962A30 VA: 0x5962A30
	public void <>iFixBaseProxy_Dispose(bool P0) { }
}
