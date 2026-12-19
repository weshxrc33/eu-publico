// Dll : protobuf-net.dll
// Namespace: ProtoBuf
public sealed class ProtoReader : IDisposable // TypeDefIndex: 43484
{

	// Fields
	private Stream source; // 0x10
	private byte[] ioBuffer; // 0x18
	private TypeModel model; // 0x20
	private int fieldNumber; // 0x28
	private int depth; // 0x2C
	private int ioIndex; // 0x30
	private int available; // 0x34
	private long position64; // 0x38
	private long blockEnd64; // 0x40
	private long dataRemaining64; // 0x48
	private WireType wireType; // 0x50
	private bool isFixedLength; // 0x54
	private bool internStrings; // 0x55
	private NetObjectCache netCache; // 0x58
	private uint trapCount; // 0x60
	private SerializationContext context; // 0x68
	private Dictionary<string, string> stringInterner; // 0x70
	private static readonly UTF8Encoding encoding; // 0x0
	private static readonly byte[] EmptyBlob; // 0x8
	[ThreadStatic]
	private static ProtoReader lastReader; // 0x0

	// Properties
	public int FieldNumber { get; }
	public WireType WireType { get; }
	public SerializationContext Context { get; }
	public long LongPosition { get; }
	public TypeModel Model { get; }
	internal NetObjectCache NetCache { get; }

	// Methods

	// RVA: 0x8C1C484 Offset: 0x8C1C484 VA: 0x8C1C484
	public int get_FieldNumber() { }

	// RVA: 0x8C17894 Offset: 0x8C17894 VA: 0x8C17894
	public WireType get_WireType() { }

	// RVA: 0x8C1C48C Offset: 0x8C1C48C VA: 0x8C1C48C
	public void .ctor(Stream source, TypeModel model, SerializationContext context, long length) { }

	// RVA: 0x8C1C528 Offset: 0x8C1C528 VA: 0x8C1C528
	private static void Init(ProtoReader reader, Stream source, TypeModel model, SerializationContext context, long length) { }

	// RVA: 0x8C1C884 Offset: 0x8C1C884 VA: 0x8C1C884
	public SerializationContext get_Context() { }

	// RVA: 0x8C1C88C Offset: 0x8C1C88C VA: 0x8C1C88C Slot: 4
	public void Dispose() { }

	// RVA: 0x8C1C968 Offset: 0x8C1C968 VA: 0x8C1C968
	internal int TryReadUInt32VariantWithoutMoving(bool trimNegative, out uint value) { }

	// RVA: 0x8C1D2B8 Offset: 0x8C1D2B8 VA: 0x8C1D2B8
	private uint ReadUInt32Variant(bool trimNegative) { }

	// RVA: 0x8C1D344 Offset: 0x8C1D344 VA: 0x8C1D344
	private bool TryReadUInt32Variant(out uint value) { }

	// RVA: 0x8C17C48 Offset: 0x8C17C48 VA: 0x8C17C48
	public uint ReadUInt32() { }

	// RVA: 0x8C1D3F0 Offset: 0x8C1D3F0 VA: 0x8C1D3F0
	public long get_LongPosition() { }

	// RVA: 0x8C1CC2C Offset: 0x8C1CC2C VA: 0x8C1CC2C
	internal void Ensure(int count, bool strict) { }

	// RVA: 0x8C1D3F8 Offset: 0x8C1D3F8 VA: 0x8C1D3F8
	public short ReadInt16() { }

	// RVA: 0x8C1D460 Offset: 0x8C1D460 VA: 0x8C1D460
	public ushort ReadUInt16() { }

	// RVA: 0x8C1D4C8 Offset: 0x8C1D4C8 VA: 0x8C1D4C8
	public byte ReadByte() { }

	// RVA: 0x8C1D530 Offset: 0x8C1D530 VA: 0x8C1D530
	public sbyte ReadSByte() { }

	// RVA: 0x8C164B8 Offset: 0x8C164B8 VA: 0x8C164B8
	public int ReadInt32() { }

	// RVA: 0x8C1D598 Offset: 0x8C1D598 VA: 0x8C1D598
	private static int Zag(uint ziggedValue) { }

	// RVA: 0x8C1D5A8 Offset: 0x8C1D5A8 VA: 0x8C1D5A8
	private static long Zag(ulong ziggedValue) { }

