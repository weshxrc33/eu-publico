// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyVehicleDisplayItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 16895
{

	// Fields
	private UILobbyVehicleDisplayItemView m_View; // 0xC8
	private UIModelVehicleDisplay m_Model; // 0xD0
	private UIModelOptionalDownload m_optionalDownloadModel; // 0xD8
	private VehicleSkinBaseInfo m_Info; // 0xE0
	private UINewDownloadInfoController m_Downloader; // 0xE8
	private List<ResourceID> m_NeedDownloadList; // 0xF0
	private bool m_LastAbReadyState; // 0xF8
	private bool m_LastIconAbReadyState; // 0xF9

	// Methods

	// RVA: 0x1F95910 Offset: 0x1F95910 VA: 0x1F95910
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F959BC Offset: 0x1F959BC VA: 0x1F959BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F95DE4 Offset: 0x1F95DE4 VA: 0x1F95DE4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1F96634 Offset: 0x1F96634 VA: 0x1F96634
	private void RefreshDownloadState(bool isAbReady) { }

	// RVA: 0x1F96794 Offset: 0x1F96794 VA: 0x1F96794 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F969D4 Offset: 0x1F969D4 VA: 0x1F969D4 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F9625C Offset: 0x1F9625C VA: 0x1F9625C
	private void SetQualityBG(uint quality) { }

	// RVA: 0x1F96A60 Offset: 0x1F96A60 VA: 0x1F96A60
	private void OnButtonClicked() { }

	// RVA: 0x1F96CCC Offset: 0x1F96CCC VA: 0x1F96CCC Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x1F96F34 Offset: 0x1F96F34 VA: 0x1F96F34 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x1F96FB4 Offset: 0x1F96FB4 VA: 0x1F96FB4
	private void RemoveVehicle() { }

	// RVA: 0x1F97028 Offset: 0x1F97028 VA: 0x1F97028
	private void ChangeVehicle(VehicleSkinData ctx) { }

	// RVA: 0x1F971A8 Offset: 0x1F971A8 VA: 0x1F971A8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F9723C Offset: 0x1F9723C VA: 0x1F9723C
	private void <SetViewData>b__10_0() { }

	[CompilerGenerated]
	// RVA: 0x1F97370 Offset: 0x1F97370 VA: 0x1F97370
	private void <ChangeVehicle>b__19_0() { }

	// RVA: 0x1F974C4 Offset: 0x1F974C4 VA: 0x1F974C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F974CC Offset: 0x1F974CC VA: 0x1F974CC
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x1F974D4 Offset: 0x1F974D4 VA: 0x1F974D4
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
