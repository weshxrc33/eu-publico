// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatClanContainerController : UIChatBaseContainerController, IUIModelDataChangeObserver // TypeDefIndex: 19969
{

	// Fields
	private UIChatClanContainerView m_View; // 0xB0
	private uint m_HideLuckyBagCallID; // 0xB8

	// Methods

	// RVA: 0x2E82EC8 Offset: 0x2E82EC8 VA: 0x2E82EC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E82F74 Offset: 0x2E82F74 VA: 0x2E82F74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E832D4 Offset: 0x2E832D4 VA: 0x2E832D4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E833F0 Offset: 0x2E833F0 VA: 0x2E833F0 Slot: 56
	public override GameObject GetContentNode() { }

	// RVA: 0x2E83458 Offset: 0x2E83458 VA: 0x2E83458 Slot: 57
	public override GameObject GetEmptyNode() { }

	// RVA: 0x2E834C0 Offset: 0x2E834C0 VA: 0x2E834C0 Slot: 58
	public override UIScrollView GetMessageList() { }

	// RVA: 0x2E83528 Offset: 0x2E83528 VA: 0x2E83528 Slot: 59
	public override UITable2 GetMessageListTable2() { }

	// RVA: 0x2E83590 Offset: 0x2E83590 VA: 0x2E83590 Slot: 61
	public override void RefreshContentNode() { }

	// RVA: 0x2E83718 Offset: 0x2E83718 VA: 0x2E83718 Slot: 60
	public override void InitWidget(Transform parent) { }

	// RVA: 0x2E837C8 Offset: 0x2E837C8 VA: 0x2E837C8
	private void OnGotoSearchClanClick() { }

	// RVA: 0x2E83870 Offset: 0x2E83870 VA: 0x2E83870
	private void OnGotoLuckyBag() { }

	// RVA: 0x2E839D4 Offset: 0x2E839D4 VA: 0x2E839D4 Slot: 62
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E83A54 Offset: 0x2E83A54 VA: 0x2E83A54 Slot: 63
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E83AB8 Offset: 0x2E83AB8 VA: 0x2E83AB8
	public void .ctor() { }

	// RVA: 0x2E83AC0 Offset: 0x2E83AC0 VA: 0x2E83AC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E83AC8 Offset: 0x2E83AC8 VA: 0x2E83AC8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2E83AD0 Offset: 0x2E83AD0 VA: 0x2E83AD0
	public void <>iFixBaseProxy_InitWidget(Transform P0) { }
}
