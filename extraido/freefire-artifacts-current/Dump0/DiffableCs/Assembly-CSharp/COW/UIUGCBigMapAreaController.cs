// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCBigMapAreaController : UIPopupWindowController // TypeDefIndex: 23649
{

	// Fields
	private UIUGCParadiseRegionView m_View; // 0xF0
	private List<WorkShopEditAreaConfigData> m_AreaData; // 0xF8
	private List<UIUGCBigMapAreaItemController> m_ItemControllerList; // 0x100
	public Action OnAreaAppyClick; // 0x108
	private uint m_AreaID; // 0x110

	// Properties
	public uint AreaID { get; }

	// Methods

	// RVA: 0x4071518 Offset: 0x4071518 VA: 0x4071518
	public uint get_AreaID() { }

	// RVA: 0x4071578 Offset: 0x4071578 VA: 0x4071578
	public static ResourceID GetResourceID() { }

	// RVA: 0x4071624 Offset: 0x4071624 VA: 0x4071624 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40718F8 Offset: 0x40718F8 VA: 0x40718F8
	public void GenerateRegion(uint mapId) { }

	// RVA: 0x4072434 Offset: 0x4072434 VA: 0x4072434
	private void OnAreaSelect(UIToggleButton button) { }

	// RVA: 0x40726CC Offset: 0x40726CC VA: 0x40726CC
	private void PlayGlobalAni(UIToggleButton button) { }

	// RVA: 0x40727A8 Offset: 0x40727A8 VA: 0x40727A8
	private void TryEnterAreaEdit() { }

	// RVA: 0x4072824 Offset: 0x4072824 VA: 0x4072824 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x4072890 Offset: 0x4072890 VA: 0x4072890
	private void OnCloseClick() { }

	// RVA: 0x40728F4 Offset: 0x40728F4 VA: 0x40728F4
	public void .ctor() { }

	// RVA: 0x4072980 Offset: 0x4072980 VA: 0x4072980
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4072988 Offset: 0x4072988 VA: 0x4072988
	public int <>iFixBaseProxy_MinGroupDepth() { }
}
