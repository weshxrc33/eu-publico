// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DownloadInfoGroup // TypeDefIndex: 26691
{

	// Fields
	public uint optionalReDefTypeId; // 0x10
	public EDownloadContextState ShowState; // 0x14
	public List<TagDownloadInfo> downloadInfoList; // 0x18
	public bool CotainRecommend; // 0x20
	public float downloadedSize; // 0x24
	public float TotalSize; // 0x28
	public float TotalZipSize; // 0x2C
	public int DownloadedCount; // 0x30
	public int TotalCount; // 0x34

	// Methods

	// RVA: 0x4B829BC Offset: 0x4B829BC VA: 0x4B829BC
	public void InitData() { }

	// RVA: 0x4B82D28 Offset: 0x4B82D28 VA: 0x4B82D28 Slot: 4
	public virtual float GetDownloadedSize() { }

	// RVA: 0x4B82FBC Offset: 0x4B82FBC VA: 0x4B82FBC
	public float GetDeletedStateDownloadedSize() { }

	// RVA: 0x4B83138 Offset: 0x4B83138 VA: 0x4B83138
	public float GetTotalZipSize() { }

	// RVA: 0x4B82C94 Offset: 0x4B82C94 VA: 0x4B82C94
	public static EDownloadContextState GetShowPriorityState(EDownloadContextState currentState, EDownloadContextState itemState) { }

	// RVA: 0x4B83300 Offset: 0x4B83300 VA: 0x4B83300
	public void .ctor() { }
}
