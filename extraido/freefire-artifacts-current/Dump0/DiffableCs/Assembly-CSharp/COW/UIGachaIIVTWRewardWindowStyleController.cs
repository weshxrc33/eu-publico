// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaIIVTWRewardWindowStyleController : UIBaseController // TypeDefIndex: 20672
{

	// Fields
	public UIGachaIIV1_TWIIVRewardWnd_BGStyleView m_View; // 0xB0
	protected Vector3 m_RewardGridPos; // 0xB8
	protected Vector3 m_ButtomPos; // 0xC4
	protected bool m_ShowBtns; // 0xD0
	private const float STANDARD_ITEM_MAXB_HALFHEIGHT = 86;

	// Properties
	public bool ShowBtns { get; }

	// Methods

	// RVA: 0x31CF070 Offset: 0x31CF070 VA: 0x31CF070
	public bool get_ShowBtns() { }

	// RVA: 0x31CF0C8 Offset: 0x31CF0C8 VA: 0x31CF0C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x31CF17C Offset: 0x31CF17C VA: 0x31CF17C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31CF450 Offset: 0x31CF450 VA: 0x31CF450 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x31CF610 Offset: 0x31CF610 VA: 0x31CF610 Slot: 56
	public virtual void GetRewardGridPosAndPivot(out Vector3 pos, out Nullable<UIWidget.Pivot> pivot) { }

	// RVA: 0x31CF69C Offset: 0x31CF69C VA: 0x31CF69C Slot: 57
	public virtual Vector3 GetExtraItemPos() { }

	// RVA: 0x31CF730 Offset: 0x31CF730 VA: 0x31CF730 Slot: 58
	public virtual Vector3 GetAutoOpenBoxBundleVFXPos() { }

	// RVA: 0x31CF7F4 Offset: 0x31CF7F4 VA: 0x31CF7F4
	public Vector3 GetBottomPos() { }

	// RVA: 0x31CF85C Offset: 0x31CF85C VA: 0x31CF85C Slot: 59
	public virtual void SetUserData(object userData) { }

	// RVA: 0x31CF8B8 Offset: 0x31CF8B8 VA: 0x31CF8B8 Slot: 60
	protected virtual string GetGuideBtnSpriteName() { }

	// RVA: 0x31CF940 Offset: 0x31CF940 VA: 0x31CF940 Slot: 61
	protected virtual string GetNormalBtnSpriteName() { }

	// RVA: 0x31CF9C8 Offset: 0x31CF9C8 VA: 0x31CF9C8 Slot: 62
	protected virtual UIAtlas GetGuideBtnSpriteAtlas() { }

	// RVA: 0x31CFA28 Offset: 0x31CFA28 VA: 0x31CFA28 Slot: 63
	protected virtual UIAtlas GetNormalBtnSpriteAtlas() { }

	// RVA: 0x31CFA88 Offset: 0x31CFA88 VA: 0x31CFA88 Slot: 64
	public virtual void AdjustBtnStyle(bool GuideOnLeft = false) { }

	// RVA: 0x31CFEC8 Offset: 0x31CFEC8 VA: 0x31CFEC8 Slot: 65
	public virtual Color GetFastEquipDisableColor() { }

	// RVA: 0x31CFF28 Offset: 0x31CFF28 VA: 0x31CFF28 Slot: 66
	public virtual void OnLastWndOpen() { }

	// RVA: 0x31CFF84 Offset: 0x31CFF84 VA: 0x31CFF84 Slot: 67
	public virtual void OnNavigationBack() { }

	// RVA: 0x31CFFE0 Offset: 0x31CFFE0 VA: 0x31CFFE0 Slot: 68
	public virtual void OnNavigationClosed() { }

	// RVA: 0x31D003C Offset: 0x31D003C VA: 0x31D003C
	public void .ctor() { }

	// RVA: 0x31D00D4 Offset: 0x31D00D4 VA: 0x31D00D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31D00DC Offset: 0x31D00DC VA: 0x31D00DC
	public void <>iFixBaseProxy_OnUIOpen() { }
}
