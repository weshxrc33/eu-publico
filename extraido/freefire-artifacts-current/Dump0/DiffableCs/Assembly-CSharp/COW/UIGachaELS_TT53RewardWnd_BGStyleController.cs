// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaELS_TT53RewardWnd_BGStyleController : UIBaseController // TypeDefIndex: 20652
{

	// Fields
	public UIGachaELS_TT53RewardWnd_BGStyleView m_View; // 0xB0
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

	// RVA: 0x319D900 Offset: 0x319D900 VA: 0x319D900
	public bool get_ShowBtns() { }

	// RVA: 0x319D960 Offset: 0x319D960 VA: 0x319D960
	public static ResourceID GetResourceID() { }

	// RVA: 0x319DA14 Offset: 0x319DA14 VA: 0x319DA14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x319DE38 Offset: 0x319DE38 VA: 0x319DE38 Slot: 56
	public virtual void GetRewardGridPosAndPivot(out Vector3 pos, out Nullable<UIWidget.Pivot> pivot) { }

	// RVA: 0x319DEBC Offset: 0x319DEBC VA: 0x319DEBC Slot: 57
	public virtual Vector3 GetExtraItemPos() { }

	// RVA: 0x319DF50 Offset: 0x319DF50 VA: 0x319DF50 Slot: 58
	public virtual Vector3 GetAutoOpenBoxBundleVFXPos() { }

	// RVA: 0x319E01C Offset: 0x319E01C VA: 0x319E01C
	public Vector3 GetBottomPos() { }

	// RVA: 0x319E084 Offset: 0x319E084 VA: 0x319E084
	public Animation GetBGVFXAnim() { }

	// RVA: 0x319E0DC Offset: 0x319E0DC VA: 0x319E0DC Slot: 59
	public virtual void SetUserData(object userData) { }

	// RVA: 0x319E138 Offset: 0x319E138 VA: 0x319E138 Slot: 60
	protected virtual string GetGuideBtnSpriteName() { }

	// RVA: 0x319E1C0 Offset: 0x319E1C0 VA: 0x319E1C0 Slot: 61
	protected virtual string GetNormalBtnSpriteName() { }

	// RVA: 0x319E248 Offset: 0x319E248 VA: 0x319E248 Slot: 62
	protected virtual UIAtlas GetGuideBtnSpriteAtlas() { }

	// RVA: 0x319E2A8 Offset: 0x319E2A8 VA: 0x319E2A8 Slot: 63
	protected virtual UIAtlas GetNormalBtnSpriteAtlas() { }

	// RVA: 0x319E308 Offset: 0x319E308 VA: 0x319E308 Slot: 64
	public virtual void AdjustBtnStyle(bool GuideOnLeft = false) { }

	// RVA: 0x319E748 Offset: 0x319E748 VA: 0x319E748 Slot: 65
	public virtual Color GetFastEquipDisableColor() { }

	// RVA: 0x319E7B0 Offset: 0x319E7B0 VA: 0x319E7B0
	public void AdjustTitleVFXScale() { }

	// RVA: 0x319E88C Offset: 0x319E88C VA: 0x319E88C Slot: 66
	public virtual void OnLastWndOpen() { }

	// RVA: 0x319E8E8 Offset: 0x319E8E8 VA: 0x319E8E8 Slot: 67
	public virtual void OnNavigationBack() { }

	// RVA: 0x319E944 Offset: 0x319E944 VA: 0x319E944 Slot: 68
	public virtual void OnNavigationClosed() { }

	// RVA: 0x319E9A0 Offset: 0x319E9A0 VA: 0x319E9A0
	public void .ctor() { }

	// RVA: 0x319EA38 Offset: 0x319EA38 VA: 0x319EA38
	public void <>iFixBaseProxy_OnUIInit() { }
}