	// RVA: 0x8C162C8 Offset: 0x8C162C8 VA: 0x8C162C8
	public long ReadInt64() { }

	// RVA: 0x8C1D644 Offset: 0x8C1D644 VA: 0x8C1D644
	private int TryReadUInt64VariantWithoutMoving(out ulong value) { }

	// RVA: 0x8C1D5B8 Offset: 0x8C1D5B8 VA: 0x8C1D5B8
	private ulong ReadUInt64Variant() { }

	// RVA: 0x8C1D93C Offset: 0x8C1D93C VA: 0x8C1D93C
	private string Intern(string value) { }

	// RVA: 0x8C19244 Offset: 0x8C19244 VA: 0x8C19244
	public string ReadString() { }

	// RVA: 0x8C1DA8C Offset: 0x8C1DA8C VA: 0x8C1DA8C
	public object ReadIMessage(Type type) { }

	// RVA: -1 Offset: -1
	public object ReadPackedList<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7994BA4 Offset: 0x7994BA4 VA: 0x7994BA4
	|-ProtoReader.ReadPackedList<Int32Enum>
	|
	|-RVA: 0x7995308 Offset: 0x7995308 VA: 0x7995308
	|-ProtoReader.ReadPackedList<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public object ReadPackedArray<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79927B0 Offset: 0x79927B0 VA: 0x79927B0
	|-ProtoReader.ReadPackedArray<int>
	|
	|-RVA: 0x7992DA4 Offset: 0x7992DA4 VA: 0x7992DA4
	|-ProtoReader.ReadPackedArray<long>
	|
	|-RVA: 0x7993398 Offset: 0x7993398 VA: 0x7993398
	|-ProtoReader.ReadPackedArray<float>
	|
	|-RVA: 0x799398C Offset: 0x799398C VA: 0x799398C
	|-ProtoReader.ReadPackedArray<uint>
	|
	|-RVA: 0x7993F80 Offset: 0x7993F80 VA: 0x7993F80
	|-ProtoReader.ReadPackedArray<ulong>
	|
	|-RVA: 0x7994574 Offset: 0x7994574 VA: 0x7994574
	|-ProtoReader.ReadPackedArray<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8C1DC08 Offset: 0x8C1DC08 VA: 0x8C1DC08
	public WireType GetWireTypeByArrayElementType(Type type) { }

	// RVA: 0x8C1DD48 Offset: 0x8C1DD48 VA: 0x8C1DD48
	public void ThrowEnumException(Type type, int value) { }

	// RVA: 0x8C1D398 Offset: 0x8C1D398 VA: 0x8C1D398
	private Exception CreateWireTypeException() { }

	// RVA: 0x8C1DE34 Offset: 0x8C1DE34 VA: 0x8C1DE34
	private Exception CreateException(string message) { }

	// RVA: 0x8C1DF0C Offset: 0x8C1DF0C VA: 0x8C1DF0C
	public double ReadDouble() { }

	// RVA: 0x8C1E0F4 Offset: 0x8C1E0F4 VA: 0x8C1E0F4
	public static object ReadObject(object value, int key, ProtoReader reader) { }

	// RVA: 0x8C19660 Offset: 0x8C19660 VA: 0x8C19660
	internal static object ReadTypedObject(object value, int key, ProtoReader reader, Type type) { }

	// RVA: 0x8C16A58 Offset: 0x8C16A58 VA: 0x8C16A58
	public static void EndSubItem(SubItemToken token, ProtoReader reader) { }

	// RVA: 0x8C16180 Offset: 0x8C16180 VA: 0x8C16180
	public static SubItemToken StartSubItem(ProtoReader reader) { }

	// RVA: 0x8C168D4 Offset: 0x8C168D4 VA: 0x8C168D4
	public int ReadFieldHeader() { }

	// RVA: 0x8C1E170 Offset: 0x8C1E170 VA: 0x8C1E170
	public bool TryReadFieldHeader(int field) { }

	// RVA: 0x8C1E21C Offset: 0x8C1E21C VA: 0x8C1E21C
	public TypeModel get_Model() { }

	// RVA: 0x8C1E224 Offset: 0x8C1E224 VA: 0x8C1E224
	public void Hint(WireType wireType) { }

	// RVA: 0x8C1789C Offset: 0x8C1789C VA: 0x8C1789C
	public void Assert(WireType wireType) { }

