// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Lean.Touch
public class LeanFinger // TypeDefIndex: 42098
{

	// Fields
	public int Index; // 0x10
	public float Age; // 0x14
	public bool Set; // 0x18
	public bool LastSet; // 0x19
	public bool Tap; // 0x1A
	public int TapCount; // 0x1C
	public bool Swipe; // 0x20
	public Vector2 StartScreenPosition; // 0x24
	public Vector2 LastScreenPosition; // 0x2C
	public Vector2 ScreenPosition; // 0x34
	public bool StartedOverGui; // 0x3C
	public string OverlappedGuiName; // 0x40
	public GameObject OverlappedGameObject; // 0x48
	public List<LeanSnapshot> Snapshots; // 0x50

	// Properties
	public bool IsActive { get; }
	public float SnapshotDuration { get; }
	public bool IsOverGui { get; }
	public bool Down { get; }
	public bool Up { get; }
	public Vector2 LastSnapshotScreenDelta { get; }
	public Vector2 LastSnapshotScaledDelta { get; }
	public Vector2 ScreenDelta { get; }
	public Vector2 ScaledDelta { get; }
	public Vector2 SwipeScreenDelta { get; }
	public Vector2 SwipeScaledDelta { get; }

	// Methods

	// RVA: 0x1473AD8 Offset: 0x1473AD8 VA: 0x1473AD8
	public bool get_IsActive() { }

	// RVA: 0x1473B7C Offset: 0x1473B7C VA: 0x1473B7C
	public float get_SnapshotDuration() { }

	// RVA: 0x1473C1C Offset: 0x1473C1C VA: 0x1473C1C
	public bool get_IsOverGui() { }

	// RVA: 0x1473D74 Offset: 0x1473D74 VA: 0x1473D74
	public bool get_Down() { }

	// RVA: 0x1473D98 Offset: 0x1473D98 VA: 0x1473D98
	public bool get_Up() { }

	// RVA: 0x1473DB4 Offset: 0x1473DB4 VA: 0x1473DB4
	public Vector2 get_LastSnapshotScreenDelta() { }

	// RVA: 0x1473E7C Offset: 0x1473E7C VA: 0x1473E7C
	public Vector2 get_LastSnapshotScaledDelta() { }

	// RVA: 0x1474050 Offset: 0x1474050 VA: 0x1474050
	public Vector2 get_ScreenDelta() { }

	// RVA: 0x1474064 Offset: 0x1474064 VA: 0x1474064
	public Vector2 get_ScaledDelta() { }

	// RVA: 0x14740E0 Offset: 0x14740E0 VA: 0x14740E0
	public Vector2 get_SwipeScreenDelta() { }

	// RVA: 0x14740F4 Offset: 0x14740F4 VA: 0x14740F4
	public Vector2 get_SwipeScaledDelta() { }

	// RVA: 0x1474170 Offset: 0x1474170 VA: 0x1474170
	public Ray GetRay(Camera camera) { }

	// RVA: 0x147437C Offset: 0x147437C VA: 0x147437C
	public Ray GetStartRay(Camera camera) { }

	// RVA: 0x14744A4 Offset: 0x14744A4 VA: 0x14744A4
	public Vector2 GetSnapshotScreenDelta(float deltaTime) { }

	// RVA: 0x14745DC Offset: 0x14745DC VA: 0x14745DC
	public Vector2 GetSnapshotScaledDelta(float deltaTime) { }

	// RVA: 0x147454C Offset: 0x147454C VA: 0x147454C
	public Vector2 GetSnapshotScreenPosition(float targetAge) { }

	// RVA: 0x14748FC Offset: 0x14748FC VA: 0x14748FC
	public Vector3 GetSnapshotWorldPosition(float targetAge, float distance, Camera camera) { }

	// RVA: 0x1474A68 Offset: 0x1474A68 VA: 0x1474A68
	public float GetRadians(Vector2 referencePoint) { }

	// RVA: 0x1474A78 Offset: 0x1474A78 VA: 0x1474A78
	public float GetDegrees(Vector2 referencePoint) { }

	// RVA: 0x1474AA8 Offset: 0x1474AA8 VA: 0x1474AA8
	public float GetLastRadians(Vector2 referencePoint) { }

	// RVA: 0x1474AB8 Offset: 0x1474AB8 VA: 0x1474AB8
	public float GetLastDegrees(Vector2 referencePoint) { }

	// RVA: 0x1474AE8 Offset: 0x1474AE8 VA: 0x1474AE8
	public float GetDeltaRadians(Vector2 referencePoint) { }

	// RVA: 0x1474B98 Offset: 0x1474B98 VA: 0x1474B98
	public float GetDeltaRadians(Vector2 referencePoint, Vector2 lastReferencePoint) { }

	// RVA: 0x1474C48 Offset: 0x1474C48 VA: 0x1474C48
	public float GetDeltaDegrees(Vector2 referencePoint) { }

	// RVA: 0x1474D08 Offset: 0x1474D08 VA: 0x1474D08
	public float GetDeltaDegrees(Vector2 referencePoint, Vector2 lastReferencePoint) { }

	// RVA: 0x1474DC8 Offset: 0x1474DC8 VA: 0x1474DC8
	public float GetScreenDistance(Vector2 point) { }

	// RVA: 0x1474E4C Offset: 0x1474E4C VA: 0x1474E4C
	public float GetScaledDistance(Vector2 point) { }

	// RVA: 0x1474F50 Offset: 0x1474F50 VA: 0x1474F50
	public float GetLastScreenDistance(Vector2 point) { }

	// RVA: 0x1474FD4 Offset: 0x1474FD4 VA: 0x1474FD4
	public float GetLastScaledDistance(Vector2 point) { }

	// RVA: 0x14750D8 Offset: 0x14750D8 VA: 0x14750D8
	public Vector3 GetStartWorldPosition(float distance, Camera camera) { }

	// RVA: 0x14751BC Offset: 0x14751BC VA: 0x14751BC
	public Vector3 GetLastWorldPosition(float distance, Camera camera) { }

	// RVA: 0x14752A0 Offset: 0x14752A0 VA: 0x14752A0
	public Vector3 GetWorldPosition(float distance, Camera camera) { }

	// RVA: 0x1475384 Offset: 0x1475384 VA: 0x1475384
	public Vector3 GetWorldDelta(float distance, Camera camera) { }

	// RVA: 0x147538C Offset: 0x147538C VA: 0x147538C
	public Vector3 GetWorldDelta(float lastDistance, float distance, Camera camera) { }

	// RVA: 0x14755A0 Offset: 0x14755A0 VA: 0x14755A0
	public void ClearSnapshots(int count = -1) { }

	// RVA: 0x14757F0 Offset: 0x14757F0 VA: 0x14757F0
	public void RecordSnapshot() { }

	// RVA: 0x1475A54 Offset: 0x1475A54 VA: 0x1475A54
	public void .ctor() { }
}
