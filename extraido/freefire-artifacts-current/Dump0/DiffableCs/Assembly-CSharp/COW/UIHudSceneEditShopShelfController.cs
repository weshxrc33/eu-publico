// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSceneEditShopShelfController : UIBaseController // TypeDefIndex: 21988
{

	// Fields
	private UIHudSceneEditShopShelfView m_View; // 0xB0
	private List<UIHudSceneEditShopItemController> m_CachedItemCtrls; // 0xB8
	private BGNDAHADKLB m_ShopEditor; // 0xC0
	private string m_BindShopID; // 0xC8
	private string m_BindShelfID; // 0xD0
	private string m_PrevText; // 0xD8

	// Methods

	// RVA: 0x38B64C8 Offset: 0x38B64C8 VA: 0x38B64C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x38B6574 Offset: 0x38B6574 VA: 0x38B6574 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38B4C14 Offset: 0x38B4C14 VA: 0x38B4C14
	public void SetShelfData(BGNDAHADKLB editor, string shelfID, string shopID, bool initShow) { }

	// RVA: 0x38B69D0 Offset: 0x38B69D0 VA: 0x38B69D0
	private void RefreshUI() { }

	// RVA: 0x38B6D98 Offset: 0x38B6D98 VA: 0x38B6D98
	private void OnShowBtnClick() { }

	// RVA: 0x38B6F08 Offset: 0x38B6F08 VA: 0x38B6F08
	private void OnHideBtnClick() { }

	// RVA: 0x38B7078 Offset: 0x38B7078 VA: 0x38B7078
	private void OnDelBtnClick() { }

	// RVA: 0x38B73C0 Offset: 0x38B73C0 VA: 0x38B73C0
	private void OnRenameBtnClick() { }

	// RVA: 0x38B7434 Offset: 0x38B7434 VA: 0x38B7434
	private void OnGetFocus() { }

	// RVA: 0x38B74B4 Offset: 0x38B74B4 VA: 0x38B74B4
	private void OnLostFocus() { }

	// RVA: 0x38B770C Offset: 0x38B770C VA: 0x38B770C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x38B77C4 Offset: 0x38B77C4 VA: 0x38B77C4
	private void <OnDelBtnClick>b__11_0() { }

	// RVA: 0x38B7868 Offset: 0x38B7868 VA: 0x38B7868
	public void <>iFixBaseProxy_OnUIInit() { }
}
