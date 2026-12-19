// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public abstract class UGCVFSBase : IDisposable // TypeDefIndex: 33396
{

	// Fields
	protected UGCVFSHeader _header; // 0x10
	protected bool _isHeaderDirty; // 0x18
	protected List<UGCVFSIndexChunk> _indexChunks; // 0x20
	protected Dictionary<string, UGCVFSFileBaseInfo> _resourceIndex; // 0x28
	protected bool _disposed; // 0x30
	protected readonly object _lockObject; // 0x38
	protected bool _writeEnabled; // 0x40
	protected Dictionary<string, UGCVFSFileBaseInfo> _dirtyResources; // 0x48
	protected List<UGCVFSIndexChunk> _dirtyIndexChunks; // 0x50
	protected UGCVFSBinarySerializer _serializer; // 0x58
	[CompilerGenerated]
	private bool <IsLoaded>k__BackingField; // 0x60

	// Properties
	public bool IsLoaded { get; set; }
	public int ResourceCount { get; }
	public bool WriteEnabled { get; }
	public int DirtyResourceCount { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x59285D8 Offset: 0x59285D8 VA: 0x59285D8
	public bool get_IsLoaded() { }

	[CompilerGenerated]
	// RVA: 0x59285E0 Offset: 0x59285E0 VA: 0x59285E0
	protected void set_IsLoaded(bool value) { }

	// RVA: 0x59285E8 Offset: 0x59285E8 VA: 0x59285E8
	public int get_ResourceCount() { }

	// RVA: 0x592867C Offset: 0x592867C VA: 0x592867C
	public bool get_WriteEnabled() { }

	// RVA: 0x59286DC Offset: 0x59286DC VA: 0x59286DC
	public int get_DirtyResourceCount() { }

	// RVA: 0x5928778 Offset: 0x5928778 VA: 0x5928778
	protected void .ctor() { }

	//  Slot: 5
	protected abstract string GetDataIdentifier();

	//  Slot: 6
	protected abstract void ReadHeader();

	//  Slot: 7
	protected abstract UGCVFSIndexChunk ReadIndexChunk(long position);

	//  Slot: 8
	protected abstract bool WriteDataToFile(long position, byte[] data, int offsetData = 0, int lengthData = -1);

	//  Slot: 9
	protected abstract long GetEndOfFilePosition();

	//  Slot: 10
	protected abstract bool WriteVFSHeader();

	// RVA: 0x59289C4 Offset: 0x59289C4 VA: 0x59289C4 Slot: 11
	public virtual void ReadResourceAsync(string resourceUUID, Action<byte[], Exception> callback) { }

	// RVA: 0x5929520 Offset: 0x5929520 VA: 0x5929520 Slot: 12
	public virtual byte[] ReadResource(string resourceUUID) { }

	// RVA: 0x59298A4 Offset: 0x59298A4 VA: 0x59298A4 Slot: 13
	public virtual bool DeleteResource(string resourceUUID) { }

	// RVA: 0x5929C98 Offset: 0x5929C98 VA: 0x5929C98 Slot: 14
	public virtual List<string> GetAllResourceUUIDs() { }

	// RVA: 0x5929DDC Offset: 0x5929DDC VA: 0x5929DDC Slot: 15
	public virtual Dictionary<string, UGCVFSFileBaseInfo> GetAllResourceInfo() { }

	// RVA: 0x5929E34 Offset: 0x5929E34 VA: 0x5929E34 Slot: 16
	public virtual string GetResourceUUIDByPath(string resourcePath) { }

	// RVA: 0x592A130 Offset: 0x592A130 VA: 0x592A130 Slot: 17
	public virtual void EnableWrite() { }

	// RVA: 0x592A4EC Offset: 0x592A4EC VA: 0x592A4EC Slot: 18
	public virtual string NewResource(string resourcePath, uint resourceType, byte[] data, bool compress = false) { }

	// RVA: 0x592B0D4 Offset: 0x592B0D4 VA: 0x592B0D4 Slot: 19
	public virtual bool ModifyResource(string resourceUUID, byte[] newData, bool compress = false) { }

	//  Slot: 20
	protected abstract void ReadResourceDataAsync(UGCVFSFileBaseInfo resourceInfo, Action<byte[], Exception> callback);

	//  Slot: 21
	protected abstract byte[] ReadResourceData(UGCVFSFileBaseInfo resourceInfo);

	// RVA: 0x592B67C Offset: 0x592B67C VA: 0x592B67C
	protected bool IsValidVFSFile() { }

	// RVA: 0x592B778 Offset: 0x592B778 VA: 0x592B778
	protected void ReadIndexChunks() { }

	// RVA: 0x592B8F8 Offset: 0x592B8F8 VA: 0x592B8F8
	protected void BuildResourceIndex() { }

	// RVA: 0x592AAD8 Offset: 0x592AAD8 VA: 0x592AAD8
	protected byte[] CompressData(byte[] inputBytes) { }

	// RVA: 0x5929068 Offset: 0x5929068 VA: 0x5929068
	protected byte[] DecompressData(byte[] compressedData, int offset, int length, int unzipSize) { }

	// RVA: 0x592BC3C Offset: 0x592BC3C VA: 0x592BC3C
	protected UGCVFSHeader ReadVFSHeader(byte[] data) { }

	// RVA: 0x592C274 Offset: 0x592C274 VA: 0x592C274
	protected UGCVFSChunkHeader ReadIndexChunkHeader(byte[] data, int offset) { }

	// RVA: 0x592C658 Offset: 0x592C658 VA: 0x592C658
	protected byte[] getWriteBuffer(uint needSpace) { }

	[IDTag(1)]
	// RVA: 0x592C6F8 Offset: 0x592C6F8 VA: 0x592C6F8 Slot: 22
	public virtual void Dispose() { }

	[IDTag(0)]
	// RVA: 0x592C7C0 Offset: 0x592C7C0 VA: 0x592C7C0 Slot: 23
	protected virtual void Dispose(bool disposing) { }
}
