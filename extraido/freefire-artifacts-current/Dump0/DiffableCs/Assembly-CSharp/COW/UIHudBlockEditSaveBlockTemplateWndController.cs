// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBlockEditSaveBlockTemplateWndController : UIPopupWindowController // TypeDefIndex: 13883
{

	// Fields
	private UIHudBlockEditSaveBlockTemplateWndView m_View; // 0xF0
	private Texture2D m_TemplateImage; // 0xF8
	private BlockData m_BlockData; // 0x100
	private GraphData m_GraphData; // 0x108
	private IGADFDKGMEI m_TemplateData; // 0x110
	private ESaveBlockTemplateType m_SaveType; // 0x118

	// Methods

	// RVA: 0x6D8F4F0 Offset: 0x6D8F4F0 VA: 0x6D8F4F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x6D8F59C Offset: 0x6D8F59C VA: 0x6D8F59C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6D8F910 Offset: 0x6D8F910 VA: 0x6D8F910 Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(0)]
	// RVA: 0x6D8FA40 Offset: 0x6D8FA40 VA: 0x6D8FA40
	public void SetViewData(Texture2D screenshot, BlockData blockData) { }

	// RVA: 0x6D8FDCC Offset: 0x6D8FDCC VA: 0x6D8FDCC
	private int GetTemplateIndex() { }

	[IDTag(1)]
	// RVA: 0x6D901C0 Offset: 0x6D901C0 VA: 0x6D901C0
	public void SetViewData(BlockTemplateData blockTemplateData) { }

	// RVA: 0x6D903E8 Offset: 0x6D903E8 VA: 0x6D903E8
	private void OnNameInputSubmit() { }

	// RVA: 0x6D90508 Offset: 0x6D90508 VA: 0x6D90508
	private void OnDescInputChange() { }

	// RVA: 0x6D905B8 Offset: 0x6D905B8 VA: 0x6D905B8
	private void OnConfirmBtnClick() { }

	// RVA: 0x6D90A5C Offset: 0x6D90A5C VA: 0x6D90A5C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x6D90B20 Offset: 0x6D90B20 VA: 0x6D90B20
	public void .ctor() { }

	// RVA: 0x6D90B28 Offset: 0x6D90B28 VA: 0x6D90B28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x6D90B30 Offset: 0x6D90B30 VA: 0x6D90B30
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x6D90B38 Offset: 0x6D90B38 VA: 0x6D90B38
	public void <>iFixBaseProxy_OnUIClose() { }
}
