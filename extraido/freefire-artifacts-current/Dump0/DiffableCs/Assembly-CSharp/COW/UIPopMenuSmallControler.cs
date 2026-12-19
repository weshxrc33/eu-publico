// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPopMenuSmallControler : UIBaseController, UIPopMenuInterface // TypeDefIndex: 22991
{

	// Fields
	protected UIPopMenuSmallView m_View; // 0xB0
	public Action DataInject; // 0xB8
	private Action m_OnPopMenuCloseCallback; // 0xC0
	private Action m_OnPopMenuOpenCallback; // 0xC8
	protected PopUpStyle m_Style; // 0xD0
	protected List<PopMenuData> m_DataList; // 0xD8
	protected List<UIPopMenuItemSmallController> m_UIPopMenuItemSmallControllerList; // 0xE0
	protected bool isShowing; // 0xE8
	protected int m_CellWidth; // 0xEC
	protected float m_MaxShowCount; // 0xF0
	protected PopMenuData m_CurrentSelectData; // 0xF8
	protected bool m_Enable; // 0x100
	public const float SPLITLINE = 0.2;
	public const int SMALLCELLHEIGHT = 38;
	protected UIClickMask m_UIClickMask; // 0x108
	private UILabel.Modifier m_Modifier; // 0x110
	private NGUIText.Alignment m_Alignment; // 0x114
	private bool m_AdjustDepthOnShow; // 0x118
	private bool m_BlockPopupOpen; // 0x119
	private const uint DefaultLabelColor = 285159727;
	protected const uint DefaultOpenBtnSpriteColor = 280166399;
	protected const uint DefaultArrBgColor = 285202136;
	private const uint DisabledArrBgColor = 285176948;
	protected bool m_HasSubMenu; // 0x11A
	protected bool m_AnsweredBySubMenu; // 0x11B
	protected UIPopMenuSmallControler m_CascadeCtrl; // 0x120
	protected uint m_SubMenuSelected; // 0x128
	private float m_TitlePicScale; // 0x12C
	private bool isAdjusted; // 0x130

	// Methods

	// RVA: 0x3D61928 Offset: 0x3D61928 VA: 0x3D61928
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D5AEEC Offset: 0x3D5AEEC VA: 0x3D5AEEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D6130C Offset: 0x3D6130C VA: 0x3D6130C Slot: 57
	public virtual void InitPopMenu(Action injectDataListAction, ResourceID spriteRes, string Text, PopUpStyle style = 1, int cellWidth = 260, float maxShowCount = 4.5, bool enable = true, string openBtnSpriteOverride = "", string arrUpSpriteOverride = "", string arrDownSpriteOverride = "", bool useOverrideColor = false, uint labelColor = 285159727, UILabel.Modifier modifier = 1, string arrBgSpriteOverrid = "", string arrColorOverride = "", int popMenuItemWidth = 0, NGUIText.Alignment alignment = 0, string spriteName = "", uint arrBgColorOverride = 285202136, uint openBtnSpriteColorOverride = 280166399, bool changePosOnlyInFirstTime = false) { }

	[IDTag(0)]
	// RVA: 0x3D619D4 Offset: 0x3D619D4 VA: 0x3D619D4 Slot: 58
	public virtual void SetPanelDepth(int depth) { }

	[IDTag(1)]
	// RVA: 0x3D61A80 Offset: 0x3D61A80 VA: 0x3D61A80
	public void SetPanelDepth(int depth, int deltaDepth) { }

	// RVA: 0x3D61B4C Offset: 0x3D61B4C VA: 0x3D61B4C Slot: 59
	public virtual int GetPanelDepth() { }

	// RVA: 0x3D61BB4 Offset: 0x3D61BB4 VA: 0x3D61BB4 Slot: 60
	public virtual void SetEnable(bool enable) { }

	// RVA: 0x3D61D18 Offset: 0x3D61D18 VA: 0x3D61D18 Slot: 61
	public virtual void SetOpenBtnEnable(bool enable) { }

	// RVA: 0x3D61DA0 Offset: 0x3D61DA0 VA: 0x3D61DA0 Slot: 62
	public virtual void UpdateSelectDataInfo(ResourceID spriteRes, string Text = "", string spritename = "") { }

	// RVA: 0x3D622DC Offset: 0x3D622DC VA: 0x3D622DC
	public void SetTitleIconScale(float scale) { }

	// RVA: 0x3D62348 Offset: 0x3D62348 VA: 0x3D62348 Slot: 63
	protected virtual void SetStyle(PopUpStyle style, int cellWidth = 260, int popMenuItemWidth = 0, string openBtnSpriteOverride = "", string arrUpSpriteOverride = "", string arrDownSpriteOverride = "", bool useOverrideColor = false, uint labelColor = 285159727, string arrBgSpriteOverride = "", string arrColor = "", uint arrBgColor = 285202136, uint openBtnSpriteColorOverride = 280166399, bool changePosOnlyInFirstTime = false) { }

	// RVA: 0x3D62910 Offset: 0x3D62910 VA: 0x3D62910
	private void OverrideSprite(UISprite sprite, string name) { }

	// RVA: 0x3D5CD60 Offset: 0x3D5CD60 VA: 0x3D5CD60 Slot: 64
	protected virtual void AdjustScrollView(bool changePosOnlyInFirstTime = false) { }

	// RVA: 0x3D62B84 Offset: 0x3D62B84 VA: 0x3D62B84 Slot: 65
	public virtual void SetPopViewData(List<PopMenuData> dataList) { }

	// RVA: 0x3D63150 Offset: 0x3D63150 VA: 0x3D63150
	protected void GenerateSubMenuData() { }

	// RVA: 0x3D632B0 Offset: 0x3D632B0 VA: 0x3D632B0
	public UIWidget GetBGPanel() { }

	// RVA: 0x3D63330 Offset: 0x3D63330 VA: 0x3D63330 Slot: 66
	public virtual void OnParentSelect(object obj) { }

	// RVA: 0x3D63680 Offset: 0x3D63680 VA: 0x3D63680
	public void SetPosition(Vector3 itemPos) { }

	// RVA: 0x3D630E4 Offset: 0x3D630E4 VA: 0x3D630E4
	public void HideMainPart() { }

	// RVA: 0x3D615FC Offset: 0x3D615FC VA: 0x3D615FC Slot: 67
	protected virtual bool CallDataInject() { }

	// RVA: 0x3D5CFC4 Offset: 0x3D5CFC4 VA: 0x3D5CFC4 Slot: 68
	public virtual void ShowPopUpItem() { }

	// RVA: 0x3D63730 Offset: 0x3D63730 VA: 0x3D63730
	public void Retract() { }

	// RVA: 0x3D637B4 Offset: 0x3D637B4 VA: 0x3D637B4 Slot: 69
	public virtual void OnClickeMenuItem(PopMenuData data) { }

	// RVA: 0x3D63954 Offset: 0x3D63954 VA: 0x3D63954
	private void SetSelectedDataAndClose(UiPopmenuitemselectedContext ctx) { }

	// RVA: 0x3D63A14 Offset: 0x3D63A14 VA: 0x3D63A14
	private void SetSelectedParent(UiPopmenuitemparentselectedContext ctx) { }

	// RVA: 0x3D63B1C Offset: 0x3D63B1C VA: 0x3D63B1C Slot: 70
	public virtual void SetCurrentSelectData(PopMenuData data) { }

	// RVA: 0x3D63D64 Offset: 0x3D63D64 VA: 0x3D63D64
	public PopMenuData GetCurrentSelectData() { }

	// RVA: 0x3D63DC4 Offset: 0x3D63DC4 VA: 0x3D63DC4
	public void RefreshArrDownType(bool enable) { }

	// RVA: 0x3D63F04 Offset: 0x3D63F04 VA: 0x3D63F04 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D64124 Offset: 0x3D64124 VA: 0x3D64124
	public void SetOnPopMenuOpenCallback(Action callback) { }

	// RVA: 0x3D6418C Offset: 0x3D6418C VA: 0x3D6418C
	public void SetOnPopMenuCloseCallback(Action callback) { }

	// RVA: 0x3D5DD68 Offset: 0x3D5DD68 VA: 0x3D5DD68 Slot: 71
	protected virtual void OnPopMenuClose() { }

	// RVA: 0x3D641F4 Offset: 0x3D641F4 VA: 0x3D641F4
	public void SetTitleAutoScroll(int width) { }

	// RVA: 0x3D6432C Offset: 0x3D6432C VA: 0x3D6432C
	public void SetAutoScrollPanelDepth(int depth) { }

	// RVA: 0x3D64438 Offset: 0x3D64438 VA: 0x3D64438
	public void SetAdjustDepthOnShow(bool isAdjustDepthOnShow) { }

	// RVA: 0x3D64498 Offset: 0x3D64498 VA: 0x3D64498
	public void SetSpriteBgArrColor(bool useDefaultColor) { }

	// RVA: 0x3D64674 Offset: 0x3D64674 VA: 0x3D64674
	public void SetBlockPopupOpen(bool blockPopupOpen) { }

	// RVA: 0x3D64710 Offset: 0x3D64710 VA: 0x3D64710
	public void CloseArrBG() { }

	// RVA: 0x3D6493C Offset: 0x3D6493C VA: 0x3D6493C
	public void UpdatePopupStyle(PopUpStyle style) { }

	// RVA: 0x3D63BE0 Offset: 0x3D63BE0 VA: 0x3D63BE0
	public void SetTypeIcon(Color color, bool isShowTypeIcon = false, int titleLeftAnchor = 0) { }

	// RVA: 0x3D5CC80 Offset: 0x3D5CC80 VA: 0x3D5CC80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3D64A60 Offset: 0x3D64A60 VA: 0x3D64A60
	private bool <GenerateSubMenuData>b__43_0(PopMenuData temp) { }

	// RVA: 0x3D64B1C Offset: 0x3D64B1C VA: 0x3D64B1C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D64B24 Offset: 0x3D64B24 VA: 0x3D64B24
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22990
{

	// Fields
	public static readonly UIPopMenuSmallControler.<>c <>9; // 0x0
	public static Predicate<PopMenuData> <>9__42_0; // 0x8

	// Methods

	// RVA: 0x3D64B2C Offset: 0x3D64B2C VA: 0x3D64B2C
	private static void .cctor() { }

	// RVA: 0x3D64B90 Offset: 0x3D64B90 VA: 0x3D64B90
	public void .ctor() { }

	// RVA: 0x3D64B98 Offset: 0x3D64B98 VA: 0x3D64B98
	internal bool <SetPopViewData>b__42_0(PopMenuData item) { }
}
