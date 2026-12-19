// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class FPSCounter : MonoBehaviour // TypeDefIndex: 38874
{

	// Fields
	public static FPSCounter instance; // 0x0
	private const float fpsMeasurePeriod = 0.5;
	private int m_FpsAccumulator; // 0x20
	private float m_FpsNextPeriod; // 0x24
	private int m_CurrentFps; // 0x28
	private float m_LeftPeriod; // 0x2C

	// Methods

	// RVA: 0x7185C08 Offset: 0x7185C08 VA: 0x7185C08
	private void Awake() { }

	// RVA: 0x7185C64 Offset: 0x7185C64 VA: 0x7185C64
	private void Start() { }

	// RVA: 0x7185C94 Offset: 0x7185C94 VA: 0x7185C94
	private void Update() { }

	// RVA: 0x7185D08 Offset: 0x7185D08 VA: 0x7185D08
	public int GetCurrentFPS() { }

	// RVA: 0x7185D10 Offset: 0x7185D10 VA: 0x7185D10
	public void OnApplicationPause(bool paused) { }

	// RVA: 0x7185D78 Offset: 0x7185D78 VA: 0x7185D78
	public void .ctor() { }
}
