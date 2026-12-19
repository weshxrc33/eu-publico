// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class VibrateSDKManager // TypeDefIndex: 39442
{

	// Fields
	private static VibrateSDKManager m_instance; // 0x0
	private static float m_maxDistForVibrate; // 0x8
	private Transform m_maxDistCameraTransform; // 0x10
	private VibrateSDKManager.IVibrate m_Vibrate; // 0x18
	private Thread m_PlayThread; // 0x20
	private AutoResetEvent m_plsyVibrateEvent; // 0x28
	private Dictionary<int, VibrateSDKData> m_vibrateCfgDic; // 0x30
	private VibrateSDKData m_currRunEffectData; // 0x38
	private VibrateSDKData m_currContinuousRunEffectData; // 0x40
	private List<VibrateSDKData> m_hearEnemyFootStepVibrates; // 0x48
	private float m_lastHearFootStepTime; // 0x50
	private int m_lastPlayHearFootStepIndex; // 0x54
	private VibrateSDKManager.ThreadRequest m_threadRequest; // 0x58
	private float m_currRunEffectStartTime; // 0x60
	private Dictionary<int, int> m_settingDic; // 0x68
	public bool isLocalPlayerDead; // 0x70
	[CompilerGenerated]
	private bool <isSupport>k__BackingField; // 0x71
	[CompilerGenerated]
	private bool <isHighQulity>k__BackingField; // 0x72
	private HashSet<int> m_disableGameVar; // 0x78

	// Properties
	public static VibrateSDKManager instance { get; }
	public bool IsCustomRoomObserver { get; }
	public bool isSupport { get; set; }
	public bool isHighQulity { get; set; }
	public bool vibrateEnabled { get; }
	public bool isMainSettingOpen { get; }

	// Methods

	// RVA: 0x73098F0 Offset: 0x73098F0 VA: 0x73098F0
	public static VibrateSDKManager get_instance() { }

	// RVA: 0x7309FEC Offset: 0x7309FEC VA: 0x7309FEC
	public bool get_IsCustomRoomObserver() { }

	[CompilerGenerated]
	// RVA: 0x730A0F4 Offset: 0x730A0F4 VA: 0x730A0F4
	public bool get_isSupport() { }

	[CompilerGenerated]
	// RVA: 0x730A0FC Offset: 0x730A0FC VA: 0x730A0FC
	private void set_isSupport(bool value) { }

	[CompilerGenerated]
	// RVA: 0x730A104 Offset: 0x730A104 VA: 0x730A104
	public bool get_isHighQulity() { }

	[CompilerGenerated]
	// RVA: 0x730A10C Offset: 0x730A10C VA: 0x730A10C
	private void set_isHighQulity(bool value) { }

	// RVA: 0x73099D0 Offset: 0x73099D0 VA: 0x73099D0
	public void .ctor() { }

	// RVA: 0x730A114 Offset: 0x730A114 VA: 0x730A114
	public void Init() { }

	// RVA: 0x730AAE8 Offset: 0x730AAE8 VA: 0x730AAE8
	private void UpdateVibrateDataSettingState() { }

	// RVA: 0x730AE64 Offset: 0x730AE64 VA: 0x730AE64
	public void InitGameVibrate(Transform cameraTransform) { }

	// RVA: 0x730AEC0 Offset: 0x730AEC0 VA: 0x730AEC0
	private void StartVibrateThread() { }

	// RVA: 0x730B078 Offset: 0x730B078 VA: 0x730B078
	public void ClearGameVibrate() { }

	// RVA: 0x730B1AC Offset: 0x730B1AC VA: 0x730B1AC
	public bool get_vibrateEnabled() { }

	// RVA: 0x730B25C Offset: 0x730B25C VA: 0x730B25C
	private void ThreadFunc() { }

	// RVA: 0x730B640 Offset: 0x730B640 VA: 0x730B640
	public void Play(int vibrateId) { }

	// RVA: 0x730B978 Offset: 0x730B978 VA: 0x730B978
	public void Play(int vibrateId, Vector3 worldPos) { }

	// RVA: 0x730BBA8 Offset: 0x730BBA8 VA: 0x730BBA8
	public void PlayHearEnemyStep(Vector3 worldPos) { }

	// RVA: 0x730BE90 Offset: 0x730BE90 VA: 0x730BE90
	public bool IsCanplayFootStepVibrate() { }

	// RVA: 0x730B86C Offset: 0x730B86C VA: 0x730B86C
	private bool isCanPlay(VibrateSDKData newVibrate) { }

	// RVA: 0x730BA6C Offset: 0x730BA6C VA: 0x730BA6C
	public bool WithinMaxDist(Vector3 worldPos) { }

	// RVA: 0x730BF28 Offset: 0x730BF28 VA: 0x730BF28
	public void Stop() { }

	// RVA: 0x730C0E8 Offset: 0x730C0E8 VA: 0x730C0E8
	public int PlayContinuous(int vibrateId) { }

	// RVA: 0x730C370 Offset: 0x730C370 VA: 0x730C370
	public void StopContinuous(int vibrateId) { }

	// RVA: 0x730C438 Offset: 0x730C438 VA: 0x730C438
	public void OnResetSetting() { }

	// RVA: 0x730C540 Offset: 0x730C540 VA: 0x730C540
	public bool isVibrateSettingOpen(int vibrateId) { }

	// RVA: 0x730AD00 Offset: 0x730AD00 VA: 0x730AD00
	private int GetSetting(int settingId) { }

	// RVA: 0x730AAB8 Offset: 0x730AAB8 VA: 0x730AAB8
	public bool get_isMainSettingOpen() { }

	// RVA: 0x730C690 Offset: 0x730C690 VA: 0x730C690
	public void OnApplicationQuit() { }

	// RVA: 0x730C7A0 Offset: 0x730C7A0 VA: 0x730C7A0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ThreadRequestType // TypeDefIndex: 39438
{

	// Fields
	public int value__; // 0x0
	public const VibrateSDKManager.ThreadRequestType None = -1;
	public const VibrateSDKManager.ThreadRequestType Stop = 1;
	public const VibrateSDKManager.ThreadRequestType Play = 2;
	public const VibrateSDKManager.ThreadRequestType Quit = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ThreadRequest // TypeDefIndex: 39439
{

	// Fields
	public VibrateSDKManager.ThreadRequestType requestType; // 0x10
	public VibrateSDKData requestCfg; // 0x18

	// Methods

	// RVA: 0x730AAD8 Offset: 0x730AAD8 VA: 0x730AAD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IVibrate // TypeDefIndex: 39440
{

	// Properties
	public abstract bool isHighQulity { get; }

	// Methods

	//  Slot: 0
	public abstract void Init();

	//  Slot: 1
	public abstract void Play(string heString, int loop, int amplitude);

	//  Slot: 2
	public abstract void Stop();

	//  Slot: 3
	public abstract void Quit();

	//  Slot: 4
	public abstract bool get_isHighQulity();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Vibrate_IOS : VibrateSDKManager.IVibrate // TypeDefIndex: 39441
{

	// Fields
	[CompilerGenerated]
	private bool <isHighQulity>k__BackingField; // 0x10

	// Properties
	public bool isHighQulity { get; set; }

	// Methods

	// RVA: 0x730C804 Offset: 0x730C804 VA: 0x730C804
	public static extern bool Vibrate_IsSupport() { }

	// RVA: 0x730C820 Offset: 0x730C820 VA: 0x730C820
	public static extern void Vibrate_Play(string heString, int loop, int amplitude) { }

	// RVA: 0x730C860 Offset: 0x730C860 VA: 0x730C860
	public static extern void Vibrate_Stop() { }

	// RVA: 0x730C864 Offset: 0x730C864 VA: 0x730C864
	public static extern void Vibrate_Quit() { }

	// RVA: 0x730C868 Offset: 0x730C868 VA: 0x730C868 Slot: 4
	public void Init() { }

	// RVA: 0x730C974 Offset: 0x730C974 VA: 0x730C974 Slot: 5
	public void Play(string heString, int loop, int amplitude) { }

	// RVA: 0x730CAA0 Offset: 0x730CAA0 VA: 0x730CAA0 Slot: 6
	public void Stop() { }

	// RVA: 0x730CB9C Offset: 0x730CB9C VA: 0x730CB9C Slot: 7
	public void Quit() { }

	[CompilerGenerated]
	// RVA: 0x730CC98 Offset: 0x730CC98 VA: 0x730CC98 Slot: 8
	public bool get_isHighQulity() { }

	[CompilerGenerated]
	// RVA: 0x730CCA0 Offset: 0x730CCA0 VA: 0x730CCA0
	private void set_isHighQulity(bool value) { }

	// RVA: 0x730AAB0 Offset: 0x730AAB0 VA: 0x730AAB0
	public void .ctor() { }
}
