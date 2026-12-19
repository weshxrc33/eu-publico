// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAnniversary10CollectionActivityDetailController : UIPopupWindowController // TypeDefIndex: 15852
{

	// Fields
	public const int ACTIVITY_STATE_ACTIVE = 0;
	public const int ACTIVITY_STATE_COMING = 1;
	public const int ACTIVITY_STATE_FINISHED = 2;
	private const string DETAIL_IN_ANIMATION = "UIFX_UIAnniversary10CollectionActivityDetail_in";
	private const string DETAIL_OUT_ANIMATION = "UIFX_UIAnniversary10CollectionActivityDetail_out";
	private bool m_IsExiting; // 0xF0
	private UIAnniversary10CollectionActivityDetailView m_View; // 0xF8
	private Anniversary10CollectionActivityDetailData m_Data; // 0x100
	private readonly List<UIAnniversary10CollectionActivityDetailTagController> m_TagControllers; // 0x108
	private UIModelAnniversary10Collection m_Model; // 0x110
	private TenthActivitySysConfigDesc m_ActivityDesc; // 0x118

	// Methods

	// RVA: 0x1B16AF0 Offset: 0x1B16AF0 VA: 0x1B16AF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B16B9C Offset: 0x1B16B9C VA: 0x1B16B9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B1727C Offset: 0x1B1727C VA: 0x1B1727C Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1B172D4 Offset: 0x1B172D4 VA: 0x1B172D4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1B17390 Offset: 0x1B17390 VA: 0x1B17390
	private void Update() { }

	// RVA: 0x1B17454 Offset: 0x1B17454 VA: 0x1B17454 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1B176A0 Offset: 0x1B176A0 VA: 0x1B176A0
	public void SetData(object data) { }

	// RVA: 0x1B1790C Offset: 0x1B1790C VA: 0x1B1790C
	public void SetActivity(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x1B179EC Offset: 0x1B179EC VA: 0x1B179EC
	private void RefreshActivity() { }

	// RVA: 0x1B177A8 Offset: 0x1B177A8 VA: 0x1B177A8
	private void RefreshView() { }

	// RVA: 0x1B17E64 Offset: 0x1B17E64 VA: 0x1B17E64
	private int NormalizeState(int state) { }

	// RVA: 0x1B17EC8 Offset: 0x1B17EC8 VA: 0x1B17EC8
	private void RefreshState(int state) { }

	// RVA: 0x1B18060 Offset: 0x1B18060 VA: 0x1B18060
	private void RefreshMedia() { }

	// RVA: 0x1B18284 Offset: 0x1B18284 VA: 0x1B18284
	private void RefreshTags() { }

	// RVA: 0x1B185FC Offset: 0x1B185FC VA: 0x1B185FC
	private void AddTag(string text, string color) { }

	// RVA: 0x1B17514 Offset: 0x1B17514 VA: 0x1B17514
	private void ClearTagControllers() { }

	// RVA: 0x1B18494 Offset: 0x1B18494 VA: 0x1B18494
	private void RefreshGoButton(int state) { }

	// RVA: 0x1B1856C Offset: 0x1B1856C VA: 0x1B1856C
	private void RefreshLayout() { }

	// RVA: 0x1B16F28 Offset: 0x1B16F28 VA: 0x1B16F28
	private void ResetView() { }

	// RVA: 0x1B18B1C Offset: 0x1B18B1C VA: 0x1B18B1C
	private void OnCloseClick() { }

	// RVA: 0x1B18BFC Offset: 0x1B18BFC VA: 0x1B18BFC
	private void OnVideoJumpClick() { }

	// RVA: 0x1B18E58 Offset: 0x1B18E58 VA: 0x1B18E58
	private void OnGoClick() { }

	// RVA: 0x1B19028 Offset: 0x1B19028 VA: 0x1B19028
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1B190B4 Offset: 0x1B190B4 VA: 0x1B190B4
	private void <RefreshActivity>b__19_0() { }

	// RVA: 0x1B190D8 Offset: 0x1B190D8 VA: 0x1B190D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B190E0 Offset: 0x1B190E0 VA: 0x1B190E0
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1B190E8 Offset: 0x1B190E8 VA: 0x1B190E8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1B190F0 Offset: 0x1B190F0 VA: 0x1B190F0
	public void <>iFixBaseProxy_OnUIClose() { }
}
