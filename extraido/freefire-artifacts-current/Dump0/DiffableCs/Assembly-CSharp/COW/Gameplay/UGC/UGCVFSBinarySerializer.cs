// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCVFSBinarySerializer : IDisposable // TypeDefIndex: 33398
{

	// Fields
	private byte[] _data; // 0x10
	private int _position; // 0x18
	private bool _isReading; // 0x1C
	private bool _disposed; // 0x1D

	// Properties
	public int Position { get; set; }
	public int Length { get; }
	public bool IsReading { get; }
	public bool IsWriting { get; }
	public bool EndOfData { get; }

	// Methods

	// RVA: 0x592CF48 Offset: 0x592CF48 VA: 0x592CF48
	public int get_Position() { }

	// RVA: 0x592CFA8 Offset: 0x592CFA8 VA: 0x592CFA8
	public void set_Position(int value) { }

	// RVA: 0x592D098 Offset: 0x592D098 VA: 0x592D098
	public int get_Length() { }

	// RVA: 0x592D110 Offset: 0x592D110 VA: 0x592D110
	public bool get_IsReading() { }

	// RVA: 0x592D170 Offset: 0x592D170 VA: 0x592D170
	public bool get_IsWriting() { }

	// RVA: 0x592D1D8 Offset: 0x592D1D8 VA: 0x592D1D8
	public bool get_EndOfData() { }

	// RVA: 0x592D268 Offset: 0x592D268 VA: 0x592D268
	public void .ctor(byte[] data, int startPosition = 0) { }

	// RVA: 0x5928944 Offset: 0x5928944 VA: 0x5928944
	public void .ctor(int initialCapacity = 1024) { }

	// RVA: 0x592BE0C Offset: 0x592BE0C VA: 0x592BE0C
	public void SetData(byte[] data, bool isReading, int startPosition = 0) { }

	// RVA: 0x592D324 Offset: 0x592D324 VA: 0x592D324
	public void SerializeInt64(ref long value) { }

	// RVA: 0x592D934 Offset: 0x592D934 VA: 0x592D934
	public void SerializeInt32(ref int value) { }

	// RVA: 0x592DAE4 Offset: 0x592DAE4 VA: 0x592DAE4
	public void SerializeUInt32(ref uint value) { }

	// RVA: 0x592DC94 Offset: 0x592DC94 VA: 0x592DC94
	public void SerializeUInt16(ref ushort value) { }

	// RVA: 0x592DDC4 Offset: 0x592DDC4 VA: 0x592DDC4
	public void SerializeByte(ref byte value) { }

	// RVA: 0x592DEBC Offset: 0x592DEBC VA: 0x592DEBC
	public int SerializeString(ref string value, int length = 0) { }

	// RVA: 0x592E138 Offset: 0x592E138 VA: 0x592E138
	public int SerializeStringFixedLength(ref string value, int fixedLength) { }

	// RVA: 0x592E4CC Offset: 0x592E4CC VA: 0x592E4CC
	public byte[] GetData() { }

	// RVA: 0x592E5E0 Offset: 0x592E5E0 VA: 0x592E5E0
	public byte[] GetBuffer() { }

	// RVA: 0x592E640 Offset: 0x592E640 VA: 0x592E640
	public void Skip(int count) { }

	// RVA: 0x592D5CC Offset: 0x592D5CC VA: 0x592D5CC
	private void CheckDisposed() { }

	// RVA: 0x592D694 Offset: 0x592D694 VA: 0x592D694
	private void CheckBounds(int bytesToRead) { }

	// RVA: 0x592D7FC Offset: 0x592D7FC VA: 0x592D7FC
	private void EnsureCapacity(int additionalBytes) { }

	[IDTag(1)]
	// RVA: 0x592C850 Offset: 0x592C850 VA: 0x592C850 Slot: 4
	public void Dispose() { }

	[IDTag(0)]
	// RVA: 0x592E73C Offset: 0x592E73C VA: 0x592E73C Slot: 5
	protected virtual void Dispose(bool disposing) { }
}
