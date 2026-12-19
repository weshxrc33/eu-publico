// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAnniversary10CollectionActivityInfoController : UIBaseController // TypeDefIndex: 15856
{

	// Fields
	public const int ACTIVITY_STATE_ACTIVE = 0;
	public const int ACTIVITY_STATE_COMING = 1;
	public const int ACTIVITY_STATE_FINISHED = 2;
	private const string DETAIL_IN_ANIMATION = "UIFX_UIAnniversary10CollectionActivityDetail_in";
	private UIAnniversary10CollectionActivityInfoView m_View; // 0xB0
	private Anniversary10CollectionActivityInfoData m_Data; // 0xB8
	private readonly List<UIAnniversary10CollectionActivityDetailTagController> m_TagControllers; // 0xC0
	private UIModelAnniversary10Collection m_Model; // 0xC8
	private TenthActivitySysConfigDesc m_ActivityDesc; // 0xD0
	private UIClickMask m_ClickMask; // 0xD8
	private UITurntableItemController m_TurntableItem; // 0xE0
	private UIWidget m_CloseMaskWidget; // 0xE8
	private Action m_OnCloseMask; // 0xF0
	private uint m_RepositionTagsDelayCall; // 0xF8

	// Methods

	// RVA: 0x1B19724 Offset: 0x1B19724 VA: 0x1B19724
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B197D0 Offset: 0x1B197D0 VA: 0x1B197D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B19DB0 Offset: 0x1B19DB0 VA: 0x1B19DB0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1B19FBC Offset: 0x1B19FBC VA: 0x1B19FBC
	private void Update() { }

	// RVA: 0x1B1A42C Offset: 0x1B1A42C VA: 0x1B1A42C
	private void RepositionTagsAfterAnimation() { }

	// RVA: 0x1B1A4F0 Offset: 0x1B1A4F0 VA: 0x1B1A4F0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1B1A8C8 Offset: 0x1B1A8C8 VA: 0x1B1A8C8
	public void SetCloseMaskArea(UIWidget viewport, Action onClose) { }

	// RVA: 0x1B1AAAC Offset: 0x1B1AAAC VA: 0x1B1AAAC
	private bool CanCheckCloseMask() { }

	// RVA: 0x1B1AE38 Offset: 0x1B1AE38 VA: 0x1B1AE38
	private void OnCloseMaskClick() { }

	// RVA: 0x1B1A6C0 Offset: 0x1B1A6C0 VA: 0x1B1A6C0
	private void ClearClickMask() { }

	// RVA: 0x1B1AEC8 Offset: 0x1B1AEC8 VA: 0x1B1AEC8
	public void SetData(object data) { }

	// RVA: 0x1B1B0F8 Offset: 0x1B1B0F8 VA: 0x1B1B0F8
	public void SetActivity(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x1B1A04C Offset: 0x1B1A04C VA: 0x1B1A04C
	private void RefreshActivity() { }

	// RVA: 0x1B1AFD0 Offset: 0x1B1AFD0 VA: 0x1B1AFD0
	private void RefreshView() { }

	// RVA: 0x1B1B1D8 Offset: 0x1B1B1D8 VA: 0x1B1B1D8
	private int NormalizeState(int state) { }

	// RVA: 0x1B1B23C Offset: 0x1B1B23C VA: 0x1B1B23C
	private void RefreshState(int state) { }

	// RVA: 0x1B1B388 Offset: 0x1B1B388 VA: 0x1B1B388
	private void RefreshMedia() { }

	// RVA: 0x1B1B590 Offset: 0x1B1B590 VA: 0x1B1B590
	private void RefreshTags() { }

	// RVA: 0x1B1BA24 Offset: 0x1B1BA24 VA: 0x1B1BA24
	private void AddTag(string text, string color) { }

	// RVA: 0x1B1A73C Offset: 0x1B1A73C VA: 0x1B1A73C
	private void ClearTagControllers() { }

	// RVA: 0x1B1B7BC Offset: 0x1B1B7BC VA: 0x1B1B7BC
	private void RefreshGoButton(int state) { }

	// RVA: 0x1B1B894 Offset: 0x1B1B894 VA: 0x1B1B894
	private void RefreshLayout() { }

	// RVA: 0x1B19ACC Offset: 0x1B19ACC VA: 0x1B19ACC
	private void ResetView() { }

	// RVA: 0x1B1BD64 Offset: 0x1B1BD64 VA: 0x1B1BD64
	private void OnVideoJumpClick() { }

	// RVA: 0x1B1BFC0 Offset: 0x1B1BFC0 VA: 0x1B1BFC0
	private void OnGoClick() { }

	// RVA: 0x1B1C190 Offset: 0x1B1C190 VA: 0x1B1C190
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1B1C248 Offset: 0x1B1C248 VA: 0x1B1C248
	private void <RefreshActivity>b__26_0() { }

	// RVA: 0x1B1C26C Offset: 0x1B1C26C VA: 0x1B1C26C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B1C274 Offset: 0x1B1C274 VA: 0x1B1C274
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1B1C27C Offset: 0x1B1C27C VA: 0x1B1C27C
	public void <>iFixBaseProxy_OnUIClose() { }
}
