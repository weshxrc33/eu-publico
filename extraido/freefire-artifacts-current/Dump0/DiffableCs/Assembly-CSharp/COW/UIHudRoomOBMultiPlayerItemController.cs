// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudRoomOBMultiPlayerItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 21951
{

	// Fields
	private UIHudRoomOBMultiPlayerItemView m_View; // 0xB0
	private readonly List<UIHudRoomOBPlayerStateItem> m_RowPlayerItems; // 0xB8

	// Methods

	// RVA: 0x38969D0 Offset: 0x38969D0 VA: 0x38969D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3896A84 Offset: 0x3896A84 VA: 0x3896A84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3896CAC Offset: 0x3896CAC VA: 0x3896CAC
	private void SelectedPlayer(ObserverSwitchContext ctx) { }

	// RVA: 0x3896F90 Offset: 0x3896F90 VA: 0x3896F90 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3897204 Offset: 0x3897204 VA: 0x3897204
	private UIHudRoomOBPlayerStateItem GetOrCreatePlayerRow(int index) { }

	// RVA: 0x3897864 Offset: 0x3897864 VA: 0x3897864 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x38978FC Offset: 0x38978FC VA: 0x38978FC Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x3897994 Offset: 0x3897994 VA: 0x3897994
	public void .ctor() { }

	// RVA: 0x3897A4C Offset: 0x3897A4C VA: 0x3897A4C
	public void <>iFixBaseProxy_OnUIInit() { }
}
