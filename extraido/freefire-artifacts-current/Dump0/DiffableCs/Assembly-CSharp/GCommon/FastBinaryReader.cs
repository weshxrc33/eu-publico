// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class FastBinaryReader // TypeDefIndex: 39028
{

	// Fields
	private Stream _stream; // 0x10
	private byte[] _ioBuffer; // 0x18
	private int _ioIndex; // 0x20
	private int _available; // 0x24
	private byte[] _strBytes; // 0x28
	public static bool OptReadFloat; // 0x0
	private FastBinaryReader.FloatToUint m_FloatToUint; // 0x30
	private const long Int64Msb = -9223372036854775808;

	// Properties
	public long Position { get; }
	public long Length { get; }

	// Methods

	// RVA: 0x71B3000 Offset: 0x71B3000 VA: 0x71B3000
	public void .ctor(Stream s) { }

	// RVA: 0x71B30C4 Offset: 0x71B30C4 VA: 0x71B30C4
	public void Reset() { }

	// RVA: 0x71B30CC Offset: 0x71B30CC VA: 0x71B30CC
	public long get_Position() { }

	// RVA: 0x71B3114 Offset: 0x71B3114 VA: 0x71B3114
	public long get_Length() { }

	// RVA: 0x71B314C Offset: 0x71B314C VA: 0x71B314C Slot: 4
	public virtual uint ReadUInt32() { }

	// RVA: 0x71B320C Offset: 0x71B320C VA: 0x71B320C Slot: 5
	public virtual int ReadInt32() { }

	// RVA: 0x71B3280 Offset: 0x71B3280 VA: 0x71B3280 Slot: 6
	public virtual ulong ReadUInt64() { }

	// RVA: 0x71B32E0 Offset: 0x71B32E0 VA: 0x71B32E0 Slot: 7
	public virtual long ReadInt64() { }

	// RVA: 0x71B3340 Offset: 0x71B3340 VA: 0x71B3340 Slot: 8
	public virtual short ReadInt16() { }

	// RVA: 0x71B33A4 Offset: 0x71B33A4 VA: 0x71B33A4 Slot: 9
	public virtual ushort ReadUInt16() { }

	// RVA: 0x71B340C Offset: 0x71B340C VA: 0x71B340C Slot: 10
	public virtual float ReadSingle() { }

	// RVA: 0x71B34AC Offset: 0x71B34AC VA: 0x71B34AC Slot: 11
	public virtual void ReadBytes(ref byte[] outputBytes, int count) { }

	// RVA: 0x71B37BC Offset: 0x71B37BC VA: 0x71B37BC
	private byte[] ReadBytes(int count) { }

	// RVA: 0x71B35F4 Offset: 0x71B35F4 VA: 0x71B35F4
	private void ReadBytes_Optimized(ref byte[] outputBytes, int count) { }

	// RVA: 0x71B39C8 Offset: 0x71B39C8 VA: 0x71B39C8 Slot: 12
	public virtual string ReadString() { }

	// RVA: 0x71B3AC4 Offset: 0x71B3AC4 VA: 0x71B3AC4 Slot: 13
	public virtual bool ReadBoolean() { }

	// RVA: 0x71B3AF8 Offset: 0x71B3AF8 VA: 0x71B3AF8 Slot: 14
	public virtual byte ReadByte() { }

	// RVA: 0x71B3B2C Offset: 0x71B3B2C VA: 0x71B3B2C Slot: 15
	public virtual sbyte ReadSByte() { }

	// RVA: 0x71B3B60 Offset: 0x71B3B60 VA: 0x71B3B60
	public void Seek(int count) { }

	// RVA: 0x71B3270 Offset: 0x71B3270 VA: 0x71B3270
	private long Zag(ulong ziggedValue) { }

	// RVA: 0x71B31AC Offset: 0x71B31AC VA: 0x71B31AC
	public ulong ReadVariant() { }

	// RVA: 0x71B3FF4 Offset: 0x71B3FF4 VA: 0x71B3FF4
	internal void Ensure(int count) { }

	// RVA: 0x71B3CF8 Offset: 0x71B3CF8 VA: 0x71B3CF8
	private int TryReadUInt64VariantWithoutMoving(out ulong value) { }

	// RVA: 0x71B410C Offset: 0x71B410C VA: 0x71B410C Slot: 16
	public virtual uint ReadFixUInt32() { }

	// RVA: 0x71B41B8 Offset: 0x71B41B8 VA: 0x71B41B8 Slot: 17
	public virtual int ReadFixInt32() { }

	// RVA: 0x71B41BC Offset: 0x71B41BC VA: 0x71B41BC Slot: 18
	public virtual ulong ReadFixUInt64() { }

	// RVA: 0x71B42B8 Offset: 0x71B42B8 VA: 0x71B42B8 Slot: 19
	public virtual long ReadFixInt64() { }

	// RVA: 0x71B42BC Offset: 0x71B42BC VA: 0x71B42BC Slot: 20
	public virtual bool ReadFixBoolean() { }

	// RVA: 0x71B439C Offset: 0x71B439C VA: 0x71B439C Slot: 21
	public virtual float ReadFixSingle() { }

	// RVA: 0x71B43C0 Offset: 0x71B43C0 VA: 0x71B43C0 Slot: 22
	public virtual short ReadFixInt16() { }

	// RVA: 0x71B44C8 Offset: 0x71B44C8 VA: 0x71B44C8 Slot: 23
	public virtual ushort ReadFixUInt16() { }

	// RVA: 0x71B454C Offset: 0x71B454C VA: 0x71B454C Slot: 24
	public virtual byte ReadFixByte() { }

	// RVA: 0x71B45B8 Offset: 0x71B45B8 VA: 0x71B45B8 Slot: 25
	public virtual sbyte ReadFixSByte() { }

	// RVA: 0x71B41C0 Offset: 0x71B41C0 VA: 0x71B41C0
	private ulong TryReadFixU64() { }

	// RVA: 0x71B4110 Offset: 0x71B4110 VA: 0x71B4110
	private uint TryReadFixU32() { }

	// RVA: 0x71B4444 Offset: 0x71B4444 VA: 0x71B4444
	private ushort TryReadFixU16() { }

	// RVA: 0x71B4330 Offset: 0x71B4330 VA: 0x71B4330
	private byte TryReadFixU8() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct FloatToUint // TypeDefIndex: 39027
{

	// Fields
	public float fVal; // 0x0
	public uint uVal; // 0x0
}
