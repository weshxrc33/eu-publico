// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUnBlockOtherHudScript : MonoBehaviour // TypeDefIndex: 27863
{

	// Fields
	private MouseOrTouch currentTouch; // 0x20
	public int currentTouchID; // 0x28
	private MouseOrTouch[] mMouse; // 0x30
	public MouseOrTouch controller; // 0x38
	public List<MouseOrTouch> activeTouches; // 0x40
	private List<int> mTouchIDs; // 0x48
	private float mNextRaycast; // 0x50
	private List<GameObject> mRayHitObjects; // 0x58
	private GameObject mRayHitObject; // 0x60
	private GameObject fallThrough; // 0x68
	private UIUnBlockOtherHudScript.DepthEntry mHit; // 0x70
	private BetterList<UIUnBlockOtherHudScript.DepthEntry> mHits; // 0xB8
	public float mouseDragThreshold; // 0xC0
	public float mouseClickThreshold; // 0xC4
	public float touchDragThreshold; // 0xC8
	public float touchClickThreshold; // 0xCC
	public UIUnBlockOtherHudScript.OnClickEvent OnClick; // 0xD0
	public UIUnBlockOtherHudScript.OnDragEvent OnDrag; // 0xD8

	// Methods

	// RVA: 0x4FB50C8 Offset: 0x4FB50C8 VA: 0x4FB50C8
	private void Awake() { }

	// RVA: 0x4FB51FC Offset: 0x4FB51FC VA: 0x4FB51FC
	private void Start() { }

	// RVA: 0x4FB5380 Offset: 0x4FB5380 VA: 0x4FB5380
	private void Update() { }

	// RVA: 0x4FB55D8 Offset: 0x4FB55D8 VA: 0x4FB55D8
	private void OnDisable() { }

	// RVA: 0x4FB587C Offset: 0x4FB587C VA: 0x4FB587C
	public void ProcessMouse() { }

	// RVA: 0x4FB53E0 Offset: 0x4FB53E0 VA: 0x4FB53E0
	public void ProcessTouches() { }

	// RVA: 0x4FB64F8 Offset: 0x4FB64F8 VA: 0x4FB64F8
	private void ProcessFakeTouches() { }

	// RVA: 0x4FB60B8 Offset: 0x4FB60B8 VA: 0x4FB60B8
	public MouseOrTouch GetTouch(int id, bool createIfMissing) { }

	// RVA: 0x4FB63A8 Offset: 0x4FB63A8 VA: 0x4FB63A8
	public void RemoveTouch(int id) { }

	// RVA: 0x4FB5F18 Offset: 0x4FB5F18 VA: 0x4FB5F18
	public void ProcessTouch(bool pressed, bool released, bool isMouse) { }

	// RVA: 0x4FB68F8 Offset: 0x4FB68F8 VA: 0x4FB68F8
	private void ProcessPress(bool pressed, float click, float drag) { }

	// RVA: 0x4FB6730 Offset: 0x4FB6730 VA: 0x4FB6730
	private void ProcessRelease(bool isMouse, float drag) { }

	[IDTag(1)]
	// RVA: 0x4FB5E00 Offset: 0x4FB5E00 VA: 0x4FB5E00
	public void Raycast(MouseOrTouch touch) { }

	[IDTag(2)]
	// RVA: 0x4FB74E8 Offset: 0x4FB74E8 VA: 0x4FB74E8
	public bool Raycast(Vector3 inPos, out GameObject hitObject) { }

	[IDTag(0)]
	// RVA: 0x4FB6C9C Offset: 0x4FB6C9C VA: 0x4FB6C9C
	public bool Raycast(Vector3 inPos) { }

	// RVA: 0x4FB6C1C Offset: 0x4FB6C1C VA: 0x4FB6C1C
	public void OnClickNotified() { }

	// RVA: 0x4FB6B90 Offset: 0x4FB6B90 VA: 0x4FB6B90
	public void OnDragNotified() { }

	// RVA: 0x4FB7778 Offset: 0x4FB7778 VA: 0x4FB7778
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct DepthEntry // TypeDefIndex: 27859
{

	// Fields
	public int depth; // 0x0
	public RaycastHit hit; // 0x4
	public Vector3 point; // 0x30
	public GameObject go; // 0x40

	// Methods

	// RVA: 0x4FB7640 Offset: 0x4FB7640 VA: 0x4FB7640
	public bool IsVisible() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnClickEvent : MulticastDelegate // TypeDefIndex: 27860
{

	// Methods

	// RVA: 0x4FB7D40 Offset: 0x4FB7D40 VA: 0x4FB7D40
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x4FB7E64 Offset: 0x4FB7E64 VA: 0x4FB7E64 Slot: 13
	public virtual void Invoke(List<GameObject> hitObjects);

	// RVA: 0x4FB7E78 Offset: 0x4FB7E78 VA: 0x4FB7E78 Slot: 14
	public virtual IAsyncResult BeginInvoke(List<GameObject> hitObjects, AsyncCallback callback, object object);

	// RVA: 0x4FB7EC8 Offset: 0x4FB7EC8 VA: 0x4FB7EC8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnDragEvent : MulticastDelegate // TypeDefIndex: 27861
{

	// Methods

	// RVA: 0x4FB7F70 Offset: 0x4FB7F70 VA: 0x4FB7F70
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x4FB802C Offset: 0x4FB802C VA: 0x4FB802C Slot: 13
	public virtual void Invoke(GameObject dragObject, Vector2 startPos);

	// RVA: 0x4FB8040 Offset: 0x4FB8040 VA: 0x4FB8040 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject dragObject, Vector2 startPos, AsyncCallback callback, object object);

	// RVA: 0x4FB8104 Offset: 0x4FB8104 VA: 0x4FB8104 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27862
{

	// Fields
	public static readonly UIUnBlockOtherHudScript.<>c <>9; // 0x0
	public static BetterList.CompareFunc<UIUnBlockOtherHudScript.DepthEntry> <>9__35_0; // 0x8

	// Methods

	// RVA: 0x4FB8110 Offset: 0x4FB8110 VA: 0x4FB8110
	private static void .cctor() { }

	// RVA: 0x4FB8174 Offset: 0x4FB8174 VA: 0x4FB8174
	public void .ctor() { }

	// RVA: 0x4FB817C Offset: 0x4FB817C VA: 0x4FB817C
	internal int <Raycast>b__35_0(UIUnBlockOtherHudScript.DepthEntry r1, UIUnBlockOtherHudScript.DepthEntry r2) { }
}
