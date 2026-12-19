// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCDownloadResourceInfo // TypeDefIndex: 33036
{

	// Fields
	public UGCResourceForGameData.PackageOrABFileInfo FileInfo; // 0x10
	public UnityWebRequest WWW; // 0x18
	public string FileName; // 0x20
	public float TotalTimeout; // 0x28
	public float ConnectionTimeout; // 0x2C
	public float NoProgressTimeout; // 0x30
	public EventLogger.EventTypeUGCLoadingGameDataDownload LogInfo; // 0x38

	// Properties
	public bool IgnoreDownloading { get; }

	// Methods

	// RVA: 0x5814224 Offset: 0x5814224 VA: 0x5814224
	public bool get_IgnoreDownloading() { }

	// RVA: 0x5813F84 Offset: 0x5813F84 VA: 0x5813F84
	public void SendLogInfo() { }

	// RVA: 0x581428C Offset: 0x581428C VA: 0x581428C
	public void ClearLogInfo() { }

	// RVA: 0x5814328 Offset: 0x5814328 VA: 0x5814328
	public void .ctor() { }
}
