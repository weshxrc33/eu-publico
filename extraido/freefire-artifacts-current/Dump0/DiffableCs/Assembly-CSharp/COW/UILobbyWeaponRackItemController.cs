// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyWeaponRackItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 22621
{

	// Fields
	private UILobbyWeaponRackItemView m_View; // 0xC8
	private WeaponItemData m_Itemdata; // 0xD0
	private bool m_ABReady; // 0xD8
	private List<ResourceID> m_NeedDownloadList; // 0xE0
	private UINewDownloadInfoController m_Downloader; // 0xE8

	// Methods

	// RVA: 0x3BCD2F8 Offset: 0x3BCD2F8 VA: 0x3BCD2F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BCD3A4 Offset: 0x3BCD3A4 VA: 0x3BCD3A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BCD728 Offset: 0x3BCD728 VA: 0x3BCD728 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3BCD7EC Offset: 0x3BCD7EC VA: 0x3BCD7EC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3BCE2F4 Offset: 0x3BCE2F4 VA: 0x3BCE2F4
	private void RefreshDownloadState(bool isAbReady) { }

	// RVA: 0x3BCDF1C Offset: 0x3BCDF1C VA: 0x3BCDF1C
	private void SetQualityBG(uint Quality) { }

	// RVA: 0x3BCE3FC Offset: 0x3BCE3FC VA: 0x3BCE3FC
	private void OnButtonClicked() { }

	// RVA: 0x3BCE604 Offset: 0x3BCE604 VA: 0x3BCE604 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3BCE684 Offset: 0x3BCE684 VA: 0x3BCE684 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3BCE704 Offset: 0x3BCE704 VA: 0x3BCE704 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3BCE9E8 Offset: 0x3BCE9E8 VA: 0x3BCE9E8 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3BCEAA4 Offset: 0x3BCEAA4 VA: 0x3BCEAA4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3BCEB30 Offset: 0x3BCEB30 VA: 0x3BCEB30
	private void <SetViewData>b__8_2() { }

	[CompilerGenerated]
	// RVA: 0x3BCEC6C Offset: 0x3BCEC6C VA: 0x3BCEC6C
	private void <SetViewData>b__8_1() { }

	[CompilerGenerated]
	// RVA: 0x3BCED2C Offset: 0x3BCED2C VA: 0x3BCED2C
	private bool <SetViewData>b__8_0(uint x) { }

	[CompilerGenerated]
	// RVA: 0x3BCED64 Offset: 0x3BCED64 VA: 0x3BCED64
	private bool <OnDataChanged>b__14_0(uint x) { }

	// RVA: 0x3BCED9C Offset: 0x3BCED9C VA: 0x3BCED9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3BCEDA4 Offset: 0x3BCEDA4 VA: 0x3BCEDA4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3BCEDAC Offset: 0x3BCEDAC VA: 0x3BCEDAC
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3BCEDB4 Offset: 0x3BCEDB4 VA: 0x3BCEDB4
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
