// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICameraModeHeightAdjustSlider : UISlider // TypeDefIndex: 16104
{

	// Fields
	private float m_MinHeight; // 0xB0
	private float m_MaxHeight; // 0xB4
	private bool m_IsSyncing; // 0xB8
	private bool m_IsDragging; // 0xB9
	private UILabel m_HeightLabel; // 0xC0
	private CameraControllerManager m_CameraManager; // 0xC8
	private float m_LastHeightOffset; // 0xD0
	private float m_LastUpdateTime; // 0xD4
	private const float MAX_HEIGHT_CHANGE_PER_SECOND = 15;
	public Action OnDragStartCallback; // 0xD8
	public Action OnDragEndCallback; // 0xE0

	// Methods

	// RVA: 0x1C2C1F8 Offset: 0x1C2C1F8 VA: 0x1C2C1F8 Slot: 5
	protected override void OnStart() { }

	// RVA: 0x1C2C550 Offset: 0x1C2C550 VA: 0x1C2C550
	private void OnEnable() { }

	// RVA: 0x1C2C684 Offset: 0x1C2C684 VA: 0x1C2C684
	private void OnDisable() { }

	// RVA: 0x1C2C770 Offset: 0x1C2C770 VA: 0x1C2C770
	private void Update() { }

	// RVA: 0x1C2CC84 Offset: 0x1C2CC84 VA: 0x1C2CC84 Slot: 9
	protected override void OnPressBackground(GameObject go, bool isPressed) { }

	// RVA: 0x1C2CCF4 Offset: 0x1C2CCF4 VA: 0x1C2CCF4
	protected void OnDragBackground(GameObject go, Vector2 delta) { }

	// RVA: 0x1C2CD6C Offset: 0x1C2CD6C VA: 0x1C2CD6C
	private void OnDragStart() { }

	// RVA: 0x1C2D0B4 Offset: 0x1C2D0B4 VA: 0x1C2D0B4
	private void OnDragEnd() { }

	// RVA: 0x1C2C6F4 Offset: 0x1C2C6F4 VA: 0x1C2C6F4
	private void EndDragInternal() { }

	// RVA: 0x1C2D238 Offset: 0x1C2D238 VA: 0x1C2D238
	private void OnSliderValueChanged() { }

	// RVA: 0x1C2D4E0 Offset: 0x1C2D4E0 VA: 0x1C2D4E0
	public void SetHeightLabel(UILabel label) { }

	// RVA: 0x1C2C7F4 Offset: 0x1C2C7F4 VA: 0x1C2C7F4
	private void ApplySpeedLimit() { }

	// RVA: 0x1C2D10C Offset: 0x1C2D10C VA: 0x1C2D10C
	private void RestoreRotateInput() { }

	// RVA: 0x1C2C41C Offset: 0x1C2C41C VA: 0x1C2C41C
	private void SyncSliderFromCamera() { }

	// RVA: 0x1C2CB20 Offset: 0x1C2CB20 VA: 0x1C2CB20
	private void ForceSyncSliderPositionFromCamera() { }

	// RVA: 0x1C2D358 Offset: 0x1C2D358 VA: 0x1C2D358
	private void UpdateLabelText(float heightOffset) { }

	// RVA: 0x1C2D5E0 Offset: 0x1C2D5E0 VA: 0x1C2D5E0
	public void .ctor() { }

	// RVA: 0x1C2D5E8 Offset: 0x1C2D5E8 VA: 0x1C2D5E8
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x1C2D5F0 Offset: 0x1C2D5F0 VA: 0x1C2D5F0
	public void <>iFixBaseProxy_OnPressBackground(GameObject P0, bool P1) { }
}
