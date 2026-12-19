// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPeriodicRankMapSelectItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 22952
{

	// Fields
	private UIRankMapSelectItemView m_View; // 0xC8
	private MapOpeningInfo m_Data; // 0xD0
	private UINewDownloadInfoController m_Downloader; // 0xD8
	protected List<ResourceID> m_NeedDownloadRes; // 0xE0
	private UIModelOptionalDownload m_ModelDownload; // 0xE8
	private UIModelMapOpeningInfo m_ModelMap; // 0xF0

	// Methods

	// RVA: 0x3D42D70 Offset: 0x3D42D70 VA: 0x3D42D70
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D42E1C Offset: 0x3D42E1C VA: 0x3D42E1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D43220 Offset: 0x3D43220 VA: 0x3D43220 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D433B8 Offset: 0x3D433B8 VA: 0x3D433B8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3D43B10 Offset: 0x3D43B10 VA: 0x3D43B10 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D44060 Offset: 0x3D44060 VA: 0x3D44060 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D43EEC Offset: 0x3D43EEC VA: 0x3D43EEC
	private void OnSelectedButtonClick() { }

	// RVA: 0x3D440EC Offset: 0x3D440EC VA: 0x3D440EC
	private void OnItemButtonClick() { }

	// RVA: 0x3D439D4 Offset: 0x3D439D4 VA: 0x3D439D4
	private void UpdateDownloadList() { }

	// RVA: 0x3D43D2C Offset: 0x3D43D2C VA: 0x3D43D2C
	private void RefreshDownloader(object[] data) { }

	// RVA: 0x3D443A8 Offset: 0x3D443A8 VA: 0x3D443A8
	private void MapPanelVisibilityChanged(UiOpenmappanelContext ctx) { }

	// RVA: 0x3D444E8 Offset: 0x3D444E8 VA: 0x3D444E8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3D44574 Offset: 0x3D44574 VA: 0x3D44574
	private void <SetViewData>b__9_0() { }

	// RVA: 0x3D44854 Offset: 0x3D44854 VA: 0x3D44854
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D4485C Offset: 0x3D4485C VA: 0x3D4485C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
