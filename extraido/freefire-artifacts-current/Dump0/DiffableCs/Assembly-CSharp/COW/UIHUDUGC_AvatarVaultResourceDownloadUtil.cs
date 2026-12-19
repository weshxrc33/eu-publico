// Dll : Assembly-CSharp.dll
// Namespace: COW
internal static class UIHUDUGC_AvatarVaultResourceDownloadUtil // TypeDefIndex: 19384
{

	// Methods

	// RVA: 0x2B92A20 Offset: 0x2B92A20 VA: 0x2B92A20
	public static bool IsApiInputAllowed(UIModelUGCResourceSelect.ETableType resType, uint resourceID, KEBLOFMKGJK bridge) { }

	// RVA: 0x2B92C14 Offset: 0x2B92C14 VA: 0x2B92C14
	public static bool IsResourceAllowed(UIModelUGCResourceSelect.ETableType resType, uint resourceID) { }

	// RVA: 0x2B92AC0 Offset: 0x2B92AC0 VA: 0x2B92AC0
	private static bool IsWhitelistedResource(UIModelUGCResourceSelect.ETableType resType, uint resourceID, KEBLOFMKGJK bridge) { }

	[IDTag(1)]
	// RVA: 0x2B8F808 Offset: 0x2B8F808 VA: 0x2B8F808
	public static void FindNeedDownloadRes(uint itemID, UIModelNewVault.eSecondTab secondTab, List<ResourceID> needDownloadResList) { }

	[IDTag(0)]
	// RVA: 0x2B8F9B8 Offset: 0x2B8F9B8 VA: 0x2B8F9B8
	public static void FindNeedDownloadRes(uint itemID, List<ResourceID> needDownloadResList) { }

	[IDTag(2)]
	// RVA: 0x2B92E5C Offset: 0x2B92E5C VA: 0x2B92E5C
	public static void FindNeedDownloadRes(List<uint> outfitIDs, List<ResourceID> needDownloadResList) { }

	// RVA: 0x2B8F4E8 Offset: 0x2B8F4E8 VA: 0x2B8F4E8
	public static EDownloadContextState GetDownloadState(List<ResourceID> needDownloadRes, UIModelOptionalDownload modelOptionalDownload) { }

	// RVA: 0x2B8EDEC Offset: 0x2B8EDEC VA: 0x2B8EDEC
	public static List<ResVersionInfo.FileInfo> GetDownloadDisplayFileInfos(List<ResourceID> needDownloadRes, bool requestTracked, UIModelOptionalDownload modelOptionalDownload) { }

	[IDTag(1)]
	// RVA: 0x2B93104 Offset: 0x2B93104 VA: 0x2B93104
	public static bool IsValidOutfitID(uint outfitID) { }

	// RVA: 0x2B93168 Offset: 0x2B93168 VA: 0x2B93168
	public static bool IsValidCollectionType(int type) { }

	[IDTag(0)]
	// RVA: 0x2B877A0 Offset: 0x2B877A0 VA: 0x2B877A0
	public static bool IsValidOutfitID(uint outfitID, UIHUDUGC_WardrobeCollectionType type) { }

	// RVA: 0x2B8FFAC Offset: 0x2B8FFAC VA: 0x2B8FFAC
	public static uint GetDownloadItemID(uint itemID, UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B92D1C Offset: 0x2B92D1C VA: 0x2B92D1C
	private static void AddNeedDownloadRes(uint itemID, List<ResourceID> needDownloadResList) { }

	// RVA: 0x2B931D0 Offset: 0x2B931D0 VA: 0x2B931D0
	private static void AddItemNeedDownloadRes(uint itemID, List<ResourceID> needDownloadResList) { }

	// RVA: 0x2B92F58 Offset: 0x2B92F58 VA: 0x2B92F58
	private static EDownloadContextState GetFileDownloadState(ResVersionInfo.FileInfo fileInfo) { }
}
