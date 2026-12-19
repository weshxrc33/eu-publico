// Dll : mscorlib.dll
// Namespace: System.IO
[ComVisible(true)]
public class BinaryReader : IDisposable // TypeDefIndex: 41175
{

	// Fields
	private const int MaxCharBytesSize = 128;
	private Stream m_stream; // 0x10
	private byte[] m_buffer; // 0x18
	private Decoder m_decoder; // 0x20
	private byte[] m_charBytes; // 0x28
	private char[] m_singleChar; // 0x30
	private char[] m_charBuffer; // 0x38
	private int m_maxCharsSize; // 0x40
	private bool m_2BytesPerChar; // 0x44
	private bool m_isMemoryStream; // 0x45
	private bool m_leaveOpen; // 0x46

	// Properties
	public virtual Stream BaseStream { get; }

	// Methods

	// RVA: 0x8AB2538 Offset: 0x8AB2538 VA: 0x8AB2538
	public void .ctor(Stream input) { }

	// RVA: 0x8AB2864 Offset: 0x8AB2864 VA: 0x8AB2864
	public void .ctor(Stream input, Encoding encoding) { }

	// RVA: 0x8AB25AC Offset: 0x8AB25AC VA: 0x8AB25AC
	public void .ctor(Stream input, Encoding encoding, bool leaveOpen) { }

	// RVA: 0x8AB286C Offset: 0x8AB286C VA: 0x8AB286C Slot: 5
	public virtual Stream get_BaseStream() { }

	// RVA: 0x8AB2874 Offset: 0x8AB2874 VA: 0x8AB2874 Slot: 6
	public virtual void Close() { }

	// RVA: 0x8AB28A8 Offset: 0x8AB28A8 VA: 0x8AB28A8 Slot: 7
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8AB2960 Offset: 0x8AB2960 VA: 0x8AB2960 Slot: 4
	public void Dispose() { }

	// RVA: 0x8AB2994 Offset: 0x8AB2994 VA: 0x8AB2994 Slot: 8
	public virtual int PeekChar() { }

	// RVA: 0x8AB2AB4 Offset: 0x8AB2AB4 VA: 0x8AB2AB4 Slot: 9
	public virtual int Read() { }

	// RVA: 0x8AB2E3C Offset: 0x8AB2E3C VA: 0x8AB2E3C Slot: 10
	public virtual bool ReadBoolean() { }

	// RVA: 0x8AB2E9C Offset: 0x8AB2E9C VA: 0x8AB2E9C Slot: 11
	public virtual byte ReadByte() { }

	[CLSCompliant(false)]
	// RVA: 0x8AB2F88 Offset: 0x8AB2F88 VA: 0x8AB2F88 Slot: 12
	public virtual sbyte ReadSByte() { }

	// RVA: 0x8AB2FE0 Offset: 0x8AB2FE0 VA: 0x8AB2FE0 Slot: 13
	public virtual char ReadChar() { }

	// RVA: 0x8AB3070 Offset: 0x8AB3070 VA: 0x8AB3070 Slot: 14
	public virtual short ReadInt16() { }

	[CLSCompliant(false)]
	// RVA: 0x8AB30D0 Offset: 0x8AB30D0 VA: 0x8AB30D0 Slot: 15
	public virtual ushort ReadUInt16() { }

	// RVA: 0x8AB3130 Offset: 0x8AB3130 VA: 0x8AB3130 Slot: 16
	public virtual int ReadInt32() { }

	[CLSCompliant(false)]
	// RVA: 0x8AB3284 Offset: 0x8AB3284 VA: 0x8AB3284 Slot: 17
	public virtual uint ReadUInt32() { }

	// RVA: 0x8AB330C Offset: 0x8AB330C VA: 0x8AB330C Slot: 18
	public virtual long ReadInt64() { }

	[CLSCompliant(false)]
	// RVA: 0x8AB33D4 Offset: 0x8AB33D4 VA: 0x8AB33D4 Slot: 19
	public virtual ulong ReadUInt64() { }

	// RVA: 0x8AB349C Offset: 0x8AB349C VA: 0x8AB349C Slot: 20
	public virtual float ReadSingle() { }

	// RVA: 0x8AB34E4 Offset: 0x8AB34E4 VA: 0x8AB34E4 Slot: 21
	public virtual double ReadDouble() { }

	// RVA: 0x8AB352C Offset: 0x8AB352C VA: 0x8AB352C Slot: 22
	public virtual Decimal ReadDecimal() { }

	// RVA: 0x8AB36F8 Offset: 0x8AB36F8 VA: 0x8AB36F8 Slot: 23
	public virtual string ReadString() { }

	// RVA: 0x8AB3BC4 Offset: 0x8AB3BC4 VA: 0x8AB3BC4 Slot: 24
	public virtual int Read(char[] buffer, int index, int count) { }

	// RVA: 0x8AB3DA4 Offset: 0x8AB3DA4 VA: 0x8AB3DA4
	private int InternalReadChars(char[] buffer, int index, int count) { }

	// RVA: 0x8AB2B20 Offset: 0x8AB2B20 VA: 0x8AB2B20
	private int InternalReadOneChar() { }

	// RVA: 0x8AB412C Offset: 0x8AB412C VA: 0x8AB412C Slot: 25
	public virtual char[] ReadChars(int count) { }

	// RVA: 0x8AB4310 Offset: 0x8AB4310 VA: 0x8AB4310 Slot: 26
	public virtual int Read(Span<char> buffer) { }

	// RVA: 0x8AB461C Offset: 0x8AB461C VA: 0x8AB461C Slot: 27
	public virtual int Read(byte[] buffer, int index, int count) { }

	// RVA: 0x8AB4834 Offset: 0x8AB4834 VA: 0x8AB4834 Slot: 28
	public virtual byte[] ReadBytes(int count) { }

	// RVA: 0x8AB4A3C Offset: 0x8AB4A3C VA: 0x8AB4A3C Slot: 29
	protected virtual void FillBuffer(int numBytes) { }

	// RVA: 0x8AB3AA4 Offset: 0x8AB3AA4 VA: 0x8AB3AA4
	protected internal int Read7BitEncodedInt() { }
}
