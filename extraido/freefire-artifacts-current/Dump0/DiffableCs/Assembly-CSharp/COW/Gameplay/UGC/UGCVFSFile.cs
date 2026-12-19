// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCVFSFile : UGCVFSBase // TypeDefIndex: 33409
{

	// Fields
	private string _filePath; // 0x68
	private UGCVFSIOManager _ioManager; // 0x70
	private UGCVFSFile m_tempSrcVFS; // 0x78
	private Action<int, int, int> m_tempSaveAsCallback; // 0x80
	private int m_nTempSaveAsIndex; // 0x88
	private List<UGCVFSFile.PairCpyFileBaseInfo> m_tempNeedAsyncReadAndSaveAsList; // 0x90

	// Properties
	public string FilePath { get; }

	// Methods

	// RVA: 0x592F758 Offset: 0x592F758 VA: 0x592F758
	public string get_FilePath() { }

	// RVA: 0x591D884 Offset: 0x591D884 VA: 0x591D884
	public void .ctor(string filePath, UGCVFSIOManager ioManager) { }

	// RVA: 0x591D94C Offset: 0x591D94C VA: 0x591D94C
	public bool Load() { }

	// RVA: 0x592F9C4 Offset: 0x592F9C4 VA: 0x592F9C4
	public void Compact(Action<int, int, int> callback) { }

	// RVA: 0x5930450 Offset: 0x5930450 VA: 0x5930450
	private void writeChunkWithAppend(UGCVFSIndexChunk indexChunk, List<UGCVFSFileBaseInfo> appendFileList) { }

	// RVA: 0x5930CDC Offset: 0x5930CDC VA: 0x5930CDC
	private long calculateAppendPosition() { }

	// RVA: 0x5931090 Offset: 0x5931090 VA: 0x5931090
	private bool saveDirty() { }

	// RVA: 0x5932ADC Offset: 0x5932ADC VA: 0x5932ADC
	public void Save() { }

	// RVA: 0x592FB20 Offset: 0x592FB20 VA: 0x592FB20
	public void SaveAs(string filePath, Action<int, int, int> callback) { }

	// RVA: 0x5932CD8 Offset: 0x5932CD8 VA: 0x5932CD8
	private void onSaveAsFinished(bool success) { }

	// RVA: 0x5932F50 Offset: 0x5932F50 VA: 0x5932F50
	private void _NextAsyncReadAndSaveAs() { }

	// RVA: 0x592F7B8 Offset: 0x592F7B8 VA: 0x592F7B8
	public void InitializeNewVFSFile() { }

	// RVA: 0x5933100 Offset: 0x5933100 VA: 0x5933100 Slot: 5
	protected override string GetDataIdentifier() { }

	// RVA: 0x5933160 Offset: 0x5933160 VA: 0x5933160 Slot: 6
	protected override void ReadHeader() { }

	// RVA: 0x5933294 Offset: 0x5933294 VA: 0x5933294 Slot: 7
	protected override UGCVFSIndexChunk ReadIndexChunk(long position) { }

	// RVA: 0x5933540 Offset: 0x5933540 VA: 0x5933540 Slot: 9
	protected override long GetEndOfFilePosition() { }

	// RVA: 0x59335EC Offset: 0x59335EC VA: 0x59335EC Slot: 8
	protected override bool WriteDataToFile(long position, byte[] data, int offsetData = 0, int lengthData = -1) { }

	// RVA: 0x59321D8 Offset: 0x59321D8 VA: 0x59321D8
	private bool IsSingleResourceVFS() { }

	// RVA: 0x5932468 Offset: 0x5932468 VA: 0x5932468
	private bool RewriteSingleResource(UGCVFSFileBaseInfo resourceInfo) { }

	// RVA: 0x593071C Offset: 0x593071C VA: 0x593071C
	private uint WriteIndexChunk(long position, UGCVFSIndexChunk chunk) { }

	// RVA: 0x59309C8 Offset: 0x59309C8 VA: 0x59309C8
	private uint WriteChunkHeader(long position, UGCVFSChunkHeader header) { }

	// RVA: 0x5930D44 Offset: 0x5930D44 VA: 0x5930D44
	private UGCVFSIndexChunk GetLastIndexChunk() { }

	// RVA: 0x59336A0 Offset: 0x59336A0 VA: 0x59336A0 Slot: 10
	protected override bool WriteVFSHeader() { }

	// RVA: 0x59338CC Offset: 0x59338CC VA: 0x59338CC Slot: 20
	protected override void ReadResourceDataAsync(UGCVFSFileBaseInfo resourceInfo, Action<byte[], Exception> callback) { }

	// RVA: 0x5933A38 Offset: 0x5933A38 VA: 0x5933A38 Slot: 21
	protected override byte[] ReadResourceData(UGCVFSFileBaseInfo resourceInfo) { }

	// RVA: 0x5932784 Offset: 0x5932784 VA: 0x5932784
	private UGCVFSIndexChunk FindResourceIndexChunk(string resourceUUID, out UGCVFSFileBaseInfo originFileBaseInfo) { }

	// RVA: 0x5932898 Offset: 0x5932898 VA: 0x5932898
	private bool HasEnoughSpace(UGCVFSIndexChunk chunk, UGCVFSFileBaseInfo newFileInfo, UGCVFSFileBaseInfo originFileBaseInfo) { }

	[IDTag(0)]
	// RVA: 0x5933B68 Offset: 0x5933B68 VA: 0x5933B68
	public void Dispose() { }

	[IDTag(1)]
	// RVA: 0x5933C30 Offset: 0x5933C30 VA: 0x5933C30 Slot: 23
	protected override void Dispose(bool disposing) { }

	// RVA: 0x5933CF4 Offset: 0x5933CF4 VA: 0x5933CF4
	public void <>iFixBaseProxy_Dispose(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESaveAsStatus // TypeDefIndex: 33405
{

	// Fields
	public int value__; // 0x0
	public const UGCVFSFile.ESaveAsStatus saving = 0;
	public const UGCVFSFile.ESaveAsStatus success = 1;
	public const UGCVFSFile.ESaveAsStatus fail = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PairCpyFileBaseInfo // TypeDefIndex: 33406
{

	// Fields
	public UGCVFSFileBaseInfo src; // 0x10
	public UGCVFSFileBaseInfo dst; // 0x18

	// Methods

	// RVA: 0x5933EE8 Offset: 0x5933EE8 VA: 0x5933EE8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class DCHGKGBJNPB // TypeDefIndex: 33407
{

	// Fields
	public UGCVFSFile GNOIJAKDDPN; // 0x10
	public UGCVFSFileBaseInfo IKNMMDLKPJG; // 0x18

	// Methods

	// RVA: 0x5933EF0 Offset: 0x5933EF0 VA: 0x5933EF0
	public void .ctor() { }

	// RVA: 0x5933EF8 Offset: 0x5933EF8 VA: 0x5933EF8
	internal void COFKAHGAPDO(byte[] HBIIEJDPHNF, int HHFFAAOGFMO, int EBDNNAFDHOD, Exception CDDJHMBFOPB) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PBIPJKAJFEC // TypeDefIndex: 33408
{

	// Fields
	public Action<byte[], Exception> PKDILIFGKIM; // 0x10
	public UGCVFSFileBaseInfo GFKPFIFMCHF; // 0x18
	public UGCVFSFile GNOIJAKDDPN; // 0x20

	// Methods

	// RVA: 0x5934014 Offset: 0x5934014 VA: 0x5934014
	public void .ctor() { }

	// RVA: 0x593401C Offset: 0x593401C VA: 0x593401C
	internal void KAMFFKMDOKI(byte[] HBIIEJDPHNF, int HHFFAAOGFMO, int EBDNNAFDHOD, Exception CDDJHMBFOPB) { }
}
