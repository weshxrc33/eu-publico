// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCMapScreenShot : IDisposable // TypeDefIndex: 33419
{

	// Fields
	private readonly List<Vector3> targetDegs; // 0x10
	public Vector2Int[] boundIndexs; // 0x18
	private readonly int ScreenShot_Width; // 0x20
	private readonly int ScreenShot_Height; // 0x24
	private readonly float UseCountPercent; // 0x28
	private int mScreenShotIndex; // 0x2C
	private uint slotID; // 0x30
	private GameObject newCameraObj; // 0x38
	private int index; // 0x40
	private Camera shotCamera; // 0x48

	// Methods

	// RVA: 0x593C94C Offset: 0x593C94C VA: 0x593C94C
	public void .ctor(uint slotID) { }

	// RVA: 0x593CD30 Offset: 0x593CD30 VA: 0x593CD30 Slot: 4
	public void Dispose() { }

	// RVA: 0x593CDE4 Offset: 0x593CDE4 VA: 0x593CDE4
	public void Start() { }

	// RVA: 0x593D340 Offset: 0x593D340 VA: 0x593D340
	public bool CanPack() { }

	[IDTag(0)]
	// RVA: 0x593D3D4 Offset: 0x593D3D4 VA: 0x593D3D4
	public bool PackScreenShot(List<Transform> captureList, bool savePictures = false) { }

	// RVA: 0x593E244 Offset: 0x593E244 VA: 0x593E244
	public bool ScreenShot(List<Transform> transforms, out List<byte[]> shotBytes) { }

	[IDTag(1)]
	// RVA: 0x593E60C Offset: 0x593E60C VA: 0x593E60C
	public List<byte[]> PackScreenShot(Camera captureCamera, List<Transform> captureList, bool savePictures = false) { }

	// RVA: 0x593DA94 Offset: 0x593DA94 VA: 0x593DA94
	public byte[] DoScreenShot(Camera captureCamera, List<Transform> captureList, float targetXDeg, float targetYDeg, float sizeFactor, bool savePictures) { }

	// RVA: 0x593F08C Offset: 0x593F08C VA: 0x593F08C
	public Vector2Int FitToMaxSizeWithAspectRatio(Vector2 maxSize, Vector2 currentSize) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 33418
{

	// Fields
	public Vector3 averagePosition; // 0x10

	// Methods

	// RVA: 0x593E9F0 Offset: 0x593E9F0 VA: 0x593E9F0
	public void .ctor() { }

	// RVA: 0x593F17C Offset: 0x593F17C VA: 0x593F17C
	internal int <DoScreenShot>b__0(Transform a, Transform b) { }
}
