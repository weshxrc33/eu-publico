// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class DownloadTextureReqInfo // TypeDefIndex: 39292
{

	// Fields
	public string url; // 0x10
	public string name; // 0x18
	public float targetWidth; // 0x20
	public float targetHeight; // 0x24
	public NetworkDownloadEngine.OnDowloadFinished finishedCallBack; // 0x28
	public bool needCache; // 0x30
	public NetworkDownloadEngine.OnDownloadFailed failedCallBack; // 0x38
	public bool isReadable; // 0x40
	public bool sameToLastUrl; // 0x41
	public uint endTime; // 0x44
	public bool useOriginUrl; // 0x48
	public ETextureUsageType textureType; // 0x4C

	// Methods

	// RVA: 0x72A817C Offset: 0x72A817C VA: 0x72A817C
	public void .ctor() { }
}
