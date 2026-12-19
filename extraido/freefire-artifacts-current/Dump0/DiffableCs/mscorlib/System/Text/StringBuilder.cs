// Dll : mscorlib.dll
// Namespace: System.Text
[DefaultMember("Chars")]
[Serializable]
public sealed class StringBuilder : ISerializable // TypeDefIndex: 40425
{

	// Fields
	internal char[] m_ChunkChars; // 0x10
	internal StringBuilder m_ChunkPrevious; // 0x18
	internal int m_ChunkLength; // 0x20
	internal int m_ChunkOffset; // 0x24
	internal int m_MaxCapacity; // 0x28
	internal const int DefaultCapacity = 16;
	private const string CapacityField = "Capacity";
	private const string MaxCapacityField = "m_MaxCapacity";
	private const string StringValueField = "m_StringValue";
	private const string ThreadIDField = "m_currentThread";
	internal const int MaxChunkSize = 8000;
	private const int IndexLimit = 1000000;
	private const int WidthLimit = 1000000;

	// Properties
	public int Capacity { get; set; }
	public int MaxCapacity { get; }
	public int Length { get; set; }
	public char Chars { get; set; }
	private Span<char> RemainingCurrentChunk { get; }

	// Methods

	// RVA: 0x89B07A0 Offset: 0x89B07A0 VA: 0x89B07A0
	public void .ctor() { }

	// RVA: 0x89B0818 Offset: 0x89B0818 VA: 0x89B0818
	public void .ctor(int capacity) { }

	// RVA: 0x89B09F4 Offset: 0x89B09F4 VA: 0x89B09F4
	public void .ctor(string value) { }

	// RVA: 0x89B0A18 Offset: 0x89B0A18 VA: 0x89B0A18
	public void .ctor(string value, int capacity) { }

	// RVA: 0x89B0A38 Offset: 0x89B0A38 VA: 0x89B0A38
	public void .ctor(string value, int startIndex, int length, int capacity) { }

	// RVA: 0x89B0820 Offset: 0x89B0820 VA: 0x89B0820
	public void .ctor(int capacity, int maxCapacity) { }

	// RVA: 0x89B0D60 Offset: 0x89B0D60 VA: 0x89B0D60
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89B1090 Offset: 0x89B1090 VA: 0x89B1090 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89B11E0 Offset: 0x89B11E0 VA: 0x89B11E0
	public int get_Capacity() { }

	// RVA: 0x89B1204 Offset: 0x89B1204 VA: 0x89B1204
	public void set_Capacity(int value) { }

	// RVA: 0x89B13A4 Offset: 0x89B13A4 VA: 0x89B13A4
	public int get_MaxCapacity() { }

	// RVA: 0x89B13AC Offset: 0x89B13AC VA: 0x89B13AC
	public int EnsureCapacity(int capacity) { }

	// RVA: 0x89B1464 Offset: 0x89B1464 VA: 0x89B1464 Slot: 3
	public override string ToString() { }

	// RVA: 0x89B15C8 Offset: 0x89B15C8 VA: 0x89B15C8
	public string ToString(int startIndex, int length) { }

	// RVA: 0x89B195C Offset: 0x89B195C VA: 0x89B195C
	public StringBuilder Clear() { }

	// RVA: 0x89B1398 Offset: 0x89B1398 VA: 0x89B1398
	public int get_Length() { }

	// RVA: 0x89B1984 Offset: 0x89B1984 VA: 0x89B1984
	public void set_Length(int value) { }

	// RVA: 0x89B1D98 Offset: 0x89B1D98 VA: 0x89B1D98
	public char get_Chars(int index) { }

	// RVA: 0x89B1E2C Offset: 0x89B1E2C VA: 0x89B1E2C
	public void set_Chars(int index, char value) { }

	// RVA: 0x89B1BFC Offset: 0x89B1BFC VA: 0x89B1BFC
	public StringBuilder Append(char value, int repeatCount) { }

	// RVA: 0x89B20EC Offset: 0x89B20EC VA: 0x89B20EC
	public StringBuilder Append(char[] value, int startIndex, int charCount) { }

	// RVA: 0x89B23A0 Offset: 0x89B23A0 VA: 0x89B23A0
	public StringBuilder Append(string value) { }

	// RVA: 0x89B24B8 Offset: 0x89B24B8 VA: 0x89B24B8
	private void AppendHelper(string value) { }

	// RVA: 0x89B24F4 Offset: 0x89B24F4 VA: 0x89B24F4
	public StringBuilder Append(string value, int startIndex, int count) { }

