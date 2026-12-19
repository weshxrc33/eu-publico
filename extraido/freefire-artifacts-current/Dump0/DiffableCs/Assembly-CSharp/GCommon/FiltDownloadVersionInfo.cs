// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class FiltDownloadVersionInfo : DownloadVersionInfo // TypeDefIndex: 39155
{

	// Fields
	private Dictionary<string, ResVersionInfo.FileInfo> m_NoFiltFileInfos; // 0xA8

	// Methods

	// RVA: 0x720B6BC Offset: 0x720B6BC VA: 0x720B6BC
	public void .ctor(bool isRemote, ResDownloadType download_type) { }

	// RVA: 0x720B78C Offset: 0x720B78C VA: 0x720B78C Slot: 6
	protected override bool ParseFile(string content, bool from_local = false) { }

	// RVA: 0x720C588 Offset: 0x720C588 VA: 0x720C588 Slot: 10
	public override ResErrorCode SaveFileInfo(ResUpdateDownloadContext context) { }

	// RVA: 0x720D654 Offset: 0x720D654 VA: 0x720D654 Slot: 8
	public override void ClearFileInfoList() { }

	// RVA: 0x720D9F0 Offset: 0x720D9F0 VA: 0x720D9F0
	public Dictionary<string, ResVersionInfo.FileInfo> GetNoFiltInfoList() { }

	// RVA: 0x720D9F8 Offset: 0x720D9F8 VA: 0x720D9F8
	public void AddPrefiltFileInfo(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x720DA64 Offset: 0x720DA64 VA: 0x720DA64 Slot: 13
	protected virtual string[] FiltFifleInfo(string content) { }

	// RVA: 0x720BE80 Offset: 0x720BE80 VA: 0x720BE80
	private void GeneratePreFiltFileInfo(string content, bool from_local = false) { }

	// RVA: 0x720DD18 Offset: 0x720DD18 VA: 0x720DD18
	public bool FindNoFiltFileInfo(string fullName, out ResVersionInfo.FileInfo result) { }
}
