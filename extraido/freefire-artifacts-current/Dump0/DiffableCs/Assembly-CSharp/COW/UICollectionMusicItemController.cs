// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICollectionMusicItemController : UIEasyListItemController, IUINewVaultLovableItem // TypeDefIndex: 20160
{

	// Fields
	private UICollectionMusicItemView m_View; // 0xC8
	private uint m_ItemIconGrey; // 0xD0
	private bool m_CollectionABReady; // 0xD4
	private MusicData m_MusicData; // 0xD8
	private UINewVaultItemViewData m_Data; // 0xE0

	// Methods

	// RVA: 0x2F73B50 Offset: 0x2F73B50 VA: 0x2F73B50
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F73BFC Offset: 0x2F73BFC VA: 0x2F73BFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F73E30 Offset: 0x2F73E30 VA: 0x2F73E30 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2F743E4 Offset: 0x2F743E4 VA: 0x2F743E4
	private void SetCornerIconTag() { }

	// RVA: 0x2F745F0 Offset: 0x2F745F0 VA: 0x2F745F0 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2F747C4 Offset: 0x2F747C4 VA: 0x2F747C4
	public void RefreshEquipState() { }

	// RVA: 0x2F74860 Offset: 0x2F74860 VA: 0x2F74860 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2F748E0 Offset: 0x2F748E0 VA: 0x2F748E0 Slot: 64
	public void RefreshIsLoved(bool playVFX = false) { }

	// RVA: 0x2F749F8 Offset: 0x2F749F8 VA: 0x2F749F8
	public void .ctor() { }

	// RVA: 0x2F74A0C Offset: 0x2F74A0C VA: 0x2F74A0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F74A14 Offset: 0x2F74A14 VA: 0x2F74A14
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2F74A1C Offset: 0x2F74A1C VA: 0x2F74A1C
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
