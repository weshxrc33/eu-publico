// Dll : Assembly-CSharp.dll
// Namespace: COW
[Obsolete("Use BaseItemView2 instead.")]
public class BaseItemView : BaseItemView2 // TypeDefIndex: 24428
{

	// Fields
	[SerializeField]
	private UIUtils.SpriteScaleType m_SpriteFixedType; // 0x118
	public bool m_ItemUsePerfect; // 0x11C
	public UISprite m_ItemBigIconSprite; // 0x120
	public UISprite m_TreasureBoxSprite; // 0x128
	public UISprite m_BackpackSprite; // 0x130
	public UISprite m_ParachuteSprite; // 0x138
	public UISprite m_HeadPicSprite; // 0x140
	public UISprite m_CallSignSprite; // 0x148
	public UISprite m_BundleSprite; // 0x150
	public UISprite m_ClothesSprite; // 0x158
	public UISprite m_SurfboardSprite; // 0x160
	public UISprite m_GrowthCardSprite; // 0x168
	public UISprite m_DebrisSprite; // 0x170
	public UISprite m_VirtualSprite; // 0x178
	public UISprite m_WeaponSprite; // 0x180
	public UISprite m_SuitWeaponSprite; // 0x188
	public UISprite m_VehicleSprite; // 0x190
	public UISprite m_AvatarSprite; // 0x198
	public UISprite m_EmoteSprite; // 0x1A0
	public UISprite m_PetAnimSprite; // 0x1A8
	public UISprite m_VoucherSprite; // 0x1B0
	public UISprite m_RedEnvelopeSprite; // 0x1B8
	public UISprite m_FlightSprite; // 0x1C0
	public bool m_UseBigIcon; // 0x1C8

	// Methods

	// RVA: 0x439D734 Offset: 0x439D734 VA: 0x439D734
	private void Awake() { }

	// RVA: 0x439E3A4 Offset: 0x439E3A4 VA: 0x439E3A4
	private void SetCustomizedIconInfos() { }

	// RVA: 0x439F270 Offset: 0x439F270 VA: 0x439F270
	private void SetCustomizedIconInfo(UISprite tarSprite, uint itemType, uint subType = 0, uint additionalFlag = 0) { }

	// RVA: 0x439F4A8 Offset: 0x439F4A8 VA: 0x439F4A8
	private BaseItemViewIconInfo MakeIconInfo(UISprite tarSprite) { }

	// RVA: 0x439E8DC Offset: 0x439E8DC VA: 0x439E8DC
	private void CloseAllIcons() { }

	// RVA: 0x439F5D8 Offset: 0x439F5D8 VA: 0x439F5D8 Slot: 8
	public virtual void SetViewData(BaseItemInfo m_Data) { }

	// RVA: 0x439F648 Offset: 0x439F648 VA: 0x439F648 Slot: 7
	protected override void SetDimensionsWithoutCustomized(UISprite icon, Vector2 size) { }

	// RVA: 0x439E7F8 Offset: 0x439E7F8 VA: 0x439E7F8
	private Vector2 GetDefaultSpriteScale() { }

	// RVA: 0x439E344 Offset: 0x439E344 VA: 0x439E344
	private UISprite GetDefaultSprite() { }

	// RVA: 0x439F70C Offset: 0x439F70C VA: 0x439F70C
	public void .ctor() { }

	// RVA: 0x439F720 Offset: 0x439F720 VA: 0x439F720
	public void <>iFixBaseProxy_SetDimensionsWithoutCustomized(UISprite P0, Vector2 P1) { }
}
