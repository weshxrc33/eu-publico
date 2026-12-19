// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBooyahPassRewardItemBaseController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16032
{

	// Fields
	private UIBooyahPassRewardItemBaseView m_View; // 0xB0
	protected UIModelBooyahPass m_ModelBooyahPass; // 0xB8
	protected List<UIBooyahPassMainBaseItemController> m_ListMainBaseItem; // 0xC0
	protected BooyahPassRewardItemData m_Data; // 0xC8
	private bool m_HasInitCDN; // 0xD0
	private string m_CurCDNUrl; // 0xD8
	private Color m_OriginColor; // 0xE0

	// Properties
	public UIBooyahPassRewardItemBaseView BaseView { get; set; }

	// Methods

	// RVA: 0x1BE5A68 Offset: 0x1BE5A68 VA: 0x1BE5A68
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BE5B0C Offset: 0x1BE5B0C VA: 0x1BE5B0C Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1BE5BAC Offset: 0x1BE5BAC VA: 0x1BE5BAC Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1BE5C3C Offset: 0x1BE5C3C VA: 0x1BE5C3C Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1BE5CB0 Offset: 0x1BE5CB0 VA: 0x1BE5CB0
	public UIBooyahPassRewardItemBaseView get_BaseView() { }

	// RVA: 0x1BE5DC0 Offset: 0x1BE5DC0 VA: 0x1BE5DC0
	public void set_BaseView(UIBooyahPassRewardItemBaseView value) { }

	// RVA: 0x1BE5E28 Offset: 0x1BE5E28 VA: 0x1BE5E28 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BE5F40 Offset: 0x1BE5F40 VA: 0x1BE5F40
	public void ShowUnlockEffect() { }

	// RVA: 0x1BE608C Offset: 0x1BE608C VA: 0x1BE608C
	public void RefreshCycleCdnView() { }

	// RVA: 0x1BE6214 Offset: 0x1BE6214 VA: 0x1BE6214
	public void RefreshGradeCdnView() { }

	// RVA: 0x1BE63B4 Offset: 0x1BE63B4 VA: 0x1BE63B4
	public void RefreshBgCdnView() { }

	// RVA: 0x1BE6710 Offset: 0x1BE6710 VA: 0x1BE6710 Slot: 59
	public virtual void RefreshView(object data, int index) { }

	// RVA: 0x1BE686C Offset: 0x1BE686C VA: 0x1BE686C Slot: 60
	protected virtual void RefreshItemView() { }

	// RVA: 0x1BE6E54 Offset: 0x1BE6E54 VA: 0x1BE6E54 Slot: 61
	protected virtual void RefreshStandardItemView() { }

	// RVA: 0x1BE6EA8 Offset: 0x1BE6EA8 VA: 0x1BE6EA8
	public void .ctor() { }

	// RVA: 0x1BE6F8C Offset: 0x1BE6F8C VA: 0x1BE6F8C
	public void <>iFixBaseProxy_OnUIInit() { }
}
