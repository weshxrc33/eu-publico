// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GlobalClickRecorder : MonoBehaviour // TypeDefIndex: 24346
{

	// Fields
	private static GlobalClickRecorder s_Instance; // 0x0
	private bool m_IsRecording; // 0x20
	private UIModelSetting m_ModelSetting; // 0x28
	[SerializeField]
	[Header("Recording Settings")]
	private bool m_AutoStartRecording; // 0x30
	[SerializeField]
	private KeyCode m_ToggleKey; // 0x34
	[SerializeField]
	[Header("Inspector Controls")]
	private bool m_StartRecording; // 0x38
	[SerializeField]
	private bool m_StopRecording; // 0x39
	[SerializeField]
	private bool m_ClearRecords; // 0x3A

	// Properties
	public static GlobalClickRecorder Instance { get; }

	// Methods

	// RVA: 0x436F238 Offset: 0x436F238 VA: 0x436F238
	public static GlobalClickRecorder get_Instance() { }

	// RVA: 0x436F368 Offset: 0x436F368 VA: 0x436F368
	private void Awake() { }

	// RVA: 0x436F534 Offset: 0x436F534 VA: 0x436F534
	private void Start() { }

	// RVA: 0x436F758 Offset: 0x436F758 VA: 0x436F758
	private void OnDestroy() { }

	// RVA: 0x436F860 Offset: 0x436F860 VA: 0x436F860
	private void Update() { }

	// RVA: 0x436FC14 Offset: 0x436FC14 VA: 0x436FC14
	private void CaptureInputs() { }

	// RVA: 0x436FDB0 Offset: 0x436FDB0 VA: 0x436FDB0
	private void RecordClick(float x, float y, float time, int fingerId) { }

	// RVA: 0x436F674 Offset: 0x436F674 VA: 0x436F674
	public void StartRecording() { }

	// RVA: 0x436F97C Offset: 0x436F97C VA: 0x436F97C
	public void StopRecording() { }

	// RVA: 0x436FA90 Offset: 0x436FA90 VA: 0x436FA90
	public void ClearRecords() { }

	// RVA: 0x436FED8 Offset: 0x436FED8 VA: 0x436FED8
	public bool IsRecording() { }

	// RVA: 0x436FF38 Offset: 0x436FF38 VA: 0x436FF38
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ClickRecord // TypeDefIndex: 24345
{

	// Fields
	public float x; // 0x10
	public float y; // 0x14
	public float timestamp; // 0x18
	public int fingerId; // 0x1C
	public int frameCount; // 0x20

	// Methods

	// RVA: 0x436FF40 Offset: 0x436FF40 VA: 0x436FF40
	public void .ctor(float posX, float posY, float time, int finger) { }

	// RVA: 0x436FF9C Offset: 0x436FF9C VA: 0x436FF9C
	public Vector2 GetPosition() { }
}
