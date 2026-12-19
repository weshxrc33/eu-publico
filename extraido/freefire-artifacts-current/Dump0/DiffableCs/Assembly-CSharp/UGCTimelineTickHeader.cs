// Dll : Assembly-CSharp.dll
// Namespace: 
public class UGCTimelineTickHeader : MonoBehaviour // TypeDefIndex: 482
{

	// Fields
	public Transform ticksContainer; // 0x20
	public GameObject tickPrefab; // 0x28
	public UISprite timelineBackground; // 0x30
	public float minScale; // 0x38
	public float maxScale; // 0x3C
	public float zoomSpeed; // 0x40
	private List<GameObject> tickObjects; // 0x48
	public UGCTimelineScrollView trackContainer; // 0x50
	public float visibleBuffer; // 0x58
	public float startPos; // 0x5C
	private TimeScaleHandler timeScaleHandler; // 0x60
	private float lastScrollX; // 0x68
	private int lastViewportWidth; // 0x6C

	// Properties
	public float GetBestTickInterval { get; }
	public float CurrentTime { get; }

	// Methods

	// RVA: 0x3F9B31C Offset: 0x3F9B31C VA: 0x3F9B31C
	public float get_GetBestTickInterval() { }

	// RVA: 0x3F9B400 Offset: 0x3F9B400 VA: 0x3F9B400
	public float get_CurrentTime() { }

	// RVA: 0x3F9B504 Offset: 0x3F9B504 VA: 0x3F9B504
	public float TimeToPixel(float time) { }

	// RVA: 0x3F9B530 Offset: 0x3F9B530 VA: 0x3F9B530
	public float PixelToTime(float pixelX) { }

	// RVA: 0x3F9B59C Offset: 0x3F9B59C VA: 0x3F9B59C
	public void SetTickWidth(float duration) { }

	// RVA: 0x3F9BE18 Offset: 0x3F9BE18 VA: 0x3F9BE18
	public void ForceUpdatePos() { }

	// RVA: 0x3F9BF18 Offset: 0x3F9BF18 VA: 0x3F9BF18
	private void Awake() { }

	// RVA: 0x3F9BFE0 Offset: 0x3F9BFE0 VA: 0x3F9BFE0
	private void Update() { }

	// RVA: 0x3F9C004 Offset: 0x3F9C004 VA: 0x3F9C004
	private void HandleMouseZoom() { }

	// RVA: 0x3F9C2FC Offset: 0x3F9C2FC VA: 0x3F9C2FC
	private GameObject GetPooledTick(int index) { }

	// RVA: 0x3F9C484 Offset: 0x3F9C484 VA: 0x3F9C484
	private int GetViewportWidth() { }

	// RVA: 0x3F9C694 Offset: 0x3F9C694 VA: 0x3F9C694
	private float GetScrollX() { }

	// RVA: 0x3F9C758 Offset: 0x3F9C758 VA: 0x3F9C758
	private void GetViewportLocalXRange(out float left, out float right) { }

	// RVA: 0x3F9C0DC Offset: 0x3F9C0DC VA: 0x3F9C0DC
	private void UpdateVisibleTicks() { }

	// RVA: 0x3F9CA70 Offset: 0x3F9CA70 VA: 0x3F9CA70
	private void DeactivateUnusedTicks(int startIndex) { }

	// RVA: 0x3F9B614 Offset: 0x3F9B614 VA: 0x3F9B614
	private void GenerateTicks() { }

	// RVA: 0x3F9CB28 Offset: 0x3F9CB28 VA: 0x3F9CB28
	private float GetCurrentX(float currentX) { }

	// RVA: 0x3F9CB34 Offset: 0x3F9CB34 VA: 0x3F9CB34
	public void .ctor() { }
}
