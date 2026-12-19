// Dll : protobuf-net.dll
// Namespace: ProtoBuf
public sealed class ProtoWriter : IDisposable // TypeDefIndex: 43485
{

	// Fields
	private Stream dest; // 0x10
	private TypeModel model; // 0x18
	private readonly NetObjectCache netCache; // 0x20
	private int fieldNumber; // 0x28
	private int flushLock; // 0x2C
	private WireType wireType; // 0x30
	private int depth; // 0x34
	private MutableList recursionStack; // 0x38
	private readonly SerializationContext context; // 0x40
	private byte[] ioBuffer; // 0x48
	private int ioIndex; // 0x50
	private long position64; // 0x58
	private static readonly UTF8Encoding encoding; // 0x0
	private int packedFieldNumber; // 0x60

	// Properties
	internal NetObjectCache NetCache { get; }
	internal WireType WireType { get; }
	public SerializationContext Context { get; }

	// Methods

	// RVA: 0x8C1A2E8 Offset: 0x8C1A2E8 VA: 0x8C1A2E8
	public static void WriteObject(object value, int key, ProtoWriter writer) { }

	// RVA: 0x8C20194 Offset: 0x8C20194 VA: 0x8C20194
	public static void WriteRecursionSafeObject(object value, int key, ProtoWriter writer) { }

	// RVA: 0x8C19FF4 Offset: 0x8C19FF4 VA: 0x8C19FF4
	internal int GetTypeKey(ref Type type) { }

	// RVA: 0x8C19CBC Offset: 0x8C19CBC VA: 0x8C19CBC
	internal NetObjectCache get_NetCache() { }

	// RVA: 0x8C14C8C Offset: 0x8C14C8C VA: 0x8C14C8C
	internal WireType get_WireType() { }

	// RVA: 0x8C14D00 Offset: 0x8C14D00 VA: 0x8C14D00
	public static void WriteFieldHeader(int fieldNumber, WireType wireType, ProtoWriter writer) { }

	// RVA: 0x8C2037C Offset: 0x8C2037C VA: 0x8C2037C
	internal static void WriteHeaderCore(int fieldNumber, WireType wireType, ProtoWriter writer) { }

	// RVA: 0x8C1F8E4 Offset: 0x8C1F8E4 VA: 0x8C1F8E4
	public static void WriteBytes(byte[] data, ProtoWriter writer) { }

	// RVA: 0x8C1854C Offset: 0x8C1854C VA: 0x8C1854C
	public static void WriteBytes(byte[] data, int offset, int length, ProtoWriter writer) { }

	// RVA: 0x8C208FC Offset: 0x8C208FC VA: 0x8C208FC
	private static void CopyRawFromStream(Stream source, ProtoWriter writer) { }

	// RVA: 0x8C20864 Offset: 0x8C20864 VA: 0x8C20864
	private static void IncrementedAndReset(int length, ProtoWriter writer) { }

	// RVA: 0x8C14C94 Offset: 0x8C14C94 VA: 0x8C14C94
	public static SubItemToken StartSubItem(object instance, ProtoWriter writer) { }

	// RVA: 0x8C20EA8 Offset: 0x8C20EA8 VA: 0x8C20EA8
	private void CheckRecursionStackAndPush(object instance) { }

	// RVA: 0x8C210EC Offset: 0x8C210EC VA: 0x8C210EC
	private void PopRecursionStack() { }

	// RVA: 0x8C20BA4 Offset: 0x8C20BA4 VA: 0x8C20BA4
	private static SubItemToken StartSubItem(object instance, ProtoWriter writer, bool allowFixed) { }

	// RVA: 0x8C15AC4 Offset: 0x8C15AC4 VA: 0x8C15AC4
	public static void EndSubItem(SubItemToken token, ProtoWriter writer) { }

	// RVA: 0x8C21108 Offset: 0x8C21108 VA: 0x8C21108
	private static void EndSubItem(SubItemToken token, ProtoWriter writer, PrefixStyle style) { }

	// RVA: 0x8C1F1D4 Offset: 0x8C1F1D4 VA: 0x8C1F1D4
	public void .ctor(Stream dest, TypeModel model, SerializationContext context) { }

	// RVA: 0x8C216C0 Offset: 0x8C216C0 VA: 0x8C216C0
	public SerializationContext get_Context() { }

	// RVA: 0x8C216C8 Offset: 0x8C216C8 VA: 0x8C216C8 Slot: 4
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8C216CC Offset: 0x8C216CC VA: 0x8C216CC
	private void Dispose() { }

	// RVA: 0x8C20718 Offset: 0x8C20718 VA: 0x8C20718
	private static void DemandSpace(int required, ProtoWriter writer) { }

