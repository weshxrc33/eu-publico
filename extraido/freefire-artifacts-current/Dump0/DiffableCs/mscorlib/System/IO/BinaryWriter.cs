// Dll : mscorlib.dll
// Namespace: System.IO
[ComVisible(true)]
[Serializable]
public class BinaryWriter : IDisposable // TypeDefIndex: 41176
{

	// Fields
	public static readonly BinaryWriter Null; // 0x0
	protected Stream OutStream; // 0x10
	private byte[] _buffer; // 0x18
	private Encoding _encoding; // 0x20
	private Encoder _encoder; // 0x28
	[OptionalField]
	private bool _leaveOpen; // 0x30
	[OptionalField]
	private char[] _tmpOneCharBuffer; // 0x38
	private byte[] _largeByteBuffer; // 0x40
	private int _maxChars; // 0x48
	private const int LargeByteBufferSize = 256;

	// Properties
	public virtual Stream BaseStream { get; }

	// Methods

	// RVA: 0x8AB4C28 Offset: 0x8AB4C28 VA: 0x8AB4C28
	protected void .ctor() { }

	// RVA: 0x8AB4D50 Offset: 0x8AB4D50 VA: 0x8AB4D50
	public void .ctor(Stream output) { }

	// RVA: 0x8AB4F90 Offset: 0x8AB4F90 VA: 0x8AB4F90
	public void .ctor(Stream output, Encoding encoding) { }

	// RVA: 0x8AB4DCC Offset: 0x8AB4DCC VA: 0x8AB4DCC
	public void .ctor(Stream output, Encoding encoding, bool leaveOpen) { }

	// RVA: 0x8AB4F98 Offset: 0x8AB4F98 VA: 0x8AB4F98 Slot: 5
	public virtual void Close() { }

	// RVA: 0x8AB4FCC Offset: 0x8AB4FCC VA: 0x8AB4FCC Slot: 6
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8AB5048 Offset: 0x8AB5048 VA: 0x8AB5048 Slot: 4
	public void Dispose() { }

	// RVA: 0x8AB507C Offset: 0x8AB507C VA: 0x8AB507C Slot: 7
	public virtual Stream get_BaseStream() { }

	// RVA: 0x8AB50B4 Offset: 0x8AB50B4 VA: 0x8AB50B4 Slot: 8
	public virtual void Flush() { }

	// RVA: 0x8AB50F0 Offset: 0x8AB50F0 VA: 0x8AB50F0 Slot: 9
	public virtual long Seek(int offset, SeekOrigin origin) { }

	// RVA: 0x8AB5144 Offset: 0x8AB5144 VA: 0x8AB5144 Slot: 10
	public virtual void Write(bool value) { }

	// RVA: 0x8AB51A8 Offset: 0x8AB51A8 VA: 0x8AB51A8 Slot: 11
	public virtual void Write(byte value) { }

	// RVA: 0x8AB51EC Offset: 0x8AB51EC VA: 0x8AB51EC Slot: 12
	public virtual void Write(byte[] buffer) { }

	// RVA: 0x8AB5290 Offset: 0x8AB5290 VA: 0x8AB5290 Slot: 13
	public virtual void Write(byte[] buffer, int index, int count) { }

	// RVA: 0x8AB52EC Offset: 0x8AB52EC VA: 0x8AB52EC Slot: 14
	public virtual void Write(char ch) { }

	// RVA: 0x8AB545C Offset: 0x8AB545C VA: 0x8AB545C Slot: 15
	public virtual void Write(char[] chars) { }

	// RVA: 0x8AB5540 Offset: 0x8AB5540 VA: 0x8AB5540 Slot: 16
	public virtual void Write(double value) { }

	// RVA: 0x8AB5594 Offset: 0x8AB5594 VA: 0x8AB5594 Slot: 17
	public virtual void Write(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AB5614 Offset: 0x8AB5614 VA: 0x8AB5614 Slot: 18
	public virtual void Write(ushort value) { }

	// RVA: 0x8AB5694 Offset: 0x8AB5694 VA: 0x8AB5694 Slot: 19
	public virtual void Write(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AB574C Offset: 0x8AB574C VA: 0x8AB574C Slot: 20
	public virtual void Write(uint value) { }

	// RVA: 0x8AB5804 Offset: 0x8AB5804 VA: 0x8AB5804 Slot: 21
	public virtual void Write(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AB592C Offset: 0x8AB592C VA: 0x8AB592C Slot: 22
	public virtual void Write(ulong value) { }

	// RVA: 0x8AB5A54 Offset: 0x8AB5A54 VA: 0x8AB5A54 Slot: 23
	public virtual void Write(float value) { }

	// RVA: 0x8AB5AA8 Offset: 0x8AB5AA8 VA: 0x8AB5AA8 Slot: 24
	public virtual void Write(string value) { }

	// RVA: 0x8AB5E4C Offset: 0x8AB5E4C VA: 0x8AB5E4C
	protected void Write7BitEncodedInt(int value) { }

	// RVA: 0x8AB5ECC Offset: 0x8AB5ECC VA: 0x8AB5ECC
	private static void .cctor() { }
}
