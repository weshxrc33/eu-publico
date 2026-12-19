// Dll : UnityEngine.UnityWebRequestAudioModule.dll
// Namespace: UnityEngine.Networking
[NativeHeader("Modules/UnityWebRequestAudio/Public/DownloadHandlerAudioClip.h")]
public sealed class DownloadHandlerAudioClip : DownloadHandler // TypeDefIndex: 44541
{

	// Fields
	private NativeArray<byte> m_NativeData; // 0x18

	// Properties
	[NativeThrows]
	public AudioClip audioClip { get; }

	// Methods

	// RVA: 0x8E36FC8 Offset: 0x8E36FC8 VA: 0x8E36FC8
	private static IntPtr Create(DownloadHandlerAudioClip obj, string url, AudioType audioType) { }

	// RVA: 0x8E37034 Offset: 0x8E37034 VA: 0x8E37034
	private void InternalCreateAudioClip(string url, AudioType audioType) { }

	// RVA: 0x8E37094 Offset: 0x8E37094 VA: 0x8E37094
	public void .ctor(string url, AudioType audioType) { }

	// RVA: 0x8E370FC Offset: 0x8E370FC VA: 0x8E370FC Slot: 6
	protected override NativeArray<byte> GetNativeData() { }

	// RVA: 0x8E37108 Offset: 0x8E37108 VA: 0x8E37108 Slot: 5
	public override void Dispose() { }

	// RVA: 0x8E37138 Offset: 0x8E37138 VA: 0x8E37138 Slot: 8
	protected override string GetText() { }

	// RVA: 0x8E3718C Offset: 0x8E3718C VA: 0x8E3718C
	public AudioClip get_audioClip() { }

	// RVA: 0x8E371DC Offset: 0x8E371DC VA: 0x8E371DC
	public static AudioClip GetContent(UnityWebRequest www) { }
}
