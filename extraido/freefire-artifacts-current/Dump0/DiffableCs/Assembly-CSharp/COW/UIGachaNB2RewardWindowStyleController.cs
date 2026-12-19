// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaNB2RewardWindowStyleController : UIBaseController // TypeDefIndex: 14683
{

	// Fields
	public UIGachaNB2RewardWnd_BGStyleView m_View; // 0xB0
	protected Vector3 m_RewardGridPos; // 0xB8
	protected Vector3 m_ButtomPos; // 0xC4
	protected bool m_ShowBtns; // 0xD0
	private const float STANDARD_ITEM_MAXB_HALFHEIGHT = 86;

	// Properties
	public bool ShowBtns { get; }

	// Methods

	// RVA: 0x16ACAC4 Offset: 0x16ACAC4 VA: 0x16ACAC4
	public bool get_ShowBtns() { }

	// RVA: 0x16ACB1C Offset: 0x16ACB1C VA: 0x16ACB1C
	public static ResourceID GetResourceID() { }

	// RVA: 0x16ACBC8 Offset: 0x16ACBC8 VA: 0x16ACBC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16ACEE8 Offset: 0x16ACEE8 VA: 0x16ACEE8 Slot: 56
	public virtual void GetRewardGridPosAndPivot(out Vector3 pos, out Nullable<UIWidget.Pivot> pivot) { }

	// RVA: 0x16ACF6C Offset: 0x16ACF6C VA: 0x16ACF6C Slot: 57
	public virtual Vector3 GetExtraItemPos() { }

	// RVA: 0x16ACFF8 Offset: 0x16ACFF8 VA: 0x16ACFF8 Slot: 58
	public virtual Vector3 GetAutoOpenBoxBundleVFXPos() { }

	// RVA: 0x16AD0BC Offset: 0x16AD0BC VA: 0x16AD0BC
	public Vector3 GetBottomPos() { }

	// RVA: 0x16AD11C Offset: 0x16AD11C VA: 0x16AD11C Slot: 59
	public virtual void SetUserData(object userData) { }

	// RVA: 0x16AD178 Offset: 0x16AD178 VA: 0x16AD178 Slot: 60
	protected virtual string GetGuideBtnSpriteName() { }

	// RVA: 0x16AD1F8 Offset: 0x16AD1F8 VA: 0x16AD1F8 Slot: 61
	protected virtual string GetNormalBtnSpriteName() { }

	// RVA: 0x16AD278 Offset: 0x16AD278 VA: 0x16AD278 Slot: 62
	protected virtual UIAtlas GetGuideBtnSpriteAtlas() { }

	// RVA: 0x16AD2D0 Offset: 0x16AD2D0 VA: 0x16AD2D0 Slot: 63
	protected virtual UIAtlas GetNormalBtnSpriteAtlas() { }

	// RVA: 0x16AD328 Offset: 0x16AD328 VA: 0x16AD328 Slot: 64
	public virtual void AdjustBtnStyle(bool GuideOnLeft = false) { }

	// RVA: 0x16AD760 Offset: 0x16AD760 VA: 0x16AD760 Slot: 65
	public virtual Color GetFastEquipDisableColor() { }

	// RVA: 0x16AD7C0 Offset: 0x16AD7C0 VA: 0x16AD7C0 Slot: 66
	public virtual void OnLastWndOpen() { }

	// RVA: 0x16AD814 Offset: 0x16AD814 VA: 0x16AD814 Slot: 67
	public virtual void OnNavigationBack() { }

	// RVA: 0x16AD868 Offset: 0x16AD868 VA: 0x16AD868 Slot: 68
	public virtual void OnNavigationClosed() { }

	// RVA: 0x16AD8BC Offset: 0x16AD8BC VA: 0x16AD8BC
	public void .ctor() { }

	// RVA: 0x16AD954 Offset: 0x16AD954 VA: 0x16AD954
	public void <>iFixBaseProxy_OnUIInit() { }
}
