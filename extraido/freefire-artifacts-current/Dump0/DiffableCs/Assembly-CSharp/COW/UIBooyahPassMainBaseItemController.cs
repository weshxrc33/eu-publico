// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBooyahPassMainBaseItemController : UIBaseController // TypeDefIndex: 16022
{

	// Fields
	private UIBooyahPassMainBaseItemView m_View; // 0xB0
	protected UIModelBooyahPass m_ModelBooyahPass; // 0xB8
	private const string ITEM_TITLE = "BaseItem";
	private UIStandardItemMidController m_ItemMidCtrl; // 0xC0
	private BooyahPassBaseItemData m_Data; // 0xC8
	private Vector3 m_OriginPos; // 0xD0
	private GameObject m_UIFX_ShowBigprize; // 0xE0
	private GameObject m_UIFX_ShowGet; // 0xE8
	private GameObject m_UIFX_Unlock; // 0xF0

	// Properties
	public bool PP { get; }

	// Methods

	// RVA: 0x1BB62EC Offset: 0x1BB62EC VA: 0x1BB62EC
	public bool get_PP() { }

	// RVA: 0x1BB6350 Offset: 0x1BB6350 VA: 0x1BB6350
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BB63F4 Offset: 0x1BB63F4 VA: 0x1BB63F4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1BB65EC Offset: 0x1BB65EC VA: 0x1BB65EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BB6834 Offset: 0x1BB6834 VA: 0x1BB6834
	private void ShowHighLight(uint index) { }

	// RVA: 0x1BB6930 Offset: 0x1BB6930 VA: 0x1BB6930
	public void ShowUnlockEffect() { }

	// RVA: 0x1BB6B14 Offset: 0x1BB6B14 VA: 0x1BB6B14
	public void SetData(BooyahPassBaseItemData data, int lastClickIndex, bool isCycle) { }

	// RVA: 0x1BB7244 Offset: 0x1BB7244 VA: 0x1BB7244
	private void SetPrivilegeRewardView() { }

	// RVA: 0x1BB763C Offset: 0x1BB763C VA: 0x1BB763C
	private void SetNormalRewardView() { }

	// RVA: 0x1BB79E4 Offset: 0x1BB79E4 VA: 0x1BB79E4
	private void ClaimRewardByID() { }

	// RVA: 0x1BB7BC0 Offset: 0x1BB7BC0 VA: 0x1BB7BC0
	private void ShowPrivilegePreview() { }

	// RVA: 0x1BB7D28 Offset: 0x1BB7D28 VA: 0x1BB7D28
	private void ShowPreview() { }

	// RVA: 0x1BB7E04 Offset: 0x1BB7E04 VA: 0x1BB7E04
	public void .ctor() { }

	// RVA: 0x1BB7E8C Offset: 0x1BB7E8C VA: 0x1BB7E8C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1BB7E94 Offset: 0x1BB7E94 VA: 0x1BB7E94
	public void <>iFixBaseProxy_OnUIInit() { }
}