	// RVA: 0x8C1F7AC Offset: 0x8C1F7AC VA: 0x8C1F7AC
	public void Close() { }

	// RVA: 0x8C20508 Offset: 0x8C20508 VA: 0x8C20508
	internal static void Flush(ProtoWriter writer) { }

	// RVA: 0x8C203F4 Offset: 0x8C203F4 VA: 0x8C203F4
	private static void WriteUInt32Variant(uint value, ProtoWriter writer) { }

	// RVA: 0x8C217F4 Offset: 0x8C217F4 VA: 0x8C217F4
	internal static uint Zig(int value) { }

	// RVA: 0x8C21800 Offset: 0x8C21800 VA: 0x8C21800
	internal static ulong Zig(long value) { }

	// RVA: 0x8C2180C Offset: 0x8C2180C VA: 0x8C2180C
	private static void WriteUInt64Variant(ulong value, ProtoWriter writer) { }

	// RVA: 0x8C1A080 Offset: 0x8C1A080 VA: 0x8C1A080
	public static void WriteString(string value, ProtoWriter writer) { }

	// RVA: 0x8C18004 Offset: 0x8C18004 VA: 0x8C18004
	public static void WriteUInt64(ulong value, ProtoWriter writer) { }

	// RVA: 0x8C1516C Offset: 0x8C1516C VA: 0x8C1516C
	public static void WriteInt64(long value, ProtoWriter writer) { }

	// RVA: 0x8C181C8 Offset: 0x8C181C8 VA: 0x8C181C8
	public static void WriteUInt32(uint value, ProtoWriter writer) { }

	// RVA: 0x8C21920 Offset: 0x8C21920 VA: 0x8C21920
	public static void WriteInt16(short value, ProtoWriter writer) { }

	// RVA: 0x8C219AC Offset: 0x8C219AC VA: 0x8C219AC
	public static void WriteUInt16(ushort value, ProtoWriter writer) { }

	// RVA: 0x8C21A38 Offset: 0x8C21A38 VA: 0x8C21A38
	public static void WriteByte(byte value, ProtoWriter writer) { }

	// RVA: 0x8C21AC4 Offset: 0x8C21AC4 VA: 0x8C21AC4
	public static void WriteSByte(sbyte value, ProtoWriter writer) { }

	// RVA: 0x8C21648 Offset: 0x8C21648 VA: 0x8C21648
	private static void WriteInt32ToBuffer(int value, byte[] buffer, int index) { }

	// RVA: 0x8C155F8 Offset: 0x8C155F8 VA: 0x8C155F8
	public static void WriteInt32(int value, ProtoWriter writer) { }

	// RVA: 0x8C21B50 Offset: 0x8C21B50 VA: 0x8C21B50
	public static void WriteDouble(double value, ProtoWriter writer) { }

	// RVA: 0x8C21D5C Offset: 0x8C21D5C VA: 0x8C21D5C
	public static void WriteSingle(float value, ProtoWriter writer) { }

	// RVA: 0x8C21EBC Offset: 0x8C21EBC VA: 0x8C21EBC
	public static void ThrowEnumException(ProtoWriter writer, object enumValue) { }

	// RVA: 0x8C20590 Offset: 0x8C20590 VA: 0x8C20590
	internal static Exception CreateException(ProtoWriter writer) { }

	// RVA: 0x8C22034 Offset: 0x8C22034 VA: 0x8C22034
	public static void WriteBoolean(bool value, ProtoWriter writer) { }

	// RVA: 0x8C220C0 Offset: 0x8C220C0 VA: 0x8C220C0
	public static void AppendExtensionData(IExtensible instance, ProtoWriter writer) { }

	// RVA: 0x8C224E0 Offset: 0x8C224E0 VA: 0x8C224E0
	public static void SetPackedField(int fieldNumber, ProtoWriter writer) { }

	// RVA: 0x8C22598 Offset: 0x8C22598 VA: 0x8C22598
	public static void ClearPackedField(int fieldNumber, ProtoWriter writer) { }

	// RVA: 0x8C22678 Offset: 0x8C22678 VA: 0x8C22678
	public static void WritePackedPrefix(int elementCount, WireType wireType, ProtoWriter writer) { }

	// RVA: 0x8C1A010 Offset: 0x8C1A010 VA: 0x8C1A010
	internal string SerializeType(Type type) { }

	// RVA: 0x8C228A4 Offset: 0x8C228A4 VA: 0x8C228A4
	public void SetRootObject(object value) { }

	// RVA: 0x8C228C4 Offset: 0x8C228C4 VA: 0x8C228C4
	public static void WriteType(Type value, ProtoWriter writer) { }

	// RVA: 0x8C229EC Offset: 0x8C229EC VA: 0x8C229EC
	private static void .cctor() { }
}
