// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EdgeDetectHudItem : CustomHudItem // TypeDefIndex: 24382
{

	// Fields
	public UIWidget EdgeDetectWidget; // 0x70
	protected int m_ScreenWidth; // 0x78
	protected int m_ScreenHeight; // 0x7C
	protected EUIAnchor m_Anchor; // 0x80

	// Methods

	// RVA: 0x438B1D8 Offset: 0x438B1D8 VA: 0x438B1D8 Slot: 4
	protected override void Awake() { }

	// RVA: 0x438B50C Offset: 0x438B50C VA: 0x438B50C Slot: 7
	protected override void OnHudDragEnd(GameObject go) { }

	// RVA: 0x438B698 Offset: 0x438B698 VA: 0x438B698
	public void SetAnchor(EUIAnchor anchor) { }

	// RVA: 0x438B6F8 Offset: 0x438B6F8 VA: 0x438B6F8 Slot: 10
	public virtual void EdgeDetect() { }

	// RVA: 0x438BAE4 Offset: 0x438BAE4 VA: 0x438BAE4
	public bool DetectWillTouchEdge(int direction, float delta) { }

	// RVA: 0x438BE24 Offset: 0x438BE24 VA: 0x438BE24 Slot: 9
	protected override void OnFocus() { }

	// RVA: 0x438BF58 Offset: 0x438BF58 VA: 0x438BF58 Slot: 8
	protected override void OnLostFocus() { }

	// RVA: 0x438B2F4 Offset: 0x438B2F4 VA: 0x438B2F4
	private void BindEdgeDetectWidget() { }

	// RVA: 0x438C08C Offset: 0x438C08C VA: 0x438C08C
	public void .ctor() { }

	// RVA: 0x438C0F8 Offset: 0x438C0F8 VA: 0x438C0F8
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x438C0FC Offset: 0x438C0FC VA: 0x438C0FC
	public void <>iFixBaseProxy_OnHudDragEnd(GameObject P0) { }

	// RVA: 0x438C100 Offset: 0x438C100 VA: 0x438C100
	public void <>iFixBaseProxy_OnFocus() { }

	// RVA: 0x438C15C Offset: 0x438C15C VA: 0x438C15C
	public void <>iFixBaseProxy_OnLostFocus() { }
}
