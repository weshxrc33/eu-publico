// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCHudSceneEditLocalFilePreviewItemController : UIEasyListItemController // TypeDefIndex: 23708
{

	// Fields
	private UGCAssetMetadata m_AssetMetadata; // 0xC8
	private UIHudSceneEditLocalFilePreviewItemView m_View; // 0xD0
	private Action<UGCAssetMetadata> m_ClickCallback; // 0xD8
	private UGCAssetExplorer m_Explorer; // 0xE0
	private ShowPreview m_ShowPreview; // 0xE8

	// Methods

	// RVA: 0x40A36F0 Offset: 0x40A36F0 VA: 0x40A36F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x40A37A4 Offset: 0x40A37A4 VA: 0x40A37A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40A3AE4 Offset: 0x40A3AE4 VA: 0x40A3AE4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x40A3C04 Offset: 0x40A3C04 VA: 0x40A3C04 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x40A3EFC Offset: 0x40A3EFC VA: 0x40A3EFC Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x40A3F88 Offset: 0x40A3F88 VA: 0x40A3F88 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x40A4044 Offset: 0x40A4044 VA: 0x40A4044 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x40A4100 Offset: 0x40A4100 VA: 0x40A4100
	public void RegisterClickCallback(UGCAssetExplorer explorer, Action<UGCAssetMetadata> callback) { }

	// RVA: 0x40A4194 Offset: 0x40A4194 VA: 0x40A4194
	public void .ctor() { }

	// RVA: 0x40A419C Offset: 0x40A419C VA: 0x40A419C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40A41A4 Offset: 0x40A41A4 VA: 0x40A41A4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x40A41AC Offset: 0x40A41AC VA: 0x40A41AC
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x40A41B4 Offset: 0x40A41B4 VA: 0x40A41B4
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x40A41BC Offset: 0x40A41BC VA: 0x40A41BC
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
