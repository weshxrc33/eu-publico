// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Spring Position")]
public class SpringPosition : MonoBehaviour // TypeDefIndex: 41676
{

	// Fields
	public static SpringPosition current; // 0x0
	public Vector3 target; // 0x20
	public float strength; // 0x2C
	public bool worldSpace; // 0x30
	public bool ignoreTimeScale; // 0x31
	public bool updateScrollView; // 0x32
	public SpringPosition.OnFinished onFinished; // 0x38
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; // 0x40
	[HideInInspector]
	[SerializeField]
	public string callWhenFinished; // 0x48
	private Transform mTrans; // 0x50
	private float mThreshold; // 0x58
	private UIScrollView mSv; // 0x60

	// Methods

	// RVA: 0x14E3914 Offset: 0x14E3914 VA: 0x14E3914
	private void Start() { }

	// RVA: 0x14E39EC Offset: 0x14E39EC VA: 0x14E39EC
	private void Update() { }

	// RVA: 0x14E3CDC Offset: 0x14E3CDC VA: 0x14E3CDC
	private void NotifyListeners() { }

	// RVA: 0x14E3DE8 Offset: 0x14E3DE8 VA: 0x14E3DE8
	public static SpringPosition Begin(GameObject go, Vector3 pos, float strength) { }

	// RVA: 0x14E3F24 Offset: 0x14E3F24 VA: 0x14E3F24
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnFinished : MulticastDelegate // TypeDefIndex: 41675
{

	// Methods

	// RVA: 0x14E3FF4 Offset: 0x14E3FF4 VA: 0x14E3FF4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14E4094 Offset: 0x14E4094 VA: 0x14E4094 Slot: 13
	public virtual void Invoke();

	// RVA: 0x14E40A8 Offset: 0x14E40A8 VA: 0x14E40A8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x14E4100 Offset: 0x14E4100 VA: 0x14E4100 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
