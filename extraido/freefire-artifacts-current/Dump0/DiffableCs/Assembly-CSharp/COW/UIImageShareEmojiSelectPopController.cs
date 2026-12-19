// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIImageShareEmojiSelectPopController : UIPopupWindowController, IEasyList // TypeDefIndex: 22335
{

	// Fields
	private UIImageShareEmojiSelectPopView m_View; // 0xF0
	private UIModelTakePhoto m_ModelTakePhoto; // 0xF8
	private List<EmojiSelectItemData> m_ItemDatas; // 0x100
	private UIClickMask m_ClickMask; // 0x108
	private bool m_ShowBigRewardSticker; // 0x110
	private bool m_ShowSquadTreasureSticker; // 0x111

	// Methods

	// RVA: 0x3A426A4 Offset: 0x3A426A4 VA: 0x3A426A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A42750 Offset: 0x3A42750 VA: 0x3A42750 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A4297C Offset: 0x3A4297C VA: 0x3A4297C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A42AB8 Offset: 0x3A42AB8 VA: 0x3A42AB8
	public void RefreshStickNum(Dictionary<uint, uint> typeNumDic) { }

	// RVA: 0x3A42DDC Offset: 0x3A42DDC VA: 0x3A42DDC
	public void SetViewData(uint shareScreenType, Dictionary<uint, uint> typeNumDic, bool isVertical = false, bool showBigRewardSticker = false, bool showSquadTreasureSticker = false) { }

	// RVA: 0x3A43220 Offset: 0x3A43220 VA: 0x3A43220
	private bool CheckShowSticker(StickerWithResConfig stickerConfig) { }

	// RVA: 0x3A42CC4 Offset: 0x3A42CC4 VA: 0x3A42CC4
	private void GetCurExistStickerNumAndLimitNum(StickerConfigDesc stickerConfig, Dictionary<uint, uint> typeNumDic, ref uint curNum, ref uint limitNum) { }

	// RVA: 0x3A43328 Offset: 0x3A43328 VA: 0x3A43328
	public void AddClickMask(bool isVertical) { }

	// RVA: 0x3A42A34 Offset: 0x3A42A34 VA: 0x3A42A34
	public void ClearClickMask() { }

	// RVA: 0x3A43428 Offset: 0x3A43428 VA: 0x3A43428 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3A43508 Offset: 0x3A43508 VA: 0x3A43508 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3A43578 Offset: 0x3A43578 VA: 0x3A43578
	public void .ctor() { }

	// RVA: 0x3A43604 Offset: 0x3A43604 VA: 0x3A43604
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A4360C Offset: 0x3A4360C VA: 0x3A4360C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
