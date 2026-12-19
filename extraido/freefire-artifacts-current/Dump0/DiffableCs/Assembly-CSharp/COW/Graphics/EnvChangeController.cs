// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[ExecuteInEditMode]
public class EnvChangeController : MonoBehaviour // TypeDefIndex: 32571
{

	// Fields
	public static Dictionary<string, EnvChangeController> sEnvChangeCtrs; // 0x0
	public static List<EnvChangeWorker> sPendingWorkers; // 0x8
	[HideInInspector]
	public string ControllerID; // 0x20
	[HideInInspector]
	public const string SkyboxControllerID = "Skybox";
	[HideInInspector]
	[Header("Distance")]
	public float MIN_DIST; // 0x28
	[HideInInspector]
	public float MAX_DIST; // 0x2C
	[HideInInspector]
	public float Distance; // 0x30
	[HideInInspector]
	public float BlendRate; // 0x34
	private float m_InvDistance; // 0x38
	[Header("AutoPlay")]
	[HideInInspector]
	public bool AutoPlay; // 0x3C
	public float PlaySpeed; // 0x40
	[Header("Setting")]
	public Transform StartPos; // 0x48
	public WaterChangeController WaterChangeCtr; // 0x50
	public float FadeOutThreshold; // 0x58
	public bool NeedDispatchEvent; // 0x5C
	private List<EnvChangeWorker> m_WorkerArray; // 0x60
	private readonly int m_DistPropertyID; // 0x68
	private readonly int m_BlendPropertyID; // 0x6C
	private readonly int m_PlayerPosPropertyID; // 0x70
	private readonly int m_SrcBlendPropertyID; // 0x74
	private readonly int m_DestBlendPropertyID; // 0x78
	private readonly int m_ZWritePropertyID; // 0x7C
	private const string KEYWORD_SWITCH_BEFORE = "SWITCH_BEFORE";
	private const string KEYWORD_SWITCH_ING = "SWITCH_ING";
	private const string KEYWORD_SWITCH_AFTER = "SWITCH_AFTER";
	private const string KEYWORD_BLEND_ON = "BLEND_ON";
	private bool m_BlendRateChanged; // 0x80
	private float m_LastDistance; // 0x84
	private bool m_IsBlendModeInited; // 0x88
	private bool m_IsBlendModeTransparent; // 0x89
	private EnvChangeController.EnvState m_EnvState; // 0x8C
	private EnvChangeController.EnvState m_LastEnvState; // 0x90
	private Action m_FadeOutCb; // 0x98
	private bool m_IsFadeOutCbCalled; // 0xA0
	private Action m_EnvChangeDoneCb; // 0xA8
	private bool m_IsEnvChangeDoneCbCalled; // 0xB0
	private bool m_IsEnvSwitchStartDispatched; // 0xB1
	private bool m_IsEnvSwitchEndDispatched; // 0xB2
	private CameraClearFlags m_GameCamOriCameraClearFlags; // 0xB4
	private bool m_GameCamOriCameraClearFlagsChanged; // 0xB8

	// Methods

	// RVA: 0x56634EC Offset: 0x56634EC VA: 0x56634EC
	public static void RegisterWorker(EnvChangeWorker worker) { }

	// RVA: 0x5663A9C Offset: 0x5663A9C VA: 0x5663A9C
	public static void UnregisterWorker(EnvChangeWorker worker) { }

	// RVA: 0x566387C Offset: 0x566387C VA: 0x566387C
	public void OnWorkerAdded(EnvChangeWorker w) { }

	// RVA: 0x5664BEC Offset: 0x5664BEC VA: 0x5664BEC
	public void Reset() { }

	// RVA: 0x5664CA8 Offset: 0x5664CA8 VA: 0x5664CA8
	public bool IsBeforeSwitchStart() { }

	// RVA: 0x5664D14 Offset: 0x5664D14 VA: 0x5664D14
	public bool IsAfterSwitchEnd() { }

	// RVA: 0x5664D98 Offset: 0x5664D98 VA: 0x5664D98
	public void StartSwitch() { }

	// RVA: 0x5664DFC Offset: 0x5664DFC VA: 0x5664DFC
	public void StopSwitch() { }

	// RVA: 0x5664E5C Offset: 0x5664E5C VA: 0x5664E5C
	public void ChangeStateAFTER() { }

	// RVA: 0x5664EE4 Offset: 0x5664EE4 VA: 0x5664EE4
	public void ChangeStateBEFORE() { }

	// RVA: 0x5664F6C Offset: 0x5664F6C VA: 0x5664F6C
	public void SetBlend(float rate) { }

	// RVA: 0x566506C Offset: 0x566506C VA: 0x566506C
	public void RegisterFadeOutCb(Action cb) { }

	// RVA: 0x56650E4 Offset: 0x56650E4 VA: 0x56650E4
	public void RegisterEnvChangeDoneCb(Action cb) { }

	[IDTag(1)]
	// RVA: 0x566515C Offset: 0x566515C VA: 0x566515C
	public void UpdateStartPosition() { }

	// RVA: 0x566536C Offset: 0x566536C VA: 0x566536C
	public void DisableNormalSkybox() { }

	// RVA: 0x5665554 Offset: 0x5665554 VA: 0x5665554
	private void Awake() { }

	// RVA: 0x5665C38 Offset: 0x5665C38 VA: 0x5665C38
	private void OnEnable() { }

	// RVA: 0x5665D10 Offset: 0x5665D10 VA: 0x5665D10
	private void Update() { }

	// RVA: 0x56667DC Offset: 0x56667DC VA: 0x56667DC
	private void OnDestroy() { }

	// RVA: 0x5665754 Offset: 0x5665754 VA: 0x5665754
	private void UpdateAllPendingWorkers() { }

	[IDTag(0)]
	// RVA: 0x5663EBC Offset: 0x5663EBC VA: 0x5663EBC
	private void UpdateMatState(EnvChangeWorker w) { }

	// RVA: 0x5664340 Offset: 0x5664340 VA: 0x5664340
	private void UpdateMatDist(EnvChangeWorker w) { }

	// RVA: 0x5664884 Offset: 0x5664884 VA: 0x5664884
	private void UpdateMatBlend(EnvChangeWorker w) { }

	// RVA: 0x56645AC Offset: 0x56645AC VA: 0x56645AC
	private void UpdateMatBlendMode(EnvChangeWorker w, bool isTransparent) { }

	[IDTag(1)]
	// RVA: 0x566625C Offset: 0x566625C VA: 0x566625C
	private void UpdateMatState() { }

	[IDTag(0)]
	// RVA: 0x5663C54 Offset: 0x5663C54 VA: 0x5663C54
	private void UpdateStartPosition(EnvChangeWorker w) { }

	// RVA: 0x5664538 Offset: 0x5664538 VA: 0x5664538
	private bool IsTransparentForBlending() { }

	// RVA: 0x5666B0C Offset: 0x5666B0C VA: 0x5666B0C
	private bool IsBlending() { }

	// RVA: 0x5666BA4 Offset: 0x5666BA4 VA: 0x5666BA4
	private bool IsOuter() { }

	// RVA: 0x5666160 Offset: 0x5666160 VA: 0x5666160
	private void UpdateEnvState() { }

	// RVA: 0x5666C18 Offset: 0x5666C18 VA: 0x5666C18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EnvState // TypeDefIndex: 32570
{

	// Fields
	public int value__; // 0x0
	public const EnvChangeController.EnvState BEFORE = 0;
	public const EnvChangeController.EnvState SWITCHING = 1;
	public const EnvChangeController.EnvState AFTER = 2;
}
