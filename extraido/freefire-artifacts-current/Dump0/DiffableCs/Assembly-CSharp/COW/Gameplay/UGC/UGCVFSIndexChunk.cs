// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCVFSIndexChunk // TypeDefIndex: 33403
{

	// Fields
	public UGCVFSChunkHeader Header; // 0x10
	public uint FileBaseInfoCount; // 0x18
	public List<UGCVFSFileBaseInfo> FileBaseInfos; // 0x20
	public uint DataChunkAvailableSpace; // 0x28
	public List<UGCVFSFileBaseInfo> DirtyForAppendFileList; // 0x30

	// Properties
	public uint NeedSpace { get; }

	// Methods

	// RVA: 0x592EEE4 Offset: 0x592EEE4 VA: 0x592EEE4
	public uint get_NeedSpace() { }

	// RVA: 0x592F104 Offset: 0x592F104 VA: 0x592F104
	public void .ctor() { }

	// RVA: 0x592F218 Offset: 0x592F218 VA: 0x592F218
	public long CalcLastFileDataEndPosition() { }

	// RVA: 0x592F384 Offset: 0x592F384 VA: 0x592F384
	public long CalcAppendFileListNeedSpace() { }

	// RVA: 0x592F4D4 Offset: 0x592F4D4 VA: 0x592F4D4
	public void SerializeWithoutHeader(UGCVFSBinarySerializer serializer) { }
}
