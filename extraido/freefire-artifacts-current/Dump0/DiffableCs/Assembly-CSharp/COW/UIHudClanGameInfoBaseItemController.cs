// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudClanGameInfoBaseItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21228
{

	// Fields
	private UIHudClanGameInfoBaseItemView m_View; // 0xB0
	private ClanWarInGameItemInfo m_Info; // 0xB8
	private UIModelClanWarV2 m_ModelClanWarV2; // 0xC0
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xC8

	// Methods

	// RVA: 0x346F868 Offset: 0x346F868 VA: 0x346F868
	public static ResourceID GetResourceID() { }

	// RVA: 0x346F914 Offset: 0x346F914 VA: 0x346F914 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x346FABC Offset: 0x346FABC VA: 0x346FABC
	protected void RefreshClanBg() { }

	// RVA: 0x346FC80 Offset: 0x346FC80 VA: 0x346FC80
	protected void RefreshRankList() { }

	// RVA: 0x34702E4 Offset: 0x34702E4 VA: 0x34702E4 Slot: 58
	public virtual void RefreshView(object data, int index) { }

	// RVA: 0x3470F04 Offset: 0x3470F04 VA: 0x3470F04 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3470F68 Offset: 0x3470F68 VA: 0x3470F68 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3470FCC Offset: 0x3470FCC VA: 0x3470FCC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3471030 Offset: 0x3471030 VA: 0x3471030 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x34710F0 Offset: 0x34710F0 VA: 0x34710F0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x347117C Offset: 0x347117C VA: 0x347117C
	public void .ctor() { }

	// RVA: 0x3471204 Offset: 0x3471204 VA: 0x3471204
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x347120C Offset: 0x347120C VA: 0x347120C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3471214 Offset: 0x3471214 VA: 0x3471214
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x347121C Offset: 0x347121C VA: 0x347121C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
