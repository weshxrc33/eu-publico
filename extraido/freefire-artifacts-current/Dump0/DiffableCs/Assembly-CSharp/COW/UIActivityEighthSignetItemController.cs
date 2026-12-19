// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityEighthSignetItemController : UIActivityContentController // TypeDefIndex: 15324
{

	// Fields
	protected const string ActivityGetHit = "T_49_ZP_EIGHTH_SIGNET_SYS_GETEGG";
	private UIActivityEighthSignetItemView m_View; // 0xB0
	private UIActivityEighthSignetItemContentController.Data m_Data; // 0xB8
	private UIActivityEighthSignetItemContentController.State m_PageState; // 0xC0
	private EActivity.State m_ActivityState; // 0xC4
	private EActivity.State m_ActivitySpecialState; // 0xC8
	private UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0xCC
	private uint DelayCallID; // 0xD0
	private bool m_Complete; // 0xD4
	private UIModelActivity m_Model; // 0xD8
	private uint m_ShowFirstMission; // 0xE0
	private Action m_GuideCallback; // 0xE8
	public const uint CDN_SIGNET_ITEM_BG = 20250007;
	public const uint CDN_SIGNET_DETAIL_BG = 20250008;
	public const uint CDN_SHARE_ITEM_NEW = 20250021;
	protected static readonly Vector3 EggInfoPosLeft; // 0x0
	protected static readonly Vector3 EggInfoPosRight; // 0xC

	// Methods

	// RVA: 0x193B234 Offset: 0x193B234 VA: 0x193B234
	public static ResourceID GetResourceID() { }

	// RVA: 0x193B2D8 Offset: 0x193B2D8 VA: 0x193B2D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x193B700 Offset: 0x193B700 VA: 0x193B700 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x193A254 Offset: 0x193A254 VA: 0x193A254
	public void SetData(UIActivityEighthSignetItemContentController.Data data) { }

	// RVA: 0x193B8F8 Offset: 0x193B8F8 VA: 0x193B8F8
	protected void OnShowCdn() { }

	[IDTag(1)]
	// RVA: 0x193BF90 Offset: 0x193BF90 VA: 0x193BF90
	protected string GetCdnUrl(uint subTypeId) { }

	[IDTag(0)]
	// RVA: 0x193BC0C Offset: 0x193BC0C VA: 0x193BC0C
	protected string GetCdnUrl() { }

	// RVA: 0x193C100 Offset: 0x193C100 VA: 0x193C100
	public void PlayShowAnimation(int index) { }

	// RVA: 0x1939670 Offset: 0x1939670 VA: 0x1939670
	public EActivity.State GetState() { }

	// RVA: 0x193C28C Offset: 0x193C28C VA: 0x193C28C
	public void RefreshItemState() { }

	// RVA: 0x193C4FC Offset: 0x193C4FC VA: 0x193C4FC
	private void OnShowFirstEffect() { }

	// RVA: 0x193C804 Offset: 0x193C804 VA: 0x193C804
	public void RefreshSpecialItemState() { }

	// RVA: 0x193CB0C Offset: 0x193CB0C VA: 0x193CB0C
	protected bool IsShowEggInfoRight() { }

	// RVA: 0x193CB90 Offset: 0x193CB90 VA: 0x193CB90 Slot: 70
	protected virtual void OnOperate() { }

	// RVA: 0x193CE70 Offset: 0x193CE70 VA: 0x193CE70 Slot: 71
	protected virtual void OnClickItemMask() { }

	// RVA: 0x193D07C Offset: 0x193D07C VA: 0x193D07C Slot: 72
	protected virtual void OnClickDetailMask() { }

	// RVA: 0x193D0E4 Offset: 0x193D0E4 VA: 0x193D0E4 Slot: 73
	protected virtual void OnClickEggInfoMask() { }

	// RVA: 0x1938504 Offset: 0x1938504 VA: 0x1938504
	public UIWidget GetSightItemFingerItem() { }

	// RVA: 0x1938564 Offset: 0x1938564 VA: 0x1938564
	public UIWidget GetSightItemFingerText() { }

	// RVA: 0x193873C Offset: 0x193873C VA: 0x193873C
	public void SetGuideClickBack(Action callback) { }

	// RVA: 0x193D14C Offset: 0x193D14C VA: 0x193D14C Slot: 65
	public override void Reload() { }

	// RVA: 0x193D1F0 Offset: 0x193D1F0 VA: 0x193D1F0 Slot: 74
	public virtual void SetPageState(UIActivityEighthSignetItemContentController.State pageState) { }

	// RVA: 0x193D250 Offset: 0x193D250 VA: 0x193D250 Slot: 75
	public virtual void UpdateActiveState() { }

	// RVA: 0x193D2DC Offset: 0x193D2DC VA: 0x193D2DC
	protected void UpdateChildDepth(Transform trans, int depth) { }

	// RVA: 0x193B80C Offset: 0x193B80C VA: 0x193B80C
	protected void UpdateState() { }

	// RVA: 0x193B878 Offset: 0x193B878 VA: 0x193B878
	protected void UpdateEggState() { }

	// RVA: 0x193CFC4 Offset: 0x193CFC4 VA: 0x193CFC4
	protected void OnShowDetail() { }

	// RVA: 0x193D458 Offset: 0x193D458 VA: 0x193D458
	protected void OnShowSpecialInfo() { }

	// RVA: 0x193BE34 Offset: 0x193BE34 VA: 0x193BE34
	private bool LoadImageFromUrl(UINetworkTexture uINetworkTexture, string strUrl) { }

	// RVA: 0x193CC78 Offset: 0x193CC78 VA: 0x193CC78
	public void LogClick(string posfix, uint acitivtyId = 0) { }

	// RVA: 0x193D5E0 Offset: 0x193D5E0 VA: 0x193D5E0
	public void .ctor() { }

	// RVA: 0x193D668 Offset: 0x193D668 VA: 0x193D668
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x193D6C8 Offset: 0x193D6C8 VA: 0x193D6C8
	private bool <GetCdnUrl>b__23_0(AdvertDesc e) { }

	[CompilerGenerated]
	// RVA: 0x193D700 Offset: 0x193D700 VA: 0x193D700
	private bool <GetCdnUrl>b__23_1(AdvertDesc e) { }

	[CompilerGenerated]
	// RVA: 0x193D738 Offset: 0x193D738 VA: 0x193D738
	private bool <GetCdnUrl>b__23_2(AdvertDesc e) { }

	[CompilerGenerated]
	// RVA: 0x193D770 Offset: 0x193D770 VA: 0x193D770
	private void <PlayShowAnimation>b__24_0() { }

	[CompilerGenerated]
	// RVA: 0x193D7B0 Offset: 0x193D7B0 VA: 0x193D7B0
	private void <OnShowFirstEffect>b__27_0() { }

	[CompilerGenerated]
	// RVA: 0x193D8CC Offset: 0x193D8CC VA: 0x193D8CC
	private void <OnShowFirstEffect>b__27_3() { }

	[CompilerGenerated]
	// RVA: 0x193D920 Offset: 0x193D920 VA: 0x193D920
	private void <OnShowFirstEffect>b__27_1() { }

	[CompilerGenerated]
	// RVA: 0x193D948 Offset: 0x193D948 VA: 0x193D948
	private void <OnShowFirstEffect>b__27_2() { }

	[CompilerGenerated]
	// RVA: 0x193DA4C Offset: 0x193DA4C VA: 0x193DA4C
	private void <OnShowFirstEffect>b__27_4() { }

	// RVA: 0x193DA70 Offset: 0x193DA70 VA: 0x193DA70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x193DA78 Offset: 0x193DA78 VA: 0x193DA78
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x193DA80 Offset: 0x193DA80 VA: 0x193DA80
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 15323
{

	// Fields
	public uint subTypeId; // 0x10

	// Methods

	// RVA: 0x193C284 Offset: 0x193C284 VA: 0x193C284
	public void .ctor() { }

	// RVA: 0x193DAD4 Offset: 0x193DAD4 VA: 0x193DAD4
	internal bool <GetCdnUrl>b__0(AdvertDesc e) { }
}
