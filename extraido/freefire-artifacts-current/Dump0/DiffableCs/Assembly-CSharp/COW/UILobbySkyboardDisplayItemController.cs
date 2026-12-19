// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbySkyboardDisplayItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 16891
{

	// Fields
	private UILobbySkyboardDisplayItemView m_View; // 0xC8
	private UIModelSkyboardDisplay m_Model; // 0xD0
	private UIModelOptionalDownload m_OptionalDownloadModel; // 0xD8
	private SkyboardBaseInfo m_skyboardInfo; // 0xE0
	private UINewDownloadInfoController m_Downloader; // 0xE8
	private List<ResourceID> m_NeedDownloadList; // 0xF0
	private bool m_LastABReady; // 0xF8
	private bool m_LastIconAbReady; // 0xF9

	// Methods

	// RVA: 0x1F90674 Offset: 0x1F90674 VA: 0x1F90674
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F90720 Offset: 0x1F90720 VA: 0x1F90720 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F90BF8 Offset: 0x1F90BF8 VA: 0x1F90BF8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F90DD0 Offset: 0x1F90DD0 VA: 0x1F90DD0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1F915F8 Offset: 0x1F915F8 VA: 0x1F915F8
	private void RefreshDownloadState(bool isAbReady) { }

	// RVA: 0x1F91754 Offset: 0x1F91754 VA: 0x1F91754 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F91958 Offset: 0x1F91958 VA: 0x1F91958 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F91220 Offset: 0x1F91220 VA: 0x1F91220
	private void SetQualityBG(uint quality) { }

	// RVA: 0x1F919E4 Offset: 0x1F919E4 VA: 0x1F919E4
	private void RemoveSkyboard() { }

	// RVA: 0x1F91A58 Offset: 0x1F91A58 VA: 0x1F91A58
	private void ChangeSkyboard(UiHdChangeLobbySkyboardContext ctx) { }

	// RVA: 0x1F91BF0 Offset: 0x1F91BF0 VA: 0x1F91BF0
	private void OnButtonItemClicked() { }

	// RVA: 0x1F91E5C Offset: 0x1F91E5C VA: 0x1F91E5C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x1F920EC Offset: 0x1F920EC VA: 0x1F920EC Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x1F9216C Offset: 0x1F9216C VA: 0x1F9216C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F92200 Offset: 0x1F92200 VA: 0x1F92200
	private void <SetViewData>b__11_0() { }

	[CompilerGenerated]
	// RVA: 0x1F92334 Offset: 0x1F92334 VA: 0x1F92334
	private void <ChangeSkyboard>b__17_0() { }

	// RVA: 0x1F92488 Offset: 0x1F92488 VA: 0x1F92488
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F92490 Offset: 0x1F92490 VA: 0x1F92490
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1F92498 Offset: 0x1F92498 VA: 0x1F92498
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x1F924A0 Offset: 0x1F924A0 VA: 0x1F924A0
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
