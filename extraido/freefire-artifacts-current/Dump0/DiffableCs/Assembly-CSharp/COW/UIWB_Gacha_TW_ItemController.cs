// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIWB_Gacha_TW_ItemController : UIBaseController // TypeDefIndex: 20854
{

	// Fields
	protected Action<int> m_onClickFunc; // 0xB0
	protected uint m_GachaID; // 0xB8
	protected UIWB_Gacha_TW_ItemView m_View; // 0xC0
	private UIModelGacha m_ModelGacha; // 0xC8
	protected int m_Idx; // 0xD0
	protected int m_RewardContainerIndex; // 0xD4
	protected GachaShowItem m_GachaShowItem; // 0xD8
	protected BaseItemInfo m_Info; // 0xE0
	private bool m_CDNReady; // 0xE8
	private bool m_HasQuantityLabelLocalPos; // 0xE9
	private Vector2 m_QuantityLabelLocalPos; // 0xEC
	private const int REWARD_SLOT_ROTATION_COUNT = 10;
	private const float REWARD_SLOT_ROTATION_STEP = -36;
	[CompilerGenerated]
	private uint <LayoutType>k__BackingField; // 0xF4

	// Properties
	public int Index { get; }
	public BaseItemInfo Info { get; }
	public uint LayoutType { get; set; }

	// Methods

	// RVA: 0x32B110C Offset: 0x32B110C VA: 0x32B110C
	public int get_Index() { }

	// RVA: 0x32B116C Offset: 0x32B116C VA: 0x32B116C
	public BaseItemInfo get_Info() { }

	// RVA: 0x32B11CC Offset: 0x32B11CC VA: 0x32B11CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x32B1280 Offset: 0x32B1280 VA: 0x32B1280 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32B1534 Offset: 0x32B1534 VA: 0x32B1534 Slot: 40
	public override void Hide() { }

	[CompilerGenerated]
	// RVA: 0x32B1794 Offset: 0x32B1794 VA: 0x32B1794
	private void set_LayoutType(uint value) { }

	[CompilerGenerated]
	// RVA: 0x32B179C Offset: 0x32B179C VA: 0x32B179C
	public uint get_LayoutType() { }

	// RVA: 0x32B17A4 Offset: 0x32B17A4 VA: 0x32B17A4
	public void SetLayoutType(uint layoutType) { }

	// RVA: 0x32B180C Offset: 0x32B180C VA: 0x32B180C
	public void SetRewardContainerIndex(int containerIndex) { }

	// RVA: 0x32B1874 Offset: 0x32B1874 VA: 0x32B1874
	public void SetQuantityLabelLocalPosition(Vector2 localPos) { }

	// RVA: 0x32B18F8 Offset: 0x32B18F8 VA: 0x32B18F8 Slot: 39
	public override void Show() { }

	// RVA: 0x32B1A70 Offset: 0x32B1A70 VA: 0x32B1A70
	public void InitOnClickFunc(Action<int> onClick) { }

	// RVA: 0x32B1AE0 Offset: 0x32B1AE0 VA: 0x32B1AE0
	protected void OnBtnTipClick() { }

	// RVA: 0x32B1B60 Offset: 0x32B1B60 VA: 0x32B1B60
	public void SetCDNReady(bool cndReady) { }

	// RVA: 0x32B1BF4 Offset: 0x32B1BF4 VA: 0x32B1BF4 Slot: 56
	public virtual void SetViewInfo(uint gachaID, int idx, GachaShowItem info, bool isShowDropUp = false) { }

	// RVA: 0x32B20EC Offset: 0x32B20EC VA: 0x32B20EC
	protected void ApplyQuantityLabelLocalPosition() { }

	// RVA: 0x32B234C Offset: 0x32B234C VA: 0x32B234C Slot: 57
	protected virtual void ApplyRewardSlotQualityBGRotation() { }

	// RVA: 0x32B23D4 Offset: 0x32B23D4 VA: 0x32B23D4
	protected void ApplyRewardSlotRotation(float rotationZ) { }

	// RVA: 0x32B25A8 Offset: 0x32B25A8 VA: 0x32B25A8
	private static void ApplySpriteRotationZ(UISprite sprite, float rotationZ) { }

	// RVA: 0x32B269C Offset: 0x32B269C VA: 0x32B269C
	private static void ApplyTransformRotationZ(Transform target, float rotationZ) { }

	// RVA: 0x32B2798 Offset: 0x32B2798 VA: 0x32B2798 Slot: 58
	protected virtual void SetQualityBG(int Quality, UISprite QualityBG, bool bRareItem) { }

	// RVA: 0x32B2A04 Offset: 0x32B2A04 VA: 0x32B2A04
	public void ShowView(UIWB_Gacha_TW_ItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x32B2CE0 Offset: 0x32B2CE0 VA: 0x32B2CE0
	protected void PlayTranslucentAudio() { }

	// RVA: 0x32B2E48 Offset: 0x32B2E48 VA: 0x32B2E48
	protected void PlayGetRewardAudio() { }

	// RVA: 0x32B2F28 Offset: 0x32B2F28 VA: 0x32B2F28 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x32B2F8C Offset: 0x32B2F8C VA: 0x32B2F8C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x32B2DC0 Offset: 0x32B2DC0 VA: 0x32B2DC0
	public void PlayIdleAnim() { }

	// RVA: 0x32B2C24 Offset: 0x32B2C24 VA: 0x32B2C24
	public void PlayLoopAnim() { }

	// RVA: 0x32B16AC Offset: 0x32B16AC VA: 0x32B16AC
	public void ResetAnim() { }

	// RVA: 0x32B2254 Offset: 0x32B2254 VA: 0x32B2254
	private void ResizeItemIconSize() { }

	// RVA: 0x32B2FF0 Offset: 0x32B2FF0 VA: 0x32B2FF0
	public void .ctor() { }

	// RVA: 0x32B30AC Offset: 0x32B30AC VA: 0x32B30AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32B30B4 Offset: 0x32B30B4 VA: 0x32B30B4
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x32B30BC Offset: 0x32B30BC VA: 0x32B30BC
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x32B30C4 Offset: 0x32B30C4 VA: 0x32B30C4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x32B30CC Offset: 0x32B30CC VA: 0x32B30CC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewStage // TypeDefIndex: 20853
{

	// Fields
	public int value__; // 0x0
	public const UIWB_Gacha_TW_ItemController.ViewStage NORMAL = 0;
	public const UIWB_Gacha_TW_ItemController.ViewStage TRANSLUCENT = 1;
	public const UIWB_Gacha_TW_ItemController.ViewStage HIGHLIGHT = 2;
	public const UIWB_Gacha_TW_ItemController.ViewStage SELECTED = 3;
	public const UIWB_Gacha_TW_ItemController.ViewStage GET_REWARD = 4;
}
