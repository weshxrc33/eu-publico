// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDragScrollViewAxisLock : MonoBehaviour // TypeDefIndex: 24510
{

	// Fields
	public UIScrollView horizontalScrollView; // 0x20
	public UIScrollView verticalScrollView; // 0x28
	public float horizontalRatio; // 0x30
	public float lockDistance; // 0x34
	private UIScrollView m_DragTarget; // 0x38
	private bool m_Pressed; // 0x40

	// Methods

	// RVA: 0x44289D4 Offset: 0x44289D4 VA: 0x44289D4
	private void OnPress(bool pressed) { }

	// RVA: 0x4428DF8 Offset: 0x4428DF8 VA: 0x4428DF8
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x4429024 Offset: 0x4429024 VA: 0x4429024
	private void OnScroll(float delta) { }

	// RVA: 0x4429128 Offset: 0x4429128 VA: 0x4429128
	private void OnDisable() { }

	// RVA: 0x4428B24 Offset: 0x4428B24 VA: 0x4428B24
	private static void PressScrollView(UIScrollView scrollView, bool pressed) { }

	// RVA: 0x4428C14 Offset: 0x4428C14 VA: 0x4428C14
	private void RestrictIfNotDragged(UIScrollView scrollView) { }

	// RVA: 0x442918C Offset: 0x442918C VA: 0x442918C
	public void .ctor() { }
}
