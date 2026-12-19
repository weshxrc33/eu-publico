// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UIHUDUGC_AvatarVaultDownloadTracker // TypeDefIndex: 19376
{

	// Fields
	private readonly List<UIHUDUGC_AvatarVaultDownloadTracker.Request> m_Requests; // 0x10

	// Methods

	// RVA: 0x2B8D4A0 Offset: 0x2B8D4A0 VA: 0x2B8D4A0
	public bool TryTrack(UIHUDUGC_WardrobeCollectionType type, List<uint> outfitIDs, List<ResourceID> needDownloadRes) { }

	// RVA: 0x2B8DD24 Offset: 0x2B8DD24 VA: 0x2B8DD24
	public int DispatchFinished(Func<List<ResourceID>, EDownloadContextState> getDownloadState) { }

	// RVA: 0x2B8DEC4 Offset: 0x2B8DEC4 VA: 0x2B8DEC4
	public bool IsTracked(List<ResourceID> needDownloadRes) { }

	// RVA: 0x2B8E014 Offset: 0x2B8E014 VA: 0x2B8E014
	public int DispatchFailed(object failedFile, HashSet<ResourceID> failedDownloadRes) { }

	// RVA: 0x2B8DC24 Offset: 0x2B8DC24 VA: 0x2B8DC24
	private static bool IsSameRequest(UIHUDUGC_AvatarVaultDownloadTracker.Request request, List<uint> outfitIDs, List<ResourceID> needDownloadRes) { }

	// RVA: -1 Offset: -1
	private static bool IsSameList<T>(List<T> left, List<T> right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D8D78 Offset: 0x79D8D78 VA: 0x79D8D78
	|-UIHUDUGC_AvatarVaultDownloadTracker.IsSameList<ResourceID>
	|
	|-RVA: 0x79D8F10 Offset: 0x79D8F10 VA: 0x79D8F10
	|-UIHUDUGC_AvatarVaultDownloadTracker.IsSameList<uint>
	|
	|-RVA: 0x79D90A0 Offset: 0x79D90A0 VA: 0x79D90A0
	|-UIHUDUGC_AvatarVaultDownloadTracker.IsSameList<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x2B8E258 Offset: 0x2B8E258 VA: 0x2B8E258
	private static bool ContainsFailedFile(UIHUDUGC_AvatarVaultDownloadTracker.Request request, object failedFile) { }

	// RVA: 0x2B8D784 Offset: 0x2B8D784 VA: 0x2B8D784
	private static HashSet<string> BuildDownloadFileNames(List<ResourceID> needDownloadRes, out bool canStartDownload, out bool allDownloaded) { }

	// RVA: 0x2B8E34C Offset: 0x2B8E34C VA: 0x2B8E34C
	private static string GetFailedFileName(object failedFile) { }

	// RVA: 0x2B8DB60 Offset: 0x2B8DB60 VA: 0x2B8DB60
	private static void DispatchResultEvent(UIHUDUGC_WardrobeCollectionType type, List<uint> outfitIDs, int statusCode) { }

	// RVA: 0x2B8E484 Offset: 0x2B8E484 VA: 0x2B8E484
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Request // TypeDefIndex: 19375
{

	// Fields
	public UIHUDUGC_WardrobeCollectionType Type; // 0x10
	public List<uint> OutfitIDs; // 0x18
	public List<ResourceID> NeedDownloadRes; // 0x20
	public HashSet<string> DownloadFileNames; // 0x28

	// Methods

	// RVA: 0x2B8DD1C Offset: 0x2B8DD1C VA: 0x2B8DD1C
	public void .ctor() { }
}
