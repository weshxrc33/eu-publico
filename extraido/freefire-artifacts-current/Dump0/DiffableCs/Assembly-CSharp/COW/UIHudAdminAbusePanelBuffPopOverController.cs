// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAdminAbusePanelBuffPopOverController : UIPopupWindowController // TypeDefIndex: 15793
{

	// Fields
	private UIHudAdminAbusePanelBuffPopOverView m_View; // 0xF0
	private UIModelAdminAbuse m_Model; // 0xF8
	private HMGPJFPFGNN m_PlayerID; // 0x100
	private readonly List<uint> m_BuffIDs; // 0x118
	private readonly List<uint> m_ItemBuffIDs; // 0x120
	private readonly List<UIHudAdminAbusePanelBuffPopOverBuffItem> m_Items; // 0x128
	private UIClickMask m_ClickMask; // 0x130
	private UISprite m_Background; // 0x138
	private UIWidget m_DragArea; // 0x140
	private Vector4 m_MaxClipRegion; // 0x148
	private int m_MaxBackgroundHeight; // 0x158
	private Vector3 m_BackgroundPosition; // 0x15C
	private Vector3 m_DragAreaPosition; // 0x168
	private float m_ShortListTopPadding; // 0x174
	private const float ShortListBottomPadding = 4;
	private bool m_ItemCreationPending; // 0x178
	private Vector3 m_AnchorPosition; // 0x17C

	// Methods

	// RVA: 0x1ADE448 Offset: 0x1ADE448 VA: 0x1ADE448
	public static ResourceID GetResourceID() { }

	// RVA: 0x1ADE4F4 Offset: 0x1ADE4F4 VA: 0x1ADE4F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1ADE9F8 Offset: 0x1ADE9F8 VA: 0x1ADE9F8 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1AD4A74 Offset: 0x1AD4A74 VA: 0x1AD4A74
	public void SetViewData(HMGPJFPFGNN playerID, Vector3 anchorPosition) { }

	// RVA: 0x1ADEA50 Offset: 0x1ADEA50 VA: 0x1ADEA50
	private void QueueItemCreation() { }

	// RVA: 0x1ADF010 Offset: 0x1ADF010 VA: 0x1ADF010
	private void Update() { }

	// RVA: 0x1ADEC28 Offset: 0x1ADEC28 VA: 0x1ADEC28
	private void SetPosition(Vector3 anchorPosition) { }

	// RVA: 0x1ADF1F0 Offset: 0x1ADF1F0 VA: 0x1ADF1F0 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x1ADF26C Offset: 0x1ADF26C VA: 0x1ADF26C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1ADF3AC Offset: 0x1ADF3AC VA: 0x1ADF3AC
	private void <QueueItemCreation>b__21_0(Action finished) { }

	[CompilerGenerated]
	// RVA: 0x1ADF730 Offset: 0x1ADF730 VA: 0x1ADF730
	private bool <QueueItemCreation>b__21_1() { }

	[CompilerGenerated]
	// RVA: 0x1ADF808 Offset: 0x1ADF808 VA: 0x1ADF808
	private void <QueueItemCreation>b__21_2() { }

	// RVA: 0x1ADF810 Offset: 0x1ADF810 VA: 0x1ADF810
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1ADF818 Offset: 0x1ADF818 VA: 0x1ADF818
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1ADF820 Offset: 0x1ADF820 VA: 0x1ADF820
	public void <>iFixBaseProxy_OnDestroy() { }
}
