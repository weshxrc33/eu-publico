// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRecruitPopMenuController : UIPopMenuSmallControler // TypeDefIndex: 23240
{

	// Fields
	private UIRecruitPopMenuView m_View; // 0x138
	public Action MaskClickAction; // 0x140
	private List<UIRecruitPopMenuItemController> m_UIRecruitPopMenuItemControllerList; // 0x148
	private UIBRRankIconController m_BRRankIconController; // 0x150
	private const uint DefaultLabelColor = 285159727;
	private int m_SelectBRRank; // 0x158
	private bool m_IsBR; // 0x15C
	private bool m_IsCSPeak; // 0x15D

	// Methods

	// RVA: 0x3EB5348 Offset: 0x3EB5348 VA: 0x3EB5348
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EB53F4 Offset: 0x3EB53F4 VA: 0x3EB53F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EB5628 Offset: 0x3EB5628 VA: 0x3EB5628 Slot: 57
	public override void InitPopMenu(Action injectDataListAction, ResourceID spriteRes, string Text, PopUpStyle style = 1, int cellWidth = 260, float maxShowCount = 4.5, bool enable = true, string openBtnSpriteOverride = "", string arrUpSpriteOverride = "", string arrDownSpriteOverride = "", bool useOverrideColor = false, uint labelColor = 285159727, UILabel.Modifier modifier = 1, string arrBgSpriteOverrid = "", string arrColorOverride = "", int popMenuItemWidth = 0, NGUIText.Alignment alignment = 0, string spriteName = "", uint arrBgColor = 285202136, uint openBtnSpriteColorOverride = 280166399, bool changePosOnlyInFirstTime = false) { }

	// RVA: 0x3EB5818 Offset: 0x3EB5818 VA: 0x3EB5818
	public void SetGreyState(bool set) { }

	// RVA: 0x3EB58BC Offset: 0x3EB58BC VA: 0x3EB58BC
	public void SetSelectBRRank(int rank, bool isBR = false, bool isCSPeak = false) { }

	// RVA: 0x3EB5948 Offset: 0x3EB5948 VA: 0x3EB5948 Slot: 62
	public override void UpdateSelectDataInfo(ResourceID spriteRes, string Text = "", string spritename = "") { }

	// RVA: 0x3EB5EC0 Offset: 0x3EB5EC0 VA: 0x3EB5EC0 Slot: 63
	protected override void SetStyle(PopUpStyle style, int cellWidth = 260, int popMenuItemWidth = 0, string openBtnSpriteOverride = "", string arrUpSpriteOverride = "", string arrDownSpriteOverride = "", bool useOverrideColor = false, uint labelColor = 285159727, string arrBgSpriteOverride = "", string arrColor = "", uint arrBgColor = 285202136, uint openBtnSpriteColorOverride = 280166399, bool changePosOnlyInFirstTime = false) { }

	// RVA: 0x3EB6490 Offset: 0x3EB6490 VA: 0x3EB6490
	private void OverrideSprite(UISprite sprite, string name) { }

	// RVA: 0x3EB670C Offset: 0x3EB670C VA: 0x3EB670C
	public void OnMaskClick() { }

	// RVA: 0x3EB6788 Offset: 0x3EB6788 VA: 0x3EB6788 Slot: 68
	public override void ShowPopUpItem() { }

	// RVA: 0x3EB7CD4 Offset: 0x3EB7CD4 VA: 0x3EB7CD4 Slot: 69
	public override void OnClickeMenuItem(PopMenuData data) { }

	// RVA: 0x3EB7E74 Offset: 0x3EB7E74 VA: 0x3EB7E74 Slot: 70
	public override void SetCurrentSelectData(PopMenuData data) { }

	// RVA: 0x3EB802C Offset: 0x3EB802C VA: 0x3EB802C Slot: 71
	protected override void OnPopMenuClose() { }

	// RVA: 0x3EB8264 Offset: 0x3EB8264 VA: 0x3EB8264
	public void .ctor() { }

	// RVA: 0x3EB82F0 Offset: 0x3EB82F0 VA: 0x3EB82F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EB82F8 Offset: 0x3EB82F8 VA: 0x3EB82F8
	public void <>iFixBaseProxy_InitPopMenu(Action P0, ResourceID P1, string P2, PopUpStyle P3, int P4, float P5, bool P6, string P7, string P8, string P9, bool P10, uint P11, UILabel.Modifier P12, string P13, string P14, int P15, NGUIText.Alignment P16, string P17, uint P18, uint P19, bool P20) { }

	// RVA: 0x3EB8354 Offset: 0x3EB8354 VA: 0x3EB8354
	public void <>iFixBaseProxy_UpdateSelectDataInfo(ResourceID P0, string P1, string P2) { }

	// RVA: 0x3EB8360 Offset: 0x3EB8360 VA: 0x3EB8360
	public void <>iFixBaseProxy_SetStyle(PopUpStyle P0, int P1, int P2, string P3, string P4, string P5, bool P6, uint P7, string P8, string P9, uint P10, uint P11, bool P12) { }

	// RVA: 0x3EB8388 Offset: 0x3EB8388 VA: 0x3EB8388
	public void <>iFixBaseProxy_ShowPopUpItem() { }

	// RVA: 0x3EB8390 Offset: 0x3EB8390 VA: 0x3EB8390
	public void <>iFixBaseProxy_OnClickeMenuItem(PopMenuData P0) { }

	// RVA: 0x3EB8398 Offset: 0x3EB8398 VA: 0x3EB8398
	public void <>iFixBaseProxy_SetCurrentSelectData(PopMenuData P0) { }

	// RVA: 0x3EB83A0 Offset: 0x3EB83A0 VA: 0x3EB83A0
	public void <>iFixBaseProxy_OnPopMenuClose() { }
}
