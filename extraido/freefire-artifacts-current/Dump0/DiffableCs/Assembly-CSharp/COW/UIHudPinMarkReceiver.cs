// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPinMarkReceiver : MonoBehaviour // TypeDefIndex: 21777
{

	// Fields
	private Action m_PinMarkReceiver; // 0x20
	private BoxCollider m_highlightObj; // 0x28
	private bool m_isCircleHighlight; // 0x30
	private string m_hintTxt; // 0x38
	private UIHudIngameHighLightTipController m_highLight; // 0x40
	private bool m_colliderOnlyOnWhenStartReceive; // 0x48
	private bool m_IsPinHovered; // 0x49
	private static bool s_IsPinMarking; // 0x0

	// Properties
	private UIHudIngameHighLightTipController fetchHighlight { get; }

	// Methods

	// RVA: 0x3792F24 Offset: 0x3792F24 VA: 0x3792F24
	public static void Register(GameObject obj, Action receiver, bool isCircleHighlight, string hintTxt, bool colliderOnlyOnWhenStartReceive = false) { }

	// RVA: 0x37A2A28 Offset: 0x37A2A28 VA: 0x37A2A28
	private UIHudIngameHighLightTipController get_fetchHighlight() { }

	// RVA: 0x37A2780 Offset: 0x37A2780 VA: 0x37A2780
	public void Bind(Action receiver, bool isCircleHighlight, string hintTxt, bool colliderOnlyOnWhenStartReceive) { }

	// RVA: 0x37A2EB0 Offset: 0x37A2EB0 VA: 0x37A2EB0
	private void OnEnable() { }

	// RVA: 0x37A2FB8 Offset: 0x37A2FB8 VA: 0x37A2FB8
	private void OnChangePinMarkState(int state) { }

	// RVA: 0x37A2C78 Offset: 0x37A2C78 VA: 0x37A2C78
	private void ApplyPinMarkState(bool marking) { }

	// RVA: 0x37A30BC Offset: 0x37A30BC VA: 0x37A30BC
	public void OnPinMark() { }

	// RVA: 0x37A3214 Offset: 0x37A3214 VA: 0x37A3214
	public void OnPinHoverIn() { }

	// RVA: 0x37A3140 Offset: 0x37A3140 VA: 0x37A3140
	public void OnPinHoverOut() { }

	// RVA: 0x37A3298 Offset: 0x37A3298 VA: 0x37A3298
	private void OnDestroy() { }

	// RVA: 0x37A33AC Offset: 0x37A33AC VA: 0x37A33AC
	public void .ctor() { }
}
