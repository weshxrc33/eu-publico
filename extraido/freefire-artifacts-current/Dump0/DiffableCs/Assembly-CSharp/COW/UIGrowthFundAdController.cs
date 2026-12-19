// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGrowthFundAdController : UIPopupWindowController // TypeDefIndex: 21036
{

	// Fields
	private UIGrowthFundAdView m_View; // 0xF0
	public const string SHOW_GROWTH_AD = "show_growth_ad";
	private uint m_DelayCall; // 0xF8
	private UIGrowthFundAdController.EAdType m_Type; // 0xFC
	private UIModelPayment m_Payment; // 0x100

	// Methods

	// RVA: 0x3396384 Offset: 0x3396384 VA: 0x3396384
	public static ResourceID GetResourceID() { }

	// RVA: 0x3396430 Offset: 0x3396430 VA: 0x3396430 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3396490 Offset: 0x3396490 VA: 0x3396490 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x339680C Offset: 0x339680C VA: 0x339680C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33968D0 Offset: 0x33968D0 VA: 0x33968D0
	private void OnFinish() { }

	// RVA: 0x3396AB8 Offset: 0x3396AB8 VA: 0x3396AB8
	private void OnBtnClose() { }

	// RVA: 0x3396B54 Offset: 0x3396B54 VA: 0x3396B54
	private void OnGotoNavigation() { }

	// RVA: 0x3396C3C Offset: 0x3396C3C VA: 0x3396C3C
	public void SetData(bool needGrowthFund = true) { }

	// RVA: 0x339761C Offset: 0x339761C VA: 0x339761C
	public void UpdateUrlAndEndTime(string url, uint endTime) { }

	// RVA: 0x3397AA4 Offset: 0x3397AA4 VA: 0x3397AA4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3397AAC Offset: 0x3397AAC VA: 0x3397AAC
	private void <OnFinish>b__10_0() { }

	[CompilerGenerated]
	// RVA: 0x3397B5C Offset: 0x3397B5C VA: 0x3397B5C
	private void <UpdateUrlAndEndTime>b__14_0(ResultTextureInfo texture) { }

	[CompilerGenerated]
	// RVA: 0x3397C34 Offset: 0x3397C34 VA: 0x3397C34
	private void <UpdateUrlAndEndTime>b__14_1(ResultTextureInfo texture) { }

	[CompilerGenerated]
	// RVA: 0x3397D0C Offset: 0x3397D0C VA: 0x3397D0C
	private void <UpdateUrlAndEndTime>b__14_2(ResultTextureInfo texture) { }

	// RVA: 0x3397DE4 Offset: 0x3397DE4 VA: 0x3397DE4
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x3397DEC Offset: 0x3397DEC VA: 0x3397DEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3397DF4 Offset: 0x3397DF4 VA: 0x3397DF4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAdType // TypeDefIndex: 21035
{

	// Fields
	public int value__; // 0x0
	public const UIGrowthFundAdController.EAdType NewbieAndGrowthFund = 1;
	public const UIGrowthFundAdController.EAdType GrowthFundNotBought = 2;
	public const UIGrowthFundAdController.EAdType GrowthFundHasBought = 3;
	public const UIGrowthFundAdController.EAdType NewbieOnly = 4;
}
