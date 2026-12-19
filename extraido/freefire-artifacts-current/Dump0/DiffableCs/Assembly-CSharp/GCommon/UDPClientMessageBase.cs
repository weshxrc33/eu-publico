// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UDPClientMessageBase : IClientMessageSerializer // TypeDefIndex: 39131
{

	// Fields
	private static Dictionary<Type, Queue<UDPClientMessageBase>> CachedMessage; // 0x0
	private static Dictionary<Type, Func<UDPClientMessageBase>> ConstructorCache; // 0x8
	public const uint USER_MESSAGE_ID_START = 100;
	private bool m_GetFromPool; // 0x10

	// Properties
	public bool GetFromPool { get; set; }

	// Methods

	// RVA: 0x71EFC94 Offset: 0x71EFC94 VA: 0x71EFC94
	public bool get_GetFromPool() { }

	// RVA: 0x71EFC9C Offset: 0x71EFC9C VA: 0x71EFC9C
	public void set_GetFromPool(bool value) { }

	// RVA: 0x71EFCA4 Offset: 0x71EFCA4 VA: 0x71EFCA4
	public static Dictionary<Type, Queue<UDPClientMessageBase>> GetMessagePool() { }

	// RVA: 0x71EFD20 Offset: 0x71EFD20 VA: 0x71EFD20
	private static Func<UDPClientMessageBase> GetOrCreateConstructor(Type type) { }

	// RVA: 0x71EFF08 Offset: 0x71EFF08 VA: 0x71EFF08
	private static Func<UDPClientMessageBase> CreateConstructor(Type type) { }

	// RVA: 0x71E438C Offset: 0x71E438C VA: 0x71E438C
	public static UDPClientMessageBase UnSerializeMessage(FastBinaryReader reader, Type type) { }

	// RVA: 0x71F00A0 Offset: 0x71F00A0 VA: 0x71F00A0
	public static void ReturnToCache(UDPClientMessageBase msg) { }

	// RVA: 0x71F0270 Offset: 0x71F0270 VA: 0x71F0270
	protected void WriteString(FastBinaryWriter writer, string value) { }

	// RVA: 0x71F0354 Offset: 0x71F0354 VA: 0x71F0354
	protected string ReadString(FastBinaryReader reader) { }

	// RVA: 0x71F038C Offset: 0x71F038C VA: 0x71F038C
	protected sbyte ReadSByte(FastBinaryReader reader) { }

	// RVA: 0x71F03C8 Offset: 0x71F03C8 VA: 0x71F03C8
	protected short ReadInt16(FastBinaryReader reader) { }

	// RVA: 0x71F0400 Offset: 0x71F0400 VA: 0x71F0400
	protected int ReadInt32(FastBinaryReader reader) { }

	// RVA: 0x71F0438 Offset: 0x71F0438 VA: 0x71F0438
	protected long ReadInt64(FastBinaryReader reader) { }

	// RVA: 0x71F0470 Offset: 0x71F0470 VA: 0x71F0470
	protected byte ReadByte(FastBinaryReader reader) { }

	// RVA: 0x71F04AC Offset: 0x71F04AC VA: 0x71F04AC
	protected ushort ReadUInt16(FastBinaryReader reader) { }

	// RVA: 0x71F04E4 Offset: 0x71F04E4 VA: 0x71F04E4
	protected uint ReadUInt32(FastBinaryReader reader) { }

	// RVA: 0x71F051C Offset: 0x71F051C VA: 0x71F051C
	protected ulong ReadUInt64(FastBinaryReader reader) { }

	// RVA: 0x71F0554 Offset: 0x71F0554 VA: 0x71F0554
	protected float ReadSingle(FastBinaryReader reader) { }

	// RVA: 0x71F058C Offset: 0x71F058C VA: 0x71F058C
	protected bool ReadBoolean(FastBinaryReader reader) { }

	// RVA: 0x71F05C8 Offset: 0x71F05C8 VA: 0x71F05C8 Slot: 6
	public virtual void Serialize(FastBinaryWriter writer) { }

	// RVA: 0x71F061C Offset: 0x71F061C VA: 0x71F061C Slot: 7
	public virtual void UnSerialize(FastBinaryReader reader) { }

	// RVA: 0x71F0670 Offset: 0x71F0670 VA: 0x71F0670 Slot: 8
	public virtual bool CanCache() { }

	// RVA: 0x71F0678 Offset: 0x71F0678 VA: 0x71F0678 Slot: 9
	public virtual void Recycle() { }

	// RVA: 0x71F067C Offset: 0x71F067C VA: 0x71F067C
	public void .ctor() { }

	// RVA: 0x71F0684 Offset: 0x71F0684 VA: 0x71F0684
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 39130
{

	// Fields
	public ConstructorInfo ctor; // 0x10
	public Type type; // 0x18

	// Methods

	// RVA: 0x71F0098 Offset: 0x71F0098 VA: 0x71F0098
	public void .ctor() { }

	// RVA: 0x71F0770 Offset: 0x71F0770 VA: 0x71F0770
	internal UDPClientMessageBase <CreateConstructor>b__0() { }

	// RVA: 0x71F0800 Offset: 0x71F0800 VA: 0x71F0800
	internal UDPClientMessageBase <CreateConstructor>b__1() { }
}
