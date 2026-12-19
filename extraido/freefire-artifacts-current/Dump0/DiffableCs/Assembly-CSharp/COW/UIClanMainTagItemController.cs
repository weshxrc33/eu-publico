// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanMainTagItemController : UIBaseController // TypeDefIndex: 13564
{

	// Fields
	private UIClanMainTagItemView m_View; // 0xB0
	private ClanTagData m_TagData; // 0xB8
	private EClanItemType m_ItemType; // 0xC0
	private bool m_IsSelected; // 0xC4

	// Methods

	// RVA: 0x619C4B8 Offset: 0x619C4B8 VA: 0x619C4B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x619C55C Offset: 0x619C55C VA: 0x619C55C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x619C944 Offset: 0x619C944 VA: 0x619C944 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x619C9A0 Offset: 0x619C9A0 VA: 0x619C9A0
	public void SetViewData(ClanTagData data) { }

	// RVA: 0x619CC00 Offset: 0x619CC00 VA: 0x619CC00
	public void SetButtonState(EClanItemType type) { }

	// RVA: 0x619C6EC Offset: 0x619C6EC VA: 0x619C6EC
	private void InitView() { }

	// RVA: 0x619C848 Offset: 0x619C848 VA: 0x619C848
	private void InitEvent() { }

	// RVA: 0x619CA10 Offset: 0x619CA10 VA: 0x619CA10
	private void RefreshView() { }

	// RVA: 0x619CE14 Offset: 0x619CE14 VA: 0x619CE14
	private void OnTagButtonClicked() { }

	// RVA: 0x619CF84 Offset: 0x619CF84 VA: 0x619CF84
	public void SetTagButtonState(bool isSelect) { }

	// RVA: 0x619D114 Offset: 0x619D114 VA: 0x619D114
	public void SetTagSelectState(bool isSelect) { }

	// RVA: 0x619D1E4 Offset: 0x619D1E4 VA: 0x619D1E4
	public void .ctor() { }

	// RVA: 0x619D26C Offset: 0x619D26C VA: 0x619D26C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x619D274 Offset: 0x619D274 VA: 0x619D274
	public void <>iFixBaseProxy_OnUIDestory() { }
}
