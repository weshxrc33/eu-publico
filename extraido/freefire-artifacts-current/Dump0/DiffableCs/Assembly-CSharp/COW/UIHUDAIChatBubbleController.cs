// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDAIChatBubbleController : UIBaseController, IAIChatDraggableItem // TypeDefIndex: 15835
{

	// Fields
	private UIHUDAIChatBubbleView m_View; // 0xB0
	private const int LABBEL_MARGIN = 24;
	private bool m_FreezeText; // 0xB8
	private uint m_FreezeDelayCall; // 0xBC

	// Methods

	// RVA: 0x1B00314 Offset: 0x1B00314 VA: 0x1B00314
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B003B8 Offset: 0x1B003B8 VA: 0x1B003B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B0054C Offset: 0x1B0054C VA: 0x1B0054C Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1B007E4 Offset: 0x1B007E4 VA: 0x1B007E4 Slot: 56
	public void SetContainerWidgetPosition(Vector3 location) { }

	// RVA: 0x1B00894 Offset: 0x1B00894 VA: 0x1B00894 Slot: 58
	public Transform GetContainerWidgetTransform() { }

	// RVA: 0x1B008FC Offset: 0x1B008FC VA: 0x1B008FC Slot: 57
	public Vector2 GetContainerWidgetSize() { }

	// RVA: 0x1B00978 Offset: 0x1B00978 VA: 0x1B00978 Slot: 59
	public bool IsDragging() { }

	// RVA: 0x1B00664 Offset: 0x1B00664 VA: 0x1B00664 Slot: 60
	public Vector2 GetBound() { }

	// RVA: 0x1B00A5C Offset: 0x1B00A5C VA: 0x1B00A5C
	public void SetViewData(string text, float freezeTime = 0) { }

	// RVA: 0x1B00D5C Offset: 0x1B00D5C VA: 0x1B00D5C
	public void RefreshArrowPivot(EAIChatBubblePivot pivot) { }

	// RVA: 0x1B00F20 Offset: 0x1B00F20 VA: 0x1B00F20
	public void SetDepth(int depth) { }

	// RVA: 0x1B00F94 Offset: 0x1B00F94 VA: 0x1B00F94 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1B0107C Offset: 0x1B0107C VA: 0x1B0107C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1B01104 Offset: 0x1B01104 VA: 0x1B01104
	private void <SetViewData>b__12_0() { }

	// RVA: 0x1B0110C Offset: 0x1B0110C VA: 0x1B0110C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B01114 Offset: 0x1B01114 VA: 0x1B01114
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1B0111C Offset: 0x1B0111C VA: 0x1B0111C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
