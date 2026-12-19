// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIClanTagItemController : UIBaseController // TypeDefIndex: 13577
{

	// Fields
	private UIClanTagItemView m_View; // 0xB0
	private ClanTagData m_TagData; // 0xB8
	private EClanItemType m_ItemType; // 0xC0
	private bool m_IsSelected; // 0xC4

	// Methods

	// RVA: 0x61A54E0 Offset: 0x61A54E0 VA: 0x61A54E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x61A5918 Offset: 0x61A5918 VA: 0x61A5918
	public static ResourceID GetResourceID() { }

	// RVA: 0x61A43B8 Offset: 0x61A43B8 VA: 0x61A43B8
	public void SetViewData(ClanTagData data, bool isBriefBox = false) { }

	// RVA: 0x61A5B90 Offset: 0x61A5B90 VA: 0x61A5B90
	public void SetDepth(int depth) { }

	// RVA: 0x61A44C0 Offset: 0x61A44C0 VA: 0x61A44C0
	public void SetButtonState(EClanItemType type) { }

	// RVA: 0x61A5670 Offset: 0x61A5670 VA: 0x61A5670
	private void InitView() { }

	// RVA: 0x61A581C Offset: 0x61A581C VA: 0x61A581C
	private void InitEvent() { }

	// RVA: 0x61A59BC Offset: 0x61A59BC VA: 0x61A59BC
	private void RefreshView() { }

	// RVA: 0x61A5C04 Offset: 0x61A5C04 VA: 0x61A5C04
	private void OnTagButtonClicked() { }

	// RVA: 0x61A4228 Offset: 0x61A4228 VA: 0x61A4228
	public void SetTagButtonState(bool isSelect) { }

	// RVA: 0x61A5184 Offset: 0x61A5184 VA: 0x61A5184
	public void SetTagSelectState(bool isSelect) { }

	// RVA: 0x61A5D70 Offset: 0x61A5D70 VA: 0x61A5D70
	public void .ctor() { }

	// RVA: 0x61A5DF8 Offset: 0x61A5DF8 VA: 0x61A5DF8
	public void <>iFixBaseProxy_OnUIInit() { }
}
