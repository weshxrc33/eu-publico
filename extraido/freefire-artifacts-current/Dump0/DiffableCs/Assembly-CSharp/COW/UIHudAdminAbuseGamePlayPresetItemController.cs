// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayPresetItemController : UIBaseController // TypeDefIndex: 15750
{

	// Fields
	private const int MaxRewardCount = 2;
	private const int MaxPickUpCount = 3;
	private UIHudAdminAbuseGamePlayPresetItemView m_View; // 0xB0
	private JBLCLFCNFAK m_Data; // 0xB8
	private bool m_IsSelected; // 0xC0
	private IGODHBIMNNH m_SkillType; // 0xC4
	private KCJACPDJNPE m_TargetSelect; // 0xC8
	private int m_Duration; // 0xCC
	private string m_SkillNameKey; // 0xD0
	private ResourceID m_SkillIcon; // 0xD8
	private string m_Description; // 0xE0
	private NLFBGKKJJOD m_ParamData; // 0xE8
	private GameObject[] m_PickUpSlots; // 0xF0
	private readonly List<GEEPPNFKBFO> m_ShowRewardConfigs; // 0xF8
	private readonly List<PIGKOBJBJMP> m_ShowPickUpConfigs; // 0x100
	private readonly List<UIStandardItemMiniController> m_RewardItems; // 0x108
	private readonly List<UIHudAdminAbuseGamePlayPickupItemController> m_GridPickUpItems; // 0x110
	private readonly List<UIHudAdminAbuseGamePlayPickupItemController> m_SlotPickUpItems; // 0x118
	private bool m_OnGoingHintActive; // 0x120
	private uint m_OnGoingHintEndTimeMs; // 0x124
	private int m_OnGoingHintLastSeconds; // 0x128
	public Action OnClicked; // 0x130
	[CompilerGenerated]
	private bool <EnableOnGoingHint>k__BackingField; // 0x138
	[CompilerGenerated]
	private bool <EnableUnavailableHint>k__BackingField; // 0x139

	// Properties
	public bool EnableOnGoingHint { get; set; }
	public bool EnableUnavailableHint { get; set; }
	public JBLCLFCNFAK Data { get; }
	public bool IsUnavailable { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1A9CDE4 Offset: 0x1A9CDE4 VA: 0x1A9CDE4
	public bool get_EnableOnGoingHint() { }

	[CompilerGenerated]
	// RVA: 0x1A9CDEC Offset: 0x1A9CDEC VA: 0x1A9CDEC
	public void set_EnableOnGoingHint(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1A9CDF4 Offset: 0x1A9CDF4 VA: 0x1A9CDF4
	public bool get_EnableUnavailableHint() { }

	[CompilerGenerated]
	// RVA: 0x1A9CDFC Offset: 0x1A9CDFC VA: 0x1A9CDFC
	public void set_EnableUnavailableHint(bool value) { }

	// RVA: 0x1A9CE04 Offset: 0x1A9CE04 VA: 0x1A9CE04
	public JBLCLFCNFAK get_Data() { }

	// RVA: 0x1A9CE5C Offset: 0x1A9CE5C VA: 0x1A9CE5C
	public bool get_IsUnavailable() { }

	// RVA: 0x1A9CF14 Offset: 0x1A9CF14 VA: 0x1A9CF14
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A9CFC0 Offset: 0x1A9CFC0 VA: 0x1A9CFC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A9D43C Offset: 0x1A9D43C VA: 0x1A9D43C Slot: 33
	protected override void OnUIDestroy() { }

	[IDTag(1)]
	// RVA: 0x1A9D4A8 Offset: 0x1A9D4A8 VA: 0x1A9D4A8
	public void SetData(JBLCLFCNFAK data) { }

	[IDTag(0)]
	// RVA: 0x1A9DE58 Offset: 0x1A9DE58 VA: 0x1A9DE58
	public void SetData(NJNJIKMMBGK data) { }

	// RVA: 0x1A9D618 Offset: 0x1A9D618 VA: 0x1A9D618
	private void RefreshUI() { }

	// RVA: 0x1A9EA8C Offset: 0x1A9EA8C VA: 0x1A9EA8C
	public void RefreshOnGoingHint() { }

	// RVA: 0x1A9EBEC Offset: 0x1A9EBEC VA: 0x1A9EBEC
	public void RefreshOnGoingCountDown(float serverTime) { }

	// RVA: 0x1A9D37C Offset: 0x1A9D37C VA: 0x1A9D37C
	private void SetOnGoingHintActive(bool active) { }

	// RVA: 0x1A9E4B4 Offset: 0x1A9E4B4 VA: 0x1A9E4B4
	private bool RefreshRewards(bool allowShow) { }

	// RVA: 0x1A9DF44 Offset: 0x1A9DF44 VA: 0x1A9DF44
	private bool RefreshPickUps() { }

	// RVA: 0x1A9ED0C Offset: 0x1A9ED0C VA: 0x1A9ED0C
	private UIStandardItemMiniController GetRewardItem(int index) { }

	// RVA: 0x1A9EF08 Offset: 0x1A9EF08 VA: 0x1A9EF08
	private UIHudAdminAbuseGamePlayPickupItemController GetGridPickUpItem(int index) { }

	// RVA: 0x1A9F0E4 Offset: 0x1A9F0E4 VA: 0x1A9F0E4
	private UIHudAdminAbuseGamePlayPickupItemController GetSlotPickUpItem(int index) { }

	// RVA: 0x1A9D5A0 Offset: 0x1A9D5A0 VA: 0x1A9D5A0
	public void SetSelected(bool selected) { }

	// RVA: 0x1A9CB00 Offset: 0x1A9CB00 VA: 0x1A9CB00
	public float PlayExecutionAnimation(int index) { }

	// RVA: 0x1A9F2D4 Offset: 0x1A9F2D4 VA: 0x1A9F2D4
	public void PlayExecutionResultAnimation() { }

	// RVA: 0x1A9F3C4 Offset: 0x1A9F3C4 VA: 0x1A9F3C4
	public float PlayRefreshAnimation(bool playAnimation) { }

	// RVA: 0x1A9FA24 Offset: 0x1A9FA24 VA: 0x1A9FA24
	private void OnSelectBtnClick() { }

	// RVA: 0x1A9FB7C Offset: 0x1A9FB7C VA: 0x1A9FB7C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1A9FD60 Offset: 0x1A9FD60 VA: 0x1A9FD60
	private void <OnUIInit>b__35_0() { }

	// RVA: 0x1A9FDB0 Offset: 0x1A9FDB0 VA: 0x1A9FDB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A9FDB8 Offset: 0x1A9FDB8 VA: 0x1A9FDB8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass43_0 // TypeDefIndex: 15749
{

	// Fields
	public BaseItemInfo itemInfo; // 0x10
	public UIStandardItemMiniController rewardItem; // 0x18

	// Methods

	// RVA: 0x1A9ED04 Offset: 0x1A9ED04 VA: 0x1A9ED04
	public void .ctor() { }

	// RVA: 0x1A9FDC0 Offset: 0x1A9FDC0 VA: 0x1A9FDC0
	internal void <RefreshRewards>b__0() { }
}
