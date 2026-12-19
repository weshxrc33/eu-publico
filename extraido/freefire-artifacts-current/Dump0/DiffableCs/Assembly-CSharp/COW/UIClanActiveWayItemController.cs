// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanActiveWayItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20032
{

	// Fields
	private UIClanActiveWayItemView m_View; // 0xB0
	private ClanActiveWay m_ClanActiveWay; // 0xB8
	private UIModelClanWarV2 m_ModelClanWar; // 0xC0
	private UIModelClan m_ModelClan; // 0xC8
	private UIModelBooyahPass m_ModelBooyahPass; // 0xD0
	private ClanActiveShowDesc m_ClanActiveShowDesc; // 0xD8

	// Methods

	// RVA: 0x2EC90E8 Offset: 0x2EC90E8 VA: 0x2EC90E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EC9194 Offset: 0x2EC9194 VA: 0x2EC9194 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EC952C Offset: 0x2EC952C VA: 0x2EC952C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2EC9590 Offset: 0x2EC9590 VA: 0x2EC9590
	public void SetViewData(ClanActiveWay clanActiveWay, ClanActiveShowDesc desc) { }

	// RVA: 0x2EC9620 Offset: 0x2EC9620 VA: 0x2EC9620
	public void RefreshShowInfo() { }

	// RVA: 0x2ECADF8 Offset: 0x2ECADF8 VA: 0x2ECADF8
	private void OnGotoBtnClick() { }

	// RVA: 0x2EC9824 Offset: 0x2EC9824 VA: 0x2EC9824
	private void RefreshPlayWithClanMemberInfo() { }

	// RVA: 0x2EC9A9C Offset: 0x2EC9A9C VA: 0x2EC9A9C
	private void RefreshDailyMissionInfo() { }

	// RVA: 0x2EC9E48 Offset: 0x2EC9E48 VA: 0x2EC9E48
	private void RefreshClanWarInfo() { }

	// RVA: 0x2ECAAC8 Offset: 0x2ECAAC8 VA: 0x2ECAAC8
	private void RefreshStoreInfo() { }

	// RVA: 0x2ECB274 Offset: 0x2ECB274 VA: 0x2ECB274
	private void GotoClanWar() { }

	// RVA: 0x2ECB460 Offset: 0x2ECB460 VA: 0x2ECB460
	private void OnGotoStoreBtnClick() { }

	// RVA: 0x2ECB5F8 Offset: 0x2ECB5F8 VA: 0x2ECB5F8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2ECB6E4 Offset: 0x2ECB6E4 VA: 0x2ECB6E4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2ECB918 Offset: 0x2ECB918 VA: 0x2ECB918
	public void .ctor() { }

	// RVA: 0x2ECB9CC Offset: 0x2ECB9CC VA: 0x2ECB9CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2ECB9D4 Offset: 0x2ECB9D4 VA: 0x2ECB9D4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
