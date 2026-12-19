// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommonRewardWindowStyleBaseController : UIBaseController // TypeDefIndex: 16214
{

	// Fields
	public CommonRewardWnd_BGStyle_CommonView m_View; // 0xB0
	protected Vector3 m_RewardGridPos; // 0xB8
	protected Vector3 m_ButtomPos; // 0xC4
	protected bool m_ShowBtns; // 0xD0
	private const float STANDARD_ITEM_MAXB_HALFHEIGHT = 86;

	// Properties
	public bool ShowBtns { get; }

	// Methods

	// RVA: 0x1C8A268 Offset: 0x1C8A268 VA: 0x1C8A268
	public bool get_ShowBtns() { }

	// RVA: 0x1C8A2C0 Offset: 0x1C8A2C0 VA: 0x1C8A2C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C8A364 Offset: 0x1C8A364 VA: 0x1C8A364 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C8A630 Offset: 0x1C8A630 VA: 0x1C8A630 Slot: 56
	public virtual void GetRewardGridPosAndPivot(out Vector3 pos, out Nullable<UIWidget.Pivot> pivot) { }

	// RVA: 0x1C8A6B4 Offset: 0x1C8A6B4 VA: 0x1C8A6B4 Slot: 57
	public virtual Vector3 GetExtraItemPos() { }

	// RVA: 0x1C8A740 Offset: 0x1C8A740 VA: 0x1C8A740 Slot: 58
	public virtual Vector3 GetAutoOpenBoxBundleVFXPos() { }

	// RVA: 0x1C8A804 Offset: 0x1C8A804 VA: 0x1C8A804
	public Vector3 GetBottomPos() { }

	// RVA: 0x1C8A864 Offset: 0x1C8A864 VA: 0x1C8A864 Slot: 59
	public virtual void SetUserData(object userData) { }

	// RVA: 0x1C8A93C Offset: 0x1C8A93C VA: 0x1C8A93C
	private void ApplyBackgroundAdType(AdType backgroundAdType) { }

	// RVA: 0x1C8AA5C Offset: 0x1C8AA5C VA: 0x1C8AA5C Slot: 60
	protected virtual string GetGuideBtnSpriteName() { }

	// RVA: 0x1C8AADC Offset: 0x1C8AADC VA: 0x1C8AADC Slot: 61
	protected virtual string GetNormalBtnSpriteName() { }

	// RVA: 0x1C8AB5C Offset: 0x1C8AB5C VA: 0x1C8AB5C Slot: 62
	protected virtual UIAtlas GetGuideBtnSpriteAtlas() { }

	// RVA: 0x1C8ABB4 Offset: 0x1C8ABB4 VA: 0x1C8ABB4 Slot: 63
	protected virtual UIAtlas GetNormalBtnSpriteAtlas() { }

	// RVA: 0x1C8AC0C Offset: 0x1C8AC0C VA: 0x1C8AC0C Slot: 64
	public virtual void AdjustBtnStyle(bool GuideOnLeft = false) { }

	// RVA: 0x1C8B044 Offset: 0x1C8B044 VA: 0x1C8B044 Slot: 65
	public virtual Color GetFastEquipDisableColor() { }

	// RVA: 0x1C8B0A4 Offset: 0x1C8B0A4 VA: 0x1C8B0A4 Slot: 66
	public virtual bool UseGlassBG() { }

	// RVA: 0x1C8B0F8 Offset: 0x1C8B0F8 VA: 0x1C8B0F8 Slot: 67
	public virtual void OnLastWndOpen() { }

	// RVA: 0x1C8B14C Offset: 0x1C8B14C VA: 0x1C8B14C Slot: 68
	public virtual void OnNavigationBack() { }

	// RVA: 0x1C8B1A0 Offset: 0x1C8B1A0 VA: 0x1C8B1A0 Slot: 69
	public virtual void OnNavigationClosed() { }

	// RVA: 0x1C8B1F4 Offset: 0x1C8B1F4 VA: 0x1C8B1F4
	public void .ctor() { }

	// RVA: 0x1C8B28C Offset: 0x1C8B28C VA: 0x1C8B28C
	public void <>iFixBaseProxy_OnUIInit() { }
}
