// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio.VolumeMonitor
public class AudioVolumeMonitor : MonoBehaviour // TypeDefIndex: 39547
{

	// Fields
	public AudioListener audioListener; // 0x20
	private int m_FrameSampleNumber; // 0x28
	private int m_ChannelNum; // 0x2C
	private float[][] m_CurrSampleData; // 0x30
	private const float MIN_VOLUME_DB = -120;
	private readonly float MIN_VOLUME_PCM; // 0x38
	private float m_VolumeAlertThreshold; // 0x3C
	public AudioVolumeMonitor.VolumeAlertDelegate volumeAlertCallback; // 0x40
	public AudioVolumeMonitor.VolumeAlertEndDelegate volumeAlertEndCallback; // 0x48
	private const float ALERT_TIME = 1;
	private const float VOLUME_EPSILON = 0.005;
	private float m_CurrAlertTimeCount; // 0x50
	private float m_CurrAlertPCMVolume; // 0x54

	// Properties
	private bool CurrListenerAvailable { get; }
	public float VolumeAlertThreshold { set; }
	public float VolumeAlertThresholdDb { get; }

	// Methods

	// RVA: 0x732E7AC Offset: 0x732E7AC VA: 0x732E7AC
	private bool get_CurrListenerAvailable() { }

	// RVA: 0x732E864 Offset: 0x732E864 VA: 0x732E864
	public void set_VolumeAlertThreshold(float value) { }

	// RVA: 0x732E884 Offset: 0x732E884 VA: 0x732E884
	public float get_VolumeAlertThresholdDb() { }

	// RVA: 0x732E8B8 Offset: 0x732E8B8 VA: 0x732E8B8
	public float VolumePCM2Db(float pcmValue) { }

	// RVA: 0x732E8EC Offset: 0x732E8EC VA: 0x732E8EC
	private void Awake() { }

	// RVA: 0x732E990 Offset: 0x732E990 VA: 0x732E990
	private void FixedUpdate() { }

	// RVA: 0x732EC4C Offset: 0x732EC4C VA: 0x732EC4C
	private bool GetCurrentListener() { }

	// RVA: 0x732EE98 Offset: 0x732EE98 VA: 0x732EE98
	private void UpdateSampleSettings() { }

	// RVA: 0x732F098 Offset: 0x732F098 VA: 0x732F098
	private void AlertUpdate(Nullable<float> alertVolume) { }

	// RVA: 0x732F1E8 Offset: 0x732F1E8 VA: 0x732F1E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class VolumeAlertDelegate : MulticastDelegate // TypeDefIndex: 39544
{

	// Methods

	// RVA: 0x732F280 Offset: 0x732F280 VA: 0x732F280
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x732F324 Offset: 0x732F324 VA: 0x732F324 Slot: 13
	public virtual void Invoke(float volume, float volumeDb);

	// RVA: 0x732F338 Offset: 0x732F338 VA: 0x732F338 Slot: 14
	public virtual IAsyncResult BeginInvoke(float volume, float volumeDb, AsyncCallback callback, object object);

	// RVA: 0x732F404 Offset: 0x732F404 VA: 0x732F404 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class VolumeAlertEndDelegate : MulticastDelegate // TypeDefIndex: 39545
{

	// Methods

	// RVA: 0x732F468 Offset: 0x732F468 VA: 0x732F468
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x732F508 Offset: 0x732F508 VA: 0x732F508 Slot: 13
	public virtual void Invoke();

	// RVA: 0x732F51C Offset: 0x732F51C VA: 0x732F51C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x732F574 Offset: 0x732F574 VA: 0x732F574 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39546
{

	// Fields
	public static readonly AudioVolumeMonitor.<>c <>9; // 0x0
	public static Func<float, float> <>9__23_0; // 0x8

	// Methods

	// RVA: 0x732F580 Offset: 0x732F580 VA: 0x732F580
	private static void .cctor() { }

	// RVA: 0x732F5E4 Offset: 0x732F5E4 VA: 0x732F5E4
	public void .ctor() { }

	// RVA: 0x732F5EC Offset: 0x732F5EC VA: 0x732F5EC
	internal float <FixedUpdate>b__23_0(float v) { }
}
