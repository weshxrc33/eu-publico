// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAutoSearchItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 21120
{

	// Fields
	private UIHudAutoSearchItemView m_View; // 0xB0
	protected UIItem m_Item; // 0xB8
	private bool m_CurUseState; // 0xC0
	private uint m_AsyncLoadUIAtlasTicket; // 0xC4

	// Methods

	// RVA: 0x33F62A4 Offset: 0x33F62A4 VA: 0x33F62A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x33F6350 Offset: 0x33F6350 VA: 0x33F6350
	public static bool KillCamDontDestroy() { }

	// RVA: 0x33F639C Offset: 0x33F639C VA: 0x33F639C Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x33F63FC Offset: 0x33F63FC VA: 0x33F63FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33F6578 Offset: 0x33F6578 VA: 0x33F6578 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x33F672C Offset: 0x33F672C VA: 0x33F672C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x33F67FC Offset: 0x33F67FC VA: 0x33F67FC
	private void OnClickUseBtn() { }

	// RVA: 0x33F69DC Offset: 0x33F69DC VA: 0x33F69DC
	private void OnClickCloseBtn() { }

	// RVA: 0x33F6BB4 Offset: 0x33F6BB4 VA: 0x33F6BB4 Slot: 59
	protected virtual void OnItemToggleChanged() { }

	// RVA: 0x33F6EA4 Offset: 0x33F6EA4 VA: 0x33F6EA4 Slot: 60
	public virtual LGDPEFPFOBK GetItem() { }

	// RVA: 0x33F6F1C Offset: 0x33F6F1C VA: 0x33F6F1C
	public void SetUIData(UIItem item) { }

	// RVA: 0x33F7220 Offset: 0x33F7220 VA: 0x33F7220
	private void ChangeSprite(ResourceID resIcon) { }

	// RVA: 0x33F75A8 Offset: 0x33F75A8 VA: 0x33F75A8
	private void RefreshView(object data, int index) { }

	// RVA: 0x33F7674 Offset: 0x33F7674 VA: 0x33F7674 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x33F777C Offset: 0x33F777C VA: 0x33F777C Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x33F7814 Offset: 0x33F7814 VA: 0x33F7814 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x33F7884 Offset: 0x33F7884 VA: 0x33F7884
	public void .ctor() { }

	// RVA: 0x33F790C Offset: 0x33F790C VA: 0x33F790C
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x33F7914 Offset: 0x33F7914 VA: 0x33F7914
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33F791C Offset: 0x33F791C VA: 0x33F791C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x33F7924 Offset: 0x33F7924 VA: 0x33F7924
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
