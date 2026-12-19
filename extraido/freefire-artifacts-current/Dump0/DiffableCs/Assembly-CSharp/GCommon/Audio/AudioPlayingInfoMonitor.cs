// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public class AudioPlayingInfoMonitor : MonoBehaviour // TypeDefIndex: 39520
{

	// Fields
	private const int UPDATE_FRAME_INTERVAL = 1;
	private const int MAX_SHOWING_FRAME_COUNT = 30;
	private int m_CurrUpdateFrameCount; // 0x20
	private Dictionary<int, PlayingAudioInfo> m_PlayingAudioInfoDict; // 0x28
	public AudioPlayingInfoMonitor.PlayingInfoUpdateCallbackDelegate playingInfoUpdateCallback; // 0x30
	public const float MIN_VOLUME_DB = -120;
	public static readonly float MIN_VOLUME_PCM; // 0x0
	private int m_FrameSampleNumber; // 0x38
	private int m_ChannelNum; // 0x3C
	private float[][] m_CurrSampleData; // 0x40
	private AudioListener m_AudioListener; // 0x48
	private float m_CurrVolumePCM; // 0x50

	// Properties
	private bool CurrListenerAvailable { get; }

	// Methods

	// RVA: 0x7320DC0 Offset: 0x7320DC0 VA: 0x7320DC0
	private bool get_CurrListenerAvailable() { }

	// RVA: 0x73210D8 Offset: 0x73210D8 VA: 0x73210D8
	private void OnEnable() { }

	// RVA: 0x732115C Offset: 0x732115C VA: 0x732115C
	private void OnDisable() { }

	// RVA: 0x7321168 Offset: 0x7321168 VA: 0x7321168
	private void FixedUpdate() { }

	// RVA: 0x7321AF0 Offset: 0x7321AF0 VA: 0x7321AF0
	public static string GetAudioName(ResourceID resID) { }

	// RVA: 0x732149C Offset: 0x732149C VA: 0x732149C
	public void UpdatePlayingInfo() { }

	// RVA: 0x7321B98 Offset: 0x7321B98 VA: 0x7321B98
	private void UpdateSampleSettings() { }

	// RVA: 0x7320DC4 Offset: 0x7320DC4 VA: 0x7320DC4
	private bool GetCurrentListener() { }

	// RVA: 0x7321284 Offset: 0x7321284 VA: 0x7321284
	private float GetCurrentVolume() { }

	// RVA: 0x7321D8C Offset: 0x7321D8C VA: 0x7321D8C
	public void .ctor() { }

	// RVA: 0x7321DA0 Offset: 0x7321DA0 VA: 0x7321DA0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class PlayingInfoUpdateCallbackDelegate : MulticastDelegate // TypeDefIndex: 39518
{

	// Methods

	// RVA: 0x73220A8 Offset: 0x73220A8 VA: 0x73220A8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x73221BC Offset: 0x73221BC VA: 0x73221BC Slot: 13
	public virtual void Invoke(Dictionary<int, PlayingAudioInfo> playingAudioInfoList, float volumePCM);

	// RVA: 0x73221D0 Offset: 0x73221D0 VA: 0x73221D0 Slot: 14
	public virtual IAsyncResult BeginInvoke(Dictionary<int, PlayingAudioInfo> playingAudioInfoList, float volumePCM, AsyncCallback callback, object object);

	// RVA: 0x7322294 Offset: 0x7322294 VA: 0x7322294 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39519
{

	// Fields
	public static readonly AudioPlayingInfoMonitor.<>c <>9; // 0x0
	public static Func<float, float> <>9__22_0; // 0x8

	// Methods

	// RVA: 0x73222A0 Offset: 0x73222A0 VA: 0x73222A0
	private static void .cctor() { }

	// RVA: 0x7322304 Offset: 0x7322304 VA: 0x7322304
	public void .ctor() { }

	// RVA: 0x732230C Offset: 0x732230C VA: 0x732230C
	internal float <GetCurrentVolume>b__22_0(float v) { }
}
