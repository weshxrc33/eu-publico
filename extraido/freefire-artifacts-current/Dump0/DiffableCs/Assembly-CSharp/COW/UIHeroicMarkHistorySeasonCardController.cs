// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public sealed class UIHeroicMarkHistorySeasonCardController : UIBaseController // TypeDefIndex: 21042
{

	// Fields
	private UIHeroicMarkHistorySeasonCardView m_View; // 0xB0
	private bool m_ViewBindingsValid; // 0xB8
	private readonly UIHeroicMarkHistoryItemCtrl[] m_Cells; // 0xC0
	private int m_CardWidth; // 0xC8
	private int m_CardLineWidth; // 0xCC
	private float m_CardScaleX; // 0xD0
	private float m_LineScaleX; // 0xD4
	private float m_GridScaleX; // 0xD8

	// Methods

	// RVA: 0x339D028 Offset: 0x339D028 VA: 0x339D028
	public static ResourceID GetResourceID() { }

	// RVA: 0x339D0D4 Offset: 0x339D0D4 VA: 0x339D0D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x339D214 Offset: 0x339D214 VA: 0x339D214
	public void BindView(UIHeroicMarkHistorySeasonCardView cardView) { }

	// RVA: 0x339D794 Offset: 0x339D794 VA: 0x339D794
	private float HorizontalScale(Transform target) { }

	// RVA: 0x339D890 Offset: 0x339D890 VA: 0x339D890
	public float SetData(HeroicMarkHistoryEntry entry, bool isBR) { }

	// RVA: 0x339E148 Offset: 0x339E148 VA: 0x339E148 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x339E2D8 Offset: 0x339E2D8 VA: 0x339E2D8
	public void .ctor() { }

	// RVA: 0x339E384 Offset: 0x339E384 VA: 0x339E384
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x339E38C Offset: 0x339E38C VA: 0x339E38C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
