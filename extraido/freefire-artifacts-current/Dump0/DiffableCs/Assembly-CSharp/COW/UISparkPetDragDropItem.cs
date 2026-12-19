// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISparkPetDragDropItem : UIDragDropItem // TypeDefIndex: 19183
{

	// Fields
	private UISparkPetAvatar m_SparkPetAvatar; // 0x138
	private UISparkPetAvatarWindowController m_Controller; // 0x140
	private Camera m_Camera; // 0x148
	private UIRoot m_Root; // 0x150
	private float m_ScreenToUIRatio; // 0x158
	private UIWidget m_Widget; // 0x160
	private float m_WidgetHeightInWorld; // 0x168
	public Action OnDragStartCallback; // 0x170
	public Action OnDragEndCallback; // 0x178
	public Action OnClickCallback; // 0x180
	public Action m_OnOtherSparkDragStartCallback; // 0x188
	public Action<Vector2> m_OnOtherSparkDragEndCallback; // 0x190
	public Action<GameObject> m_OnOtherSparkClickCallback; // 0x198

	// Methods

	// RVA: 0x2A8E66C Offset: 0x2A8E66C VA: 0x2A8E66C
	public void Init(UISparkPetAvatar sparkPetAvatar, UISparkPetAvatarWindowController controller, Camera camera, UIWidget widget) { }

	// RVA: 0x2A8E878 Offset: 0x2A8E878 VA: 0x2A8E878
	public void SetOtherCallBackAction(Action onOtherSparkDragStartCallback, Action<Vector2> onOtherSparkDragEndCallback, Action<GameObject> onOtherSparkClickCallback) { }

	// RVA: 0x2A8E924 Offset: 0x2A8E924 VA: 0x2A8E924
	public void CallDragDropStart() { }

	// RVA: 0x2A8E998 Offset: 0x2A8E998 VA: 0x2A8E998
	public void CallDragDropMove(Vector2 delta) { }

	// RVA: 0x2A8EA30 Offset: 0x2A8EA30 VA: 0x2A8EA30
	public void CallOnDragDropRelease(GameObject surface) { }

	// RVA: 0x2A8EAB0 Offset: 0x2A8EAB0 VA: 0x2A8EAB0 Slot: 18
	protected override void OnDragDropStart() { }

	// RVA: 0x2A8ED2C Offset: 0x2A8ED2C VA: 0x2A8ED2C Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x2A8F074 Offset: 0x2A8F074 VA: 0x2A8F074 Slot: 20
	protected override void OnDragDropRelease(GameObject surface) { }

	// RVA: 0x2A8F438 Offset: 0x2A8F438 VA: 0x2A8F438 Slot: 8
	protected override void OnPress(bool isPressed) { }

	// RVA: 0x2A8F4E0 Offset: 0x2A8F4E0 VA: 0x2A8F4E0
	private void OnSparkPetClicked() { }

	// RVA: 0x2A8F5C8 Offset: 0x2A8F5C8 VA: 0x2A8F5C8
	public void SetDragBoundsAuto(float insetX = 0, float insetY = 0) { }

	// RVA: 0x2A8F998 Offset: 0x2A8F998 VA: 0x2A8F998
	public void SetDragBoundsManual(float minX, float maxX, float minY, float maxY) { }

	// RVA: 0x2A8FA74 Offset: 0x2A8FA74 VA: 0x2A8FA74
	public void .ctor() { }

	// RVA: 0x2A8FAFC Offset: 0x2A8FAFC VA: 0x2A8FAFC
	public void <>iFixBaseProxy_OnDragDropStart() { }

	// RVA: 0x2A8FB04 Offset: 0x2A8FB04 VA: 0x2A8FB04
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x2A8FB0C Offset: 0x2A8FB0C VA: 0x2A8FB0C
	public void <>iFixBaseProxy_OnDragDropRelease(GameObject P0) { }

	// RVA: 0x2A8FB14 Offset: 0x2A8FB14 VA: 0x2A8FB14
	public void <>iFixBaseProxy_OnPress(bool P0) { }
}
