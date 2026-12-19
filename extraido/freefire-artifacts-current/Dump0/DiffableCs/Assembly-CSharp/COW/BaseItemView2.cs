// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BaseItemView2 : MonoBehaviour, IUIModelDataChangeObserver // TypeDefIndex: 24431
{

	// Fields
	protected bool m_WithoutResize; // 0x20
	protected bool m_UseBigIconRes; // 0x21
	protected bool m_MakePixelPerfect; // 0x22
	protected uint m_ScaleType; // 0x24
	protected Dictionary<uint, BaseItemViewIconInfo> m_CustomizedIconInfos; // 0x28
	public bool m_IsItemMini; // 0x30
	private bool m_UseOrigin; // 0x31
	private ResourceID m_lastSprite; // 0x34
	private bool m_ItemIsReady; // 0x38
	private bool m_IconDownloaded; // 0x39
	public UILabel m_ItemNameLabel; // 0x40
	public UISprite m_ItemIconSprite; // 0x48
	public bool m_OnlyUnDownloadIconShowOptionalIcon; // 0x50
	public bool m_DontShowItemOptional; // 0x51
	public UILabel m_QuantityLabel; // 0x58
	public UILabel m_VoucherLabel; // 0x60
	public bool m_QuantityIgnoreOne; // 0x68
	public bool m_ForceShowTime; // 0x69
	public UILabel m_QuantityLimitLabel; // 0x70
	public UIWidget[] m_QualityPerformances; // 0x78
	public GameObject m_ItemOptionalDownloadIcon; // 0x80
	public GameObject m_FlowLight; // 0x88
	public List<UISprite> m_ShadowSpriteList; // 0x90
	protected Vector3 m_DefaultPos; // 0x98
	protected Quaternion m_DefaultRot; // 0xA4
	protected Vector3 m_DefaultScale; // 0xB4
	protected Vector2 m_DefaultSize; // 0xC0
	protected BaseItemInfo m_Data; // 0xC8
	private Vector3 m_SpecificWeaponRotation; // 0xD0
	private Vector2 m_SpecificWeaponSize; // 0xDC
	private Vector2 m_SpecificWeaponSize2; // 0xE4
	private Vector3 m_SpecificWeaponPosition; // 0xEC
	private Vector2 m_SpecificBonusCardSize; // 0xF8
	private List<UIBaseModel> m_RegisterModel; // 0x100
	public UINetworkTexture m_ItemIconNetworkTex; // 0x108
	private UITexture m_ItemIconTex; // 0x110

	// Methods

	// RVA: 0x439F730 Offset: 0x439F730 VA: 0x439F730
	private void Awake() { }

	// RVA: 0x439FAD8 Offset: 0x439FAD8 VA: 0x439FAD8
	private void OnDestroy() { }

	// RVA: 0x439F924 Offset: 0x439F924 VA: 0x439F924
	protected void RegisterModel(UIBaseModel model, IUIModelDataChangeObserver observer) { }

	// RVA: 0x439FB38 Offset: 0x439FB38 VA: 0x439FB38
	private void UnRegisterModel() { }

	// RVA: 0x439FDE8 Offset: 0x439FDE8 VA: 0x439FDE8
	public void SetSpecificWeaponRotation(float x, float y, float z) { }

	// RVA: 0x439FE74 Offset: 0x439FE74 VA: 0x439FE74
	public void SetIconPosition(Vector3 position) { }

	// RVA: 0x439FF00 Offset: 0x439FF00 VA: 0x439FF00
	public void SetSpecificWeaponSize(int width, int height) { }

	// RVA: 0x439FF7C Offset: 0x439FF7C VA: 0x439FF7C
	public void SetSpecificWeaponSize2(int width, int height) { }

	// RVA: 0x439FFF8 Offset: 0x439FFF8 VA: 0x439FFF8
	public void SetSpecificWeaponPosition(float x, float y, float z) { }

	// RVA: 0x43A0084 Offset: 0x43A0084 VA: 0x43A0084
	public void SetSpecificBonusCardSize(int width, int height) { }

	// RVA: 0x43A0100 Offset: 0x43A0100 VA: 0x43A0100
	public void DisableDiscoloration() { }

	// RVA: 0x43A0290 Offset: 0x43A0290 VA: 0x43A0290
	public bool SetDiscolorationParent(Transform parent) { }

	// RVA: 0x43A0464 Offset: 0x43A0464 VA: 0x43A0464
	public void SetItemIconScale(float ratio) { }

	// RVA: 0x43A0500 Offset: 0x43A0500 VA: 0x43A0500
	public void SetItemIconState(bool state) { }

	// RVA: 0x43A05F8 Offset: 0x43A05F8 VA: 0x43A05F8
	public void SetItemTexState(bool state) { }

	// RVA: 0x43A06F0 Offset: 0x43A06F0 VA: 0x43A06F0
	public void SetItemIconSize(int x, int y) { }

	// RVA: 0x43A0774 Offset: 0x43A0774 VA: 0x43A0774
	protected uint MakeSpriteInfoKey(uint itemType, uint subType = 0, uint additionalFlag = 0) { }

	// RVA: 0x43A07FC Offset: 0x43A07FC VA: 0x43A07FC
	private BaseItemViewIconInfo GetCustomizedIconInfo(uint itemType, uint itemID = 0) { }

	// RVA: 0x43A0C20 Offset: 0x43A0C20 VA: 0x43A0C20
	private void AdjustCustomizedIcon(CSSharedItemData itemData, out bool foundCustomizedInfo) { }

	// RVA: 0x43A08F8 Offset: 0x43A08F8 VA: 0x43A08F8
	private uint GetSpriteInfoKey(uint itemType, uint itemID) { }

	// RVA: 0x43A0E28 Offset: 0x43A0E28 VA: 0x43A0E28 Slot: 6
	public virtual void SetViewData(BaseItemInfo data, bool useOriginal = true, Action onIconLoadFinished) { }

	// RVA: 0x43A2A24 Offset: 0x43A2A24 VA: 0x43A2A24
	public void SetQuantityLabelZero() { }

	// RVA: 0x43A0F98 Offset: 0x43A0F98 VA: 0x43A0F98
	protected void SetVoucherLabel(BaseItemInfo data) { }

	// RVA: 0x43A11C4 Offset: 0x43A11C4 VA: 0x43A11C4
	protected void SetQualityLabel() { }

	// RVA: 0x43A13C4 Offset: 0x43A13C4 VA: 0x43A13C4
	protected void SetQualityPerformances() { }

	// RVA: 0x43A1790 Offset: 0x43A1790 VA: 0x43A1790
	protected void SetIcon(BaseItemInfo data, bool useOriginal, Action onIconLoadFinished) { }

	// RVA: 0x43A3F48 Offset: 0x43A3F48 VA: 0x43A3F48
	private void SetDownloadIconShowState(ResourceID iconRes) { }

	// RVA: 0x43A3E3C Offset: 0x43A3E3C VA: 0x43A3E3C
	private void SetSpriteAlpha(UISprite sprite, float alpha) { }

	// RVA: 0x43A408C Offset: 0x43A408C VA: 0x43A408C
	public UISprite GetItemSprite() { }

	// RVA: 0x43A40E4 Offset: 0x43A40E4 VA: 0x43A40E4
	public void SetFlowLightEnable(bool b) { }

	// RVA: 0x43A3C4C Offset: 0x43A3C4C VA: 0x43A3C4C
	public void AdjustShadowPic(UISprite spr) { }

	// RVA: 0x43A41E4 Offset: 0x43A41E4 VA: 0x43A41E4
	protected void GetIconParamsToBeAdjusted(CSSharedItemData itemData, out Vector3 pos, out Quaternion rot, out Vector2 scale) { }

	// RVA: 0x43A38EC Offset: 0x43A38EC VA: 0x43A38EC
	public void AdjustIconByItem(CSSharedItemData itemData) { }

	// RVA: 0x43A3A70 Offset: 0x43A3A70 VA: 0x43A3A70
	private void AdjustIconBySpecialItem(ESpecialItemWithoutDataType specialItemType) { }

	// RVA: 0x43A49A0 Offset: 0x43A49A0 VA: 0x43A49A0 Slot: 7
	protected virtual void SetDimensionsWithoutCustomized(UISprite icon, Vector2 size) { }

	// RVA: 0x43A1530 Offset: 0x43A1530 VA: 0x43A1530
	protected void SetNetworkTexture(CustomCDNItemInfo info, Action onIconLoadFinished) { }

	// RVA: 0x43A4A4C Offset: 0x43A4A4C VA: 0x43A4A4C
	public void SetNetworkTextureDelay(CustomCDNItemInfo info) { }

	// RVA: 0x43A26A0 Offset: 0x43A26A0 VA: 0x43A26A0
	private void SetHippoCrisisItemView(BaseItemInfo data, Action onIconLoadFinished) { }

	// RVA: 0x43A4C4C Offset: 0x43A4C4C VA: 0x43A4C4C Slot: 4
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x43A4DF0 Offset: 0x43A4DF0 VA: 0x43A4DF0 Slot: 5
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x43A4E7C Offset: 0x43A4E7C VA: 0x43A4E7C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x43A5050 Offset: 0x43A5050 VA: 0x43A5050
	private void <SetNetworkTextureDelay>b__72_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 24430
{

	// Fields
	public BaseItemView2 <>4__this; // 0x10
	public Action onIconLoadFinished; // 0x18

	// Methods

	// RVA: 0x43A38E4 Offset: 0x43A38E4 VA: 0x43A38E4
	public void .ctor() { }

	// RVA: 0x43A515C Offset: 0x43A515C VA: 0x43A515C
	internal void <SetIcon>b__0() { }
}
