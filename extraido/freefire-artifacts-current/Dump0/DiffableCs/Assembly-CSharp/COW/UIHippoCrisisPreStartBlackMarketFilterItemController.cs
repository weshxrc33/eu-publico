// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisPreStartBlackMarketFilterItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16964
{

	// Fields
	private UIHippoCrisisPreStartBlackMarketFilterItemView m_View; // 0xB0
	private UIPopMenuSmallControler m_MarketPopMenuCtrl; // 0xB8
	private uint m_CurrentQualityFilter; // 0xC0
	private Dictionary<uint, string> m_PopMenuToKey; // 0xC8

	// Methods

	// RVA: 0x2022428 Offset: 0x2022428 VA: 0x2022428
	public static ResourceID GetResourceID() { }

	// RVA: 0x20224DC Offset: 0x20224DC VA: 0x20224DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2022678 Offset: 0x2022678 VA: 0x2022678 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20226DC Offset: 0x20226DC VA: 0x20226DC Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2022774 Offset: 0x2022774 VA: 0x2022774 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x202280C Offset: 0x202280C VA: 0x202280C Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2022B6C Offset: 0x2022B6C VA: 0x2022B6C
	private void GeneratePopMenuData() { }

	// RVA: 0x2022E50 Offset: 0x2022E50 VA: 0x2022E50
	private void OnPopMenuSelect(object data) { }

	// RVA: 0x2022F8C Offset: 0x2022F8C VA: 0x2022F8C
	public void .ctor() { }

	// RVA: 0x2023188 Offset: 0x2023188 VA: 0x2023188
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2023190 Offset: 0x2023190 VA: 0x2023190
	public void <>iFixBaseProxy_OnUIDestory() { }
}
