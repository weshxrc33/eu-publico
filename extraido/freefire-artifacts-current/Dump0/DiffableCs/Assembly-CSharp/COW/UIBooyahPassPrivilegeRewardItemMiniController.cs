// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBooyahPassPrivilegeRewardItemMiniController : UIEasyListItemController, UITable2.IUITable2Item // TypeDefIndex: 19888
{

	// Fields
	private UIBooyahPassPrivilegeRewardItemMiniView m_View; // 0xC8
	private UIStandardItemMiniController m_MiniCtrl; // 0xD0
	private BaseItemInfo m_Info; // 0xD8
	private int m_Index; // 0xE0
	private UIModelBooyahPass m_ModelBooyahPass; // 0xE8
	private Vector3 m_OriginPos; // 0xF0

	// Methods

	// RVA: 0x2DF0F10 Offset: 0x2DF0F10 VA: 0x2DF0F10
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DF0FBC Offset: 0x2DF0FBC VA: 0x2DF0FBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DF11B4 Offset: 0x2DF11B4 VA: 0x2DF11B4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2DF1218 Offset: 0x2DF1218 VA: 0x2DF1218 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2DF127C Offset: 0x2DF127C VA: 0x2DF127C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2DF12E0 Offset: 0x2DF12E0 VA: 0x2DF12E0 Slot: 64
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2DF1388 Offset: 0x2DF1388 VA: 0x2DF1388 Slot: 65
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2DF1420 Offset: 0x2DF1420 VA: 0x2DF1420 Slot: 66
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x2DF149C Offset: 0x2DF149C VA: 0x2DF149C
	private void RefreshCommonReward() { }

	// RVA: 0x2DF17F4 Offset: 0x2DF17F4 VA: 0x2DF17F4
	private void RefreshPrivilegeReward() { }

	// RVA: 0x2DF1C78 Offset: 0x2DF1C78 VA: 0x2DF1C78 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2DF1E24 Offset: 0x2DF1E24 VA: 0x2DF1E24
	private void ShowPrivilegeRewardTips() { }

	// RVA: 0x2DF2170 Offset: 0x2DF2170 VA: 0x2DF2170
	public void .ctor() { }

	// RVA: 0x2DF2178 Offset: 0x2DF2178 VA: 0x2DF2178
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2DF2180 Offset: 0x2DF2180 VA: 0x2DF2180
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2DF2188 Offset: 0x2DF2188 VA: 0x2DF2188
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2DF2190 Offset: 0x2DF2190 VA: 0x2DF2190
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
