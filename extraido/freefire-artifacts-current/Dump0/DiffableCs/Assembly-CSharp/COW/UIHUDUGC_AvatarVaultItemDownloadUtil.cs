// Dll : Assembly-CSharp.dll
// Namespace: COW
internal static class UIHUDUGC_AvatarVaultItemDownloadUtil // TypeDefIndex: 19380
{

	// Fields
	private const int ITEM_DOWNLOAD_CTRL_SIZE = 60;

	// Methods

	// RVA: 0x2B8E518 Offset: 0x2B8E518 VA: 0x2B8E518
	public static void Refresh(UIBaseController itemController, UINewVaultItemViewData data, ref UINewDownloadInfoController downloadCtrl, List<ResourceID> needDownloadResList, Func<UINewDownloadInfoController> createDownloadCtrl, Action onClick) { }

	// RVA: 0x2B8F06C Offset: 0x2B8F06C VA: 0x2B8F06C
	public static void OnItemDownloadClick(UIBaseController itemController, UINewVaultItemViewData data, UINewDownloadInfoController downloadCtrl, List<ResourceID> needDownloadResList) { }

	// RVA: 0x2B8F2D0 Offset: 0x2B8F2D0 VA: 0x2B8F2D0
	public static bool CanStartDownload(UINewDownloadInfoController downloadCtrl) { }

	// RVA: 0x2B8F3B8 Offset: 0x2B8F3B8 VA: 0x2B8F3B8
	public static bool RecordWardrobeResourceDownloadRequest(UIBaseController itemController, UINewVaultItemViewData data, UINewDownloadInfoController downloadCtrl, List<ResourceID> needDownloadResList) { }

	// RVA: 0x2B8EC9C Offset: 0x2B8EC9C VA: 0x2B8EC9C
	private static UIHUDUGC_AvatarVaultController FindAvatarVaultController(UIBaseController itemController) { }

	// RVA: 0x2B8EA30 Offset: 0x2B8EA30 VA: 0x2B8EA30
	private static void Hide(UINewDownloadInfoController downloadCtrl) { }

	// RVA: 0x2B8EBF0 Offset: 0x2B8EBF0 VA: 0x2B8EBF0
	private static bool ShouldShowDownloadCtrl(List<ResourceID> needDownloadResList) { }

	[IDTag(1)]
	// RVA: 0x2B8F758 Offset: 0x2B8F758 VA: 0x2B8F758
	public static void FindNeedDownloadRes(uint itemID, UIModelNewVault.eSecondTab secondTab, List<ResourceID> needDownloadResList) { }

	[IDTag(0)]
	// RVA: 0x2B8EB24 Offset: 0x2B8EB24 VA: 0x2B8EB24
	public static void FindNeedDownloadRes(UINewVaultItemViewData data, List<ResourceID> needDownloadResList) { }

	// RVA: 0x2B8FA70 Offset: 0x2B8FA70 VA: 0x2B8FA70
	public static List<uint> BuildOutfitIDs(UINewVaultItemViewData data) { }

	[IDTag(1)]
	// RVA: 0x2B8FF40 Offset: 0x2B8FF40 VA: 0x2B8FF40
	public static uint GetDownloadItemID(uint itemID, UIModelNewVault.eSecondTab secondTab) { }

	[IDTag(0)]
	// RVA: 0x2B8F890 Offset: 0x2B8F890 VA: 0x2B8F890
	private static uint GetDownloadItemID(UINewVaultItemViewData data) { }

	// RVA: 0x2B8FBC8 Offset: 0x2B8FBC8 VA: 0x2B8FBC8
	private static uint GetClothesSetID(UINewVaultItemViewData data) { }
}