	// RVA: 0x8C1666C Offset: 0x8C1666C VA: 0x8C1666C
	public void SkipField() { }

	// RVA: 0x8C17ACC Offset: 0x8C17ACC VA: 0x8C17ACC
	public ulong ReadUInt64() { }

	// RVA: 0x8C1DF74 Offset: 0x8C1DF74 VA: 0x8C1DF74
	public float ReadSingle() { }

	// RVA: 0x8C1E548 Offset: 0x8C1E548 VA: 0x8C1E548
	public bool ReadBoolean() { }

	// RVA: 0x8C1E5AC Offset: 0x8C1E5AC VA: 0x8C1E5AC
	public static byte[] AppendBytes(byte[] value, ProtoReader reader) { }

	// RVA: 0x8C1E8AC Offset: 0x8C1E8AC VA: 0x8C1E8AC
	private static int ReadByteOrThrow(Stream source) { }

	// RVA: 0x8C1E928 Offset: 0x8C1E928 VA: 0x8C1E928
	public static long ReadLongLengthPrefix(Stream source, bool expectHeader, PrefixStyle style, out int fieldNumber, out int bytesRead) { }

	// RVA: 0x8C1EC88 Offset: 0x8C1EC88 VA: 0x8C1EC88
	private static int TryReadUInt64Variant(Stream source, out ulong value) { }

	// RVA: 0x8C1E240 Offset: 0x8C1E240 VA: 0x8C1E240
	internal static void Seek(Stream source, long count, byte[] buffer) { }

	// RVA: 0x8C1CF28 Offset: 0x8C1CF28 VA: 0x8C1CF28
	internal static Exception AddErrorData(Exception exception, ProtoReader source) { }

	// RVA: 0x8C1CE84 Offset: 0x8C1CE84 VA: 0x8C1CE84
	private static Exception EoF(ProtoReader source) { }

	// RVA: 0x8C1EDDC Offset: 0x8C1EDDC VA: 0x8C1EDDC
	public void AppendExtensionData(IExtensible instance) { }

	// RVA: 0x8C1F428 Offset: 0x8C1F428 VA: 0x8C1F428
	private void AppendExtensionField(ProtoWriter writer) { }

	// RVA: 0x8C1F9A0 Offset: 0x8C1F9A0 VA: 0x8C1F9A0
	public static bool HasSubValue(WireType wireType, ProtoReader source) { }

	// RVA: 0x8C19228 Offset: 0x8C19228 VA: 0x8C19228
	internal int GetTypeKey(ref Type type) { }

	// RVA: 0x8C19088 Offset: 0x8C19088 VA: 0x8C19088
	internal NetObjectCache get_NetCache() { }

	// RVA: 0x8C193D0 Offset: 0x8C193D0 VA: 0x8C193D0
	internal Type DeserializeType(string value) { }

	// RVA: 0x8C1FA1C Offset: 0x8C1FA1C VA: 0x8C1FA1C
	internal void SetRootObject(object value) { }

	// RVA: 0x8C1FA5C Offset: 0x8C1FA5C VA: 0x8C1FA5C
	public static void NoteObject(object value, ProtoReader reader) { }

	// RVA: 0x8C1FAEC Offset: 0x8C1FAEC VA: 0x8C1FAEC
	public Type ReadType() { }

	// RVA: 0x8C19440 Offset: 0x8C19440 VA: 0x8C19440
	internal void TrapNextObject(int newObjectKey) { }

	// RVA: 0x8C1FB68 Offset: 0x8C1FB68 VA: 0x8C1FB68
	internal void CheckFullyConsumed() { }

	// RVA: 0x8C1FC00 Offset: 0x8C1FC00 VA: 0x8C1FC00
	public static object Merge(ProtoReader parent, object from, object to) { }

	// RVA: 0x8C1FE74 Offset: 0x8C1FE74 VA: 0x8C1FE74
	internal static ProtoReader Create(Stream source, TypeModel model, SerializationContext context, long len) { }

	// RVA: 0x8C1FFE0 Offset: 0x8C1FFE0 VA: 0x8C1FFE0
	private static ProtoReader GetRecycled() { }

	// RVA: 0x8C2005C Offset: 0x8C2005C VA: 0x8C2005C
	internal static void Recycle(ProtoReader reader) { }

	// RVA: 0x8C200E0 Offset: 0x8C200E0 VA: 0x8C200E0
	private static void .cctor() { }
}
