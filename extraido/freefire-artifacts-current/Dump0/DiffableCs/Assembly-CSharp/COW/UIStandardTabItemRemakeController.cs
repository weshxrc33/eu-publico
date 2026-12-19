// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardTabItemRemakeController : UIStandardTabItemController // TypeDefIndex: 19250
{

	// Fields
	protected UIStandardTabItemRemakeView m_RemakeView; // 0x150
	private string m_SelectBgCdnUrl; // 0x158
	private string m_UnselectBgCdnUrl; // 0x160
	private string m_HiddenSelectSpriteName; // 0x168
	private string m_HiddenUnselectSpriteName; // 0x170
	private static Color m_ColorLightGrey; // 0x0
	private static Color m_ColorDark; // 0x10

	// Methods

	// RVA: 0x2B08894 Offset: 0x2B08894 VA: 0x2B08894
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B08940 Offset: 0x2B08940 VA: 0x2B08940 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B026B8 Offset: 0x2B026B8 VA: 0x2B026B8
	public void SetCdnSkin(string selectBgUrl, string unselectBgUrl) { }

	// RVA: 0x2B08C38 Offset: 0x2B08C38 VA: 0x2B08C38
	private static void LoadCdnSkin(UINetworkTexture cdn, string url, Action onLoaded) { }

	// RVA: 0x2B08D4C Offset: 0x2B08D4C VA: 0x2B08D4C
	private void OnSelectBgCdnLoaded() { }

	// RVA: 0x2B08F1C Offset: 0x2B08F1C VA: 0x2B08F1C
	private void OnUnselectBgCdnLoaded() { }

	// RVA: 0x2B08E10 Offset: 0x2B08E10 VA: 0x2B08E10
	private static void HideDefaultSprite(UISprite sprite, ref string hiddenSpriteName) { }

	// RVA: 0x2B08BAC Offset: 0x2B08BAC VA: 0x2B08BAC
	private static void RestoreDefaultSprite(UISprite sprite, ref string hiddenSpriteName) { }

	// RVA: 0x2B07248 Offset: 0x2B07248 VA: 0x2B07248 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2B08FE0 Offset: 0x2B08FE0 VA: 0x2B08FE0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2B09054 Offset: 0x2B09054 VA: 0x2B09054 Slot: 55
	protected override void OnRecycleUIGameObject() { }

	// RVA: 0x2B090C8 Offset: 0x2B090C8 VA: 0x2B090C8
	public void SetNewTipsActive(bool active) { }

	// RVA: 0x2B09144 Offset: 0x2B09144 VA: 0x2B09144 Slot: 68
	protected override void PlayDoubleExpAnim() { }

	// RVA: 0x2B092C0 Offset: 0x2B092C0 VA: 0x2B092C0 Slot: 65
	protected override UIStandardSubTabItemController CreateSubTabItem(Transform container, bool isLastSubTab) { }

	// RVA: 0x2B093DC Offset: 0x2B093DC VA: 0x2B093DC Slot: 66
	protected override void UpdateExtraSubTabView(bool value) { }

	// RVA: 0x2B09870 Offset: 0x2B09870 VA: 0x2B09870
	public UIWidget GetButtonWidget() { }

	// RVA: 0x2B08A68 Offset: 0x2B08A68 VA: 0x2B08A68
	public void SetDoubleExpState(bool show) { }

	// RVA: 0x2B09930 Offset: 0x2B09930 VA: 0x2B09930 Slot: 64
	public override void CheckTagState() { }

	// RVA: 0x2B09B9C Offset: 0x2B09B9C VA: 0x2B09B9C Slot: 73
	public override void SetCountDownContainer() { }

	// RVA: 0x2B0A130 Offset: 0x2B0A130 VA: 0x2B0A130 Slot: 69
	public override void UpdateSelectState(bool isSelect, bool needUpdateSubTabState = true) { }

	// RVA: 0x2B07F78 Offset: 0x2B07F78 VA: 0x2B07F78 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2B07DA4 Offset: 0x2B07DA4 VA: 0x2B07DA4 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2B0A1C0 Offset: 0x2B0A1C0 VA: 0x2B0A1C0
	private void RefreshCountDownColor(bool isSelect) { }

	// RVA: 0x2B0A06C Offset: 0x2B0A06C VA: 0x2B0A06C
	private bool ShowCountDownCon() { }

	// RVA: 0x2B0A438 Offset: 0x2B0A438 VA: 0x2B0A438
	public void SetRemakeSubTabItemRedPointIgnoreBounds(bool isIgnore) { }

	// RVA: 0x2B07520 Offset: 0x2B07520 VA: 0x2B07520
	public void .ctor() { }

	// RVA: 0x2B0A600 Offset: 0x2B0A600 VA: 0x2B0A600
	private static void .cctor() { }

	// RVA: 0x2B0A65C Offset: 0x2B0A65C VA: 0x2B0A65C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B0A660 Offset: 0x2B0A660 VA: 0x2B0A660
	public void <>iFixBaseProxy_CheckTagState() { }

	// RVA: 0x2B0A664 Offset: 0x2B0A664 VA: 0x2B0A664
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x2B0A668 Offset: 0x2B0A668 VA: 0x2B0A668
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2B0A66C Offset: 0x2B0A66C VA: 0x2B0A66C
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x2B0A670 Offset: 0x2B0A670 VA: 0x2B0A670
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2B0A678 Offset: 0x2B0A678 VA: 0x2B0A678
	public void <>iFixBaseProxy_OnRecycleUIGameObject() { }

	// RVA: 0x2B0A680 Offset: 0x2B0A680 VA: 0x2B0A680
	public void <>iFixBaseProxy_PlayDoubleExpAnim() { }

	// RVA: 0x2B0A6D4 Offset: 0x2B0A6D4 VA: 0x2B0A6D4
	public UIStandardSubTabItemController <>iFixBaseProxy_CreateSubTabItem(Transform P0, bool P1) { }

	// RVA: 0x2B0A6D8 Offset: 0x2B0A6D8 VA: 0x2B0A6D8
	public void <>iFixBaseProxy_UpdateExtraSubTabView(bool P0) { }

	// RVA: 0x2B0A734 Offset: 0x2B0A734 VA: 0x2B0A734
	public void <>iFixBaseProxy_SetCountDownContainer() { }

	// RVA: 0x2B0A790 Offset: 0x2B0A790 VA: 0x2B0A790
	public void <>iFixBaseProxy_UpdateSelectState(bool P0, bool P1) { }
}
