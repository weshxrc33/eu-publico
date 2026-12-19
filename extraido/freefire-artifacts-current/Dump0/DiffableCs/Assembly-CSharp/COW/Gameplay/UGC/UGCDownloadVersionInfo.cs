// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCDownloadVersionInfo : DownloadVersionInfo // TypeDefIndex: 33049
{

	// Fields
	protected Dictionary<string, ResVersionInfo.FileInfo> m_TempFileInfosToAdd; // 0xA8
	protected Dictionary<string, ResVersionInfo.FileInfo> m_TempFullFileInfos; // 0xB0

	// Methods

	// RVA: 0x5825578 Offset: 0x5825578 VA: 0x5825578
	public void .ctor(bool isRemote, ResDownloadType download_type, bool isDynamicProduce = false, bool canSaveFilesWithoutFiles = false) { }

	// RVA: 0x5827A20 Offset: 0x5827A20 VA: 0x5827A20 Slot: 7
	public override Dictionary<string, ResVersionInfo.FileInfo> GetFileInfoList() { }

	// RVA: 0x5827EDC Offset: 0x5827EDC VA: 0x5827EDC Slot: 9
	public override bool FindFileInfo(string fullName, out ResVersionInfo.FileInfo result) { }

	// RVA: 0x5826740 Offset: 0x5826740 VA: 0x5826740
	public void RequestAddFileInfo(List<ResVersionInfo.FileInfo> fileInfos) { }

	// RVA: 0x58280F4 Offset: 0x58280F4 VA: 0x58280F4 Slot: 11
	protected override string FileInfoToString(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x5828720 Offset: 0x5828720 VA: 0x5828720 Slot: 12
	protected override void FileInfoToStringBuilder(ResVersionInfo.FileInfo fileInfo, ref StringBuilder sb) { }

	// RVA: 0x5828B4C Offset: 0x5828B4C VA: 0x5828B4C Slot: 5
	protected override bool ProcessFileInfoExtra(ResVersionInfo.FileInfo fileInfo, MutableString infoStr, uint index) { }

	// RVA: 0x5828CF0 Offset: 0x5828CF0 VA: 0x5828CF0 Slot: 4
	protected override void ParseFileNormalExtra(ResVersionInfo.FileInfo fileInfo, string[] items) { }

	// RVA: 0x5826A70 Offset: 0x5826A70 VA: 0x5826A70
	public void UpdateAddFileInfo() { }

	// RVA: 0x5826E50 Offset: 0x5826E50 VA: 0x5826E50
	public void RemoveFileInfo(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x58257CC Offset: 0x58257CC VA: 0x58257CC
	public void RemoveNotReadyFileInfos(string filePath) { }

	// RVA: 0x58270BC Offset: 0x58270BC VA: 0x58270BC
	public void RemoveTagFilePair(uint tag, ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x5828EC0 Offset: 0x5828EC0 VA: 0x5828EC0
	public Dictionary<string, ResVersionInfo.FileInfo> <>iFixBaseProxy_GetFileInfoList() { }

	// RVA: 0x5828EC8 Offset: 0x5828EC8 VA: 0x5828EC8
	public bool <>iFixBaseProxy_FindFileInfo(string P0, out ResVersionInfo.FileInfo P1) { }

	// RVA: 0x5828ED0 Offset: 0x5828ED0 VA: 0x5828ED0
	public string <>iFixBaseProxy_FileInfoToString(ResVersionInfo.FileInfo P0) { }

	// RVA: 0x5828ED8 Offset: 0x5828ED8 VA: 0x5828ED8
	public void <>iFixBaseProxy_FileInfoToStringBuilder(ResVersionInfo.FileInfo P0, ref StringBuilder P1) { }

	// RVA: 0x5828EE0 Offset: 0x5828EE0 VA: 0x5828EE0
	public bool <>iFixBaseProxy_ProcessFileInfoExtra(ResVersionInfo.FileInfo P0, MutableString P1, uint P2) { }

	// RVA: 0x5828EE8 Offset: 0x5828EE8 VA: 0x5828EE8
	public void <>iFixBaseProxy_ParseFileNormalExtra(ResVersionInfo.FileInfo P0, string[] P1) { }
}
