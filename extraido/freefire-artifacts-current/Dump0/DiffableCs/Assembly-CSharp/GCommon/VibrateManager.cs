// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class VibrateManager : MonoBehaviour // TypeDefIndex: 39024
{

	// Fields
	private static VibrateManager m_Instance; // 0x0
	private CSVAsyncDataMap<int, VibrationInfo> vibrateInfoDic; // 0x20
	private float m_lastPlayHearFootStepTime; // 0x28
	private float m_hearFootStepVibrateDuration; // 0x2C
	private VibrationInfo m_hearStepVibrate; // 0x30

	// Properties
	public static VibrateManager instance { get; }
	public bool SupportAmplitudeControl { get; }

	// Methods

	// RVA: 0x71B2038 Offset: 0x71B2038 VA: 0x71B2038
	public static VibrateManager get_instance() { }

	// RVA: 0x71B2084 Offset: 0x71B2084 VA: 0x71B2084
	private void Awake() { }

	// RVA: 0x71B20E0 Offset: 0x71B20E0 VA: 0x71B20E0
	private void Start() { }

	// RVA: 0x71B20E4 Offset: 0x71B20E4 VA: 0x71B20E4
	private void InitVibrateInfo(CSVAsyncDataMap<int, VibrationInfo> info) { }

	// RVA: 0x71B21C4 Offset: 0x71B21C4 VA: 0x71B21C4
	public bool get_SupportAmplitudeControl() { }

	// RVA: 0x71B21CC Offset: 0x71B21CC VA: 0x71B21CC
	public void StartVibrate(VibrateStyle _vibrateStyle) { }

	// RVA: 0x71B2478 Offset: 0x71B2478 VA: 0x71B2478
	public void StartVibrate(VibrationInfo info) { }

	// RVA: 0x71B2590 Offset: 0x71B2590 VA: 0x71B2590
	public void StopVibrate() { }

	// RVA: 0x71B2500 Offset: 0x71B2500 VA: 0x71B2500
	public bool NeedUseVibrateSDKOnIOS(VibrationInfo info) { }

	// RVA: 0x71B23B8 Offset: 0x71B23B8 VA: 0x71B23B8
	private bool isVibrateSupported() { }

	// RVA: 0x71B260C Offset: 0x71B260C VA: 0x71B260C
	public void PlayHearEnemyFootStep() { }

	// RVA: 0x71B2840 Offset: 0x71B2840 VA: 0x71B2840
	public void .ctor() { }
}
