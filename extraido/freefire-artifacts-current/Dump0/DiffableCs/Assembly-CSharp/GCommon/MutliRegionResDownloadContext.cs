// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class MutliRegionResDownloadContext : ResUpdateDownloadContext // TypeDefIndex: 39209
{

	// Fields
	protected string DownloadRegion; // 0x190

	// Methods

	// RVA: 0x723FA8C Offset: 0x723FA8C VA: 0x723FA8C
	public void .ctor(ResUpdateDownloadEngine owned_engine, ResDownloadType type, int maxLoaderCountSimultaneously, string lockRegion) { }

	// RVA: 0x723FAC0 Offset: 0x723FAC0 VA: 0x723FAC0 Slot: 23
	protected override void onVersionChecked() { }

	// RVA: 0x723FAF8 Offset: 0x723FAF8 VA: 0x723FAF8 Slot: 16
	protected override void InitLoginDownloadFileinfo() { }

	// RVA: 0x723FAFC Offset: 0x723FAFC VA: 0x723FAFC
	public void RebuildLoginDownloadFromConfig() { }

	// RVA: 0x723FDF8 Offset: 0x723FDF8 VA: 0x723FDF8
	public bool HasLoginDownloadFile() { }

	// RVA: 0x723FE58 Offset: 0x723FE58 VA: 0x723FE58
	public void CopyMissingLoginDownloadTagFiles(Dictionary<uint, List<ResVersionInfo.FileInfo>> result) { }

	// RVA: 0x723FB68 Offset: 0x723FB68 VA: 0x723FB68
	public void CheckMultiRegionDownloadResList() { }

	// RVA: 0x7240428 Offset: 0x7240428 VA: 0x7240428
	private bool IsInDownloadPeriod(long serverTime, string startTime, string endTime) { }

	// RVA: 0x7240614 Offset: 0x7240614 VA: 0x7240614
	private bool TryConfigTimeToUnixSeconds(string timeText, out long timeStamp) { }

	// RVA: 0x7240564 Offset: 0x7240564 VA: 0x7240564
	private void AddMapRegionDLCToLoginList(ResourceID resourceID) { }

	// RVA: 0x7240818 Offset: 0x7240818 VA: 0x7240818
	private void AddLoginFileByAbName(string abName) { }
}