	// RVA: 0x89B2654 Offset: 0x89B2654 VA: 0x89B2654
	public StringBuilder Append(StringBuilder value) { }

	// RVA: 0x89B267C Offset: 0x89B267C VA: 0x89B267C
	private StringBuilder AppendCore(StringBuilder value, int startIndex, int count) { }

	// RVA: 0x89B28A0 Offset: 0x89B28A0 VA: 0x89B28A0
	public StringBuilder AppendLine() { }

	// RVA: 0x89B28CC Offset: 0x89B28CC VA: 0x89B28CC
	public StringBuilder AppendLine(string value) { }

	// RVA: 0x89B28FC Offset: 0x89B28FC VA: 0x89B28FC
	public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count) { }

	// RVA: 0x89B1764 Offset: 0x89B1764 VA: 0x89B1764
	public void CopyTo(int sourceIndex, Span<char> destination, int count) { }

	// RVA: 0x89B2C80 Offset: 0x89B2C80 VA: 0x89B2C80
	public StringBuilder Remove(int startIndex, int length) { }

	// RVA: 0x89B2F5C Offset: 0x89B2F5C VA: 0x89B2F5C
	public StringBuilder Append(bool value) { }

	// RVA: 0x89B2FDC Offset: 0x89B2FDC VA: 0x89B2FDC
	public StringBuilder Append(char value) { }

	// RVA: 0x89B3034 Offset: 0x89B3034 VA: 0x89B3034
	public StringBuilder Append(int value) { }

	// RVA: 0x89B3094 Offset: 0x89B3094 VA: 0x89B3094
	public StringBuilder Append(long value) { }

	// RVA: 0x89B30F4 Offset: 0x89B30F4 VA: 0x89B30F4
	public StringBuilder Append(float value) { }

	// RVA: 0x89B315C Offset: 0x89B315C VA: 0x89B315C
	public StringBuilder Append(double value) { }

	[CLSCompliant(false)]
	// RVA: 0x89B31C4 Offset: 0x89B31C4 VA: 0x89B31C4
	public StringBuilder Append(uint value) { }

	[CLSCompliant(false)]
	// RVA: 0x89B3224 Offset: 0x89B3224 VA: 0x89B3224
	public StringBuilder Append(ulong value) { }

	// RVA: -1 Offset: -1
	private StringBuilder AppendSpanFormattable<T>(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B4150 Offset: 0x79B4150 VA: 0x79B4150
	|-StringBuilder.AppendSpanFormattable<double>
	|
	|-RVA: 0x79B4234 Offset: 0x79B4234 VA: 0x79B4234
	|-StringBuilder.AppendSpanFormattable<int>
	|
	|-RVA: 0x79B4318 Offset: 0x79B4318 VA: 0x79B4318
	|-StringBuilder.AppendSpanFormattable<long>
	|
	|-RVA: 0x79B43FC Offset: 0x79B43FC VA: 0x79B43FC
	|-StringBuilder.AppendSpanFormattable<float>
	|
	|-RVA: 0x79B44E0 Offset: 0x79B44E0 VA: 0x79B44E0
	|-StringBuilder.AppendSpanFormattable<uint>
	|
	|-RVA: 0x79B45C4 Offset: 0x79B45C4 VA: 0x79B45C4
	|-StringBuilder.AppendSpanFormattable<ulong>
	|
	|-RVA: 0x79B46A8 Offset: 0x79B46A8 VA: 0x79B46A8
	|-StringBuilder.AppendSpanFormattable<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x89B3284 Offset: 0x89B3284 VA: 0x89B3284
	public StringBuilder Append(object value) { }

	// RVA: 0x89B32D0 Offset: 0x89B32D0 VA: 0x89B32D0
	public StringBuilder Append(char[] value) { }

	// RVA: 0x89B32FC Offset: 0x89B32FC VA: 0x89B32FC
	public StringBuilder Append(ReadOnlySpan<char> value) { }

	// RVA: 0x89B3388 Offset: 0x89B3388 VA: 0x89B3388
	public StringBuilder Insert(int index, string value) { }

	// RVA: 0x89B3520 Offset: 0x89B3520 VA: 0x89B3520
	public StringBuilder Insert(int index, char value) { }

	// RVA: 0x89B3558 Offset: 0x89B3558 VA: 0x89B3558
	public StringBuilder Insert(int index, char[] value) { }

	// RVA: 0x89B35EC Offset: 0x89B35EC VA: 0x89B35EC
	public StringBuilder Insert(int index, char[] value, int startIndex, int charCount) { }

	// RVA: 0x89B37A4 Offset: 0x89B37A4 VA: 0x89B37A4
	public StringBuilder AppendFormat(string format, object arg0) { }

	// RVA: 0x89B43E8 Offset: 0x89B43E8 VA: 0x89B43E8
	public StringBuilder AppendFormat(string format, object arg0, object arg1) { }

	// RVA: 0x89B4448 Offset: 0x89B4448 VA: 0x89B4448
	public StringBuilder AppendFormat(string format, object[] args) { }

	// RVA: 0x89B4500 Offset: 0x89B4500 VA: 0x89B4500
	public StringBuilder AppendFormat(IFormatProvider provider, string format, object arg0) { }

	// RVA: 0x89B4568 Offset: 0x89B4568 VA: 0x89B4568
	public StringBuilder AppendFormat(IFormatProvider provider, string format, object[] args) { }

	// RVA: 0x89B462C Offset: 0x89B462C VA: 0x89B462C
	private static void FormatError() { }

	// RVA: 0x89B3800 Offset: 0x89B3800 VA: 0x89B3800
	internal StringBuilder AppendFormatHelper(IFormatProvider provider, string format, ParamsArray args) { }

	// RVA: 0x89B4680 Offset: 0x89B4680 VA: 0x89B4680
	public StringBuilder Replace(string oldValue, string newValue) { }

	// RVA: 0x89B4690 Offset: 0x89B4690 VA: 0x89B4690
	public StringBuilder Replace(string oldValue, string newValue, int startIndex, int count) { }

	[CLSCompliant(false)]
	// RVA: 0x89B2248 Offset: 0x89B2248 VA: 0x89B2248
	public StringBuilder Append(char* value, int valueCount) { }

	// RVA: 0x89B3444 Offset: 0x89B3444 VA: 0x89B3444
	private void Insert(int index, char* value, int valueCount) { }

	// RVA: 0x89B4B88 Offset: 0x89B4B88 VA: 0x89B4B88
	private void ReplaceAllInChunk(int[] replacements, int replacementsCount, StringBuilder sourceChunk, int removeCount, string value) { }

	// RVA: 0x89B49D0 Offset: 0x89B49D0 VA: 0x89B49D0
	private bool StartsWith(StringBuilder chunk, int indexInChunk, int count, string value) { }

	// RVA: 0x89B50F4 Offset: 0x89B50F4 VA: 0x89B50F4
	private void ReplaceInPlaceAtChunk(ref StringBuilder chunk, ref int indexInChunk, char* value, int count) { }

	// RVA: 0x89B0C98 Offset: 0x89B0C98 VA: 0x89B0C98
	private static void ThreadSafeCopy(char* sourcePtr, char[] destination, int destinationIndex, int count) { }

	// RVA: 0x89B2B10 Offset: 0x89B2B10 VA: 0x89B2B10
	private static void ThreadSafeCopy(char[] source, int sourceIndex, Span<char> destination, int destinationIndex, int count) { }

	// RVA: 0x89B1D6C Offset: 0x89B1D6C VA: 0x89B1D6C
	private StringBuilder FindChunkForIndex(int index) { }

	// RVA: 0x89B5280 Offset: 0x89B5280 VA: 0x89B5280
	private Span<char> get_RemainingCurrentChunk() { }

	// RVA: 0x89B5234 Offset: 0x89B5234 VA: 0x89B5234
	private StringBuilder Next(StringBuilder chunk) { }

	// RVA: 0x89B1EE8 Offset: 0x89B1EE8 VA: 0x89B1EE8
	private void ExpandByABlock(int minBlockCharCount) { }

	// RVA: 0x89B52F4 Offset: 0x89B52F4 VA: 0x89B52F4
	private void .ctor(StringBuilder from) { }

	// RVA: 0x89B4DA0 Offset: 0x89B4DA0 VA: 0x89B4DA0
	private void MakeRoom(int index, int count, out StringBuilder chunk, out int indexInChunk, bool doNotMoveFollowingChars) { }

	// RVA: 0x89B5354 Offset: 0x89B5354 VA: 0x89B5354
	private void .ctor(int size, int maxCapacity, StringBuilder previousBlock) { }

	// RVA: 0x89B2DC8 Offset: 0x89B2DC8 VA: 0x89B2DC8
	private void Remove(int startIndex, int count, out StringBuilder chunk, out int indexInChunk) { }
}
