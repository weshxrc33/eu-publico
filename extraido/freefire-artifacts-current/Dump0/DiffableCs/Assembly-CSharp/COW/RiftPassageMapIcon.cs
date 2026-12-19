// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RiftPassageMapIcon : MonoBehaviour // TypeDefIndex: 18012
{

	// Fields
	public UISprite Icon; // 0x20
	private const string PendingIconSpriteName = "RandomAffix_Icon_RiftPassage1";
	private const string ActiveIconSpriteName = "RandomAffix_Icon_RiftPassage2";
	private bool m_Initialized; // 0x28
	private bool m_IsActive; // 0x29
	private VisualInstanceHolder m_TransitionVfx; // 0x30

	// Methods

	// RVA: 0x25FA99C Offset: 0x25FA99C VA: 0x25FA99C
	private void Awake() { }

	// RVA: 0x25FAAA8 Offset: 0x25FAAA8 VA: 0x25FAAA8
	private void OnDestroy() { }

	// RVA: 0x25FABD8 Offset: 0x25FABD8 VA: 0x25FABD8
	public void Refresh(bool isActive, bool visible) { }

	// RVA: 0x25FB19C Offset: 0x25FB19C VA: 0x25FB19C
	public bool CheckPositionInArea(Vector3 worldPoint) { }

	// RVA: 0x25FAD94 Offset: 0x25FAD94 VA: 0x25FAD94
	private void ApplySprite(bool isActive) { }

	// RVA: 0x25FAEE8 Offset: 0x25FAEE8 VA: 0x25FAEE8
	private void PlayStateTransition() { }

	// RVA: 0x25FB07C Offset: 0x25FB07C VA: 0x25FB07C
	private void UpdateIconCover() { }

	// RVA: 0x25FAB54 Offset: 0x25FAB54 VA: 0x25FAB54
	private void ReleaseTransitionVfx() { }

	// RVA: 0x25FB330 Offset: 0x25FB330 VA: 0x25FB330
	public void .ctor() { }
}
