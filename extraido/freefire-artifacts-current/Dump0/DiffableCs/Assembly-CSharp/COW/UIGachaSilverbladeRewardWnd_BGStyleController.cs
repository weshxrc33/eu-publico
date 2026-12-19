// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaSilverbladeRewardWnd_BGStyleController : UIBaseController // TypeDefIndex: 20790
{

	// Fields
	public UIGachaSilverbladeRewardWnd_BGStyleView m_View; // 0xB0
	protected Vector3 m_RewardGridPos; // 0xB8
	protected Vector3 m_ButtomPos; // 0xC4
	protected bool m_ShowBtns; // 0xD0
	private GameObject m_BGVFX; // 0xD8
	private Animation m_BGVFXAnim; // 0xE0
	private const float STANDARD_ITEM_MAXB_HALFHEIGHT = 86;
	private const float ORIGIN_TITLE_BG_WIDTH = 608;
	private const float ORIGIN_TITLE_BG_VFX_SCALE_X = 141.7013;

	// Properties
	public bool ShowBtns { get; }

	// Methods

	// RVA: 0x3271FC0 Offset: 0x3271FC0 VA: 0x3271FC0
	public bool get_ShowBtns() { }

	// RVA: 0x3272018 Offset: 0x3272018 VA: 0x3272018
	public static ResourceID GetResourceID() { }

	// RVA: 0x32720CC Offset: 0x32720CC VA: 0x32720CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3272428 Offset: 0x3272428 VA: 0x3272428 Slot: 56
	public virtual void GetRewardGridPosAndPivot(out Vector3 pos, out Nullable<UIWidget.Pivot> pivot) { }

	// RVA: 0x32724AC Offset: 0x32724AC VA: 0x32724AC Slot: 57
	public virtual Vector3 GetExtraItemPos() { }

	// RVA: 0x3272540 Offset: 0x3272540 VA: 0x3272540 Slot: 58
	public virtual Vector3 GetAutoOpenBoxBundleVFXPos() { }

	// RVA: 0x3272604 Offset: 0x3272604 VA: 0x3272604
	public Vector3 GetBottomPos() { }

	// RVA: 0x327266C Offset: 0x327266C VA: 0x327266C
	public Animation GetBGVFXAnim() { }

	// RVA: 0x32726C4 Offset: 0x32726C4 VA: 0x32726C4 Slot: 59
	public virtual void SetUserData(object userData) { }

	// RVA: 0x3272720 Offset: 0x3272720 VA: 0x3272720 Slot: 60
	protected virtual string GetGuideBtnSpriteName() { }

	// RVA: 0x32727A0 Offset: 0x32727A0 VA: 0x32727A0 Slot: 61
	protected virtual string GetNormalBtnSpriteName() { }

	// RVA: 0x3272820 Offset: 0x3272820 VA: 0x3272820 Slot: 62
	protected virtual UIAtlas GetGuideBtnSpriteAtlas() { }

	// RVA: 0x3272878 Offset: 0x3272878 VA: 0x3272878 Slot: 63
	protected virtual UIAtlas GetNormalBtnSpriteAtlas() { }

	// RVA: 0x32728D0 Offset: 0x32728D0 VA: 0x32728D0 Slot: 64
	public virtual void AdjustBtnStyle(bool GuideOnLeft = false) { }

	// RVA: 0x3272D08 Offset: 0x3272D08 VA: 0x3272D08 Slot: 65
	public virtual Color GetFastEquipDisableColor() { }

	// RVA: 0x3272D68 Offset: 0x3272D68 VA: 0x3272D68
	public void AdjustTitleVFXScale() { }

	// RVA: 0x3272E3C Offset: 0x3272E3C VA: 0x3272E3C Slot: 66
	public virtual void OnLastWndOpen() { }

	// RVA: 0x3272E98 Offset: 0x3272E98 VA: 0x3272E98 Slot: 67
	public virtual void OnNavigationBack() { }

	// RVA: 0x3272EF4 Offset: 0x3272EF4 VA: 0x3272EF4 Slot: 68
	public virtual void OnNavigationClosed() { }

	// RVA: 0x3272F50 Offset: 0x3272F50 VA: 0x3272F50
	public void .ctor() { }

	// RVA: 0x3272FE8 Offset: 0x3272FE8 VA: 0x3272FE8
	public void <>iFixBaseProxy_OnUIInit() { }
}
