// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip
public sealed class ZipExtraData : IDisposable // TypeDefIndex: 1216
{

	// Fields
	private int _index; // 0x10
	private int _readValueStart; // 0x14
	private int _readValueLength; // 0x18
	private MemoryStream _newEntry; // 0x20
	private byte[] _data; // 0x28

	// Properties
	public int Length { get; }
	public int ValueLength { get; }
	public int CurrentReadIndex { get; }
	public int UnreadCount { get; }

	// Methods

	// RVA: 0x1CCC17C Offset: 0x1CCC17C VA: 0x1CCC17C
	public void .ctor() { }

	// RVA: 0x1CCC274 Offset: 0x1CCC274 VA: 0x1CCC274
	public void .ctor(byte[] data) { }

	// RVA: 0x1CCC308 Offset: 0x1CCC308 VA: 0x1CCC308
	public byte[] GetEntryData() { }

	// RVA: 0x1CCC1FC Offset: 0x1CCC1FC VA: 0x1CCC1FC
	public void Clear() { }

	// RVA: 0x1CCC3D4 Offset: 0x1CCC3D4 VA: 0x1CCC3D4
	public int get_Length() { }

	// RVA: 0x1CCC3F0 Offset: 0x1CCC3F0 VA: 0x1CCC3F0
	public Stream GetStreamForTag(int tag) { }

	// RVA: 0x1CCC55C Offset: 0x1CCC55C VA: 0x1CCC55C
	private ITaggedData GetData(short tag) { }

	// RVA: 0x1CCC5A0 Offset: 0x1CCC5A0 VA: 0x1CCC5A0
	private static ITaggedData Create(short tag, byte[] data, int offset, int count) { }

	// RVA: 0x1CCC808 Offset: 0x1CCC808 VA: 0x1CCC808
	public int get_ValueLength() { }

	// RVA: 0x1CCC810 Offset: 0x1CCC810 VA: 0x1CCC810
	public int get_CurrentReadIndex() { }

	// RVA: 0x1CCC818 Offset: 0x1CCC818 VA: 0x1CCC818
	public int get_UnreadCount() { }

	// RVA: 0x1CCC498 Offset: 0x1CCC498 VA: 0x1CCC498
	public bool Find(int headerID) { }

	// RVA: 0x1CCC950 Offset: 0x1CCC950 VA: 0x1CCC950
	public void AddEntry(ITaggedData taggedData) { }

	// RVA: 0x1CCCAD0 Offset: 0x1CCCAD0 VA: 0x1CCCAD0
	public void AddEntry(int headerID, byte[] fieldData) { }

	// RVA: 0x1CCCEF0 Offset: 0x1CCCEF0 VA: 0x1CCCEF0
	public void StartNewEntry() { }

	// RVA: 0x1CCCF5C Offset: 0x1CCCF5C VA: 0x1CCCF5C
	public void AddNewEntry(int headerID) { }

	// RVA: 0x1CCCFD0 Offset: 0x1CCCFD0 VA: 0x1CCCFD0
	public void AddData(byte data) { }

	// RVA: 0x1CCD014 Offset: 0x1CCD014 VA: 0x1CCD014
	public void AddData(byte[] data) { }

	// RVA: 0x1CCD0B8 Offset: 0x1CCD0B8 VA: 0x1CCD0B8
	public void AddLeShort(int toAdd) { }

	// RVA: 0x1CCD130 Offset: 0x1CCD130 VA: 0x1CCD130
	public void AddLeInt(int toAdd) { }

	// RVA: 0x1CCD1FC Offset: 0x1CCD1FC VA: 0x1CCD1FC
	public void AddLeLong(long toAdd) { }

	// RVA: 0x1CCCD8C Offset: 0x1CCCD8C VA: 0x1CCCD8C
	public bool Delete(int headerID) { }

	// RVA: 0x1CCD228 Offset: 0x1CCD228 VA: 0x1CCD228
	public long ReadLong() { }

	// RVA: 0x1CCD348 Offset: 0x1CCD348 VA: 0x1CCD348
	public int ReadInt() { }

	// RVA: 0x1CCD3D8 Offset: 0x1CCD3D8 VA: 0x1CCD3D8
	public int ReadShort() { }

	// RVA: 0x1CCD440 Offset: 0x1CCD440 VA: 0x1CCD440
	public int ReadByte() { }

	// RVA: 0x1CCD4A8 Offset: 0x1CCD4A8 VA: 0x1CCD4A8
	public void Skip(int amount) { }

	// RVA: 0x1CCD268 Offset: 0x1CCD268 VA: 0x1CCD268
	private void ReadCheck(int length) { }

	// RVA: 0x1CCC8A4 Offset: 0x1CCC8A4 VA: 0x1CCC8A4
	private int ReadShortInternal() { }

	// RVA: 0x1CCCE84 Offset: 0x1CCCE84 VA: 0x1CCCE84
	private void SetShort(ref int index, int source) { }

	// RVA: 0x1CCD4D8 Offset: 0x1CCD4D8 VA: 0x1CCD4D8 Slot: 4
	public void Dispose() { }
}
