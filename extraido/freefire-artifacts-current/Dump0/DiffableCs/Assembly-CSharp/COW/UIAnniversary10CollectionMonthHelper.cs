// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAnniversary10CollectionMonthHelper // TypeDefIndex: 15878
{

	// Fields
	private readonly List<Anniversary10CollectionMonthMarker> m_Markers; // 0x10
	private readonly List<UIAnniversary10CollectionMonthTagController> m_Tags; // 0x18
	private UIBaseController m_Owner; // 0x20
	private UITurntable m_Turntable; // 0x28
	private Transform m_Container; // 0x30
	private Func<int, float> m_RevealProgress; // 0x38
	private bool m_Visible; // 0x40

	// Methods

	// RVA: 0x1B2A380 Offset: 0x1B2A380 VA: 0x1B2A380
	public void Initialize(UIBaseController owner, UITurntable turntable, Transform container) { }

	// RVA: 0x1B2A8C8 Offset: 0x1B2A8C8 VA: 0x1B2A8C8
	public void SetMarkers(List<Anniversary10CollectionMonthMarker> markers) { }

	// RVA: 0x1B2B4D4 Offset: 0x1B2B4D4 VA: 0x1B2B4D4
	public void SetRevealProgress(Func<int, float> revealProgress) { }

	// RVA: 0x1B2B544 Offset: 0x1B2B544 VA: 0x1B2B544
	public void SetVisible(bool visible) { }

	// RVA: 0x1B2B120 Offset: 0x1B2B120 VA: 0x1B2B120
	public void Refresh() { }

	// RVA: 0x1B2A69C Offset: 0x1B2A69C VA: 0x1B2A69C
	public void Clear() { }

	// RVA: 0x1B2AD74 Offset: 0x1B2AD74 VA: 0x1B2AD74
	private void RemoveClosedTags() { }

	// RVA: 0x1B2AEF0 Offset: 0x1B2AEF0 VA: 0x1B2AEF0
	private void CloseTag(int index) { }

	// RVA: 0x1B2B9DC Offset: 0x1B2B9DC VA: 0x1B2B9DC
	public void .ctor() { }
}
