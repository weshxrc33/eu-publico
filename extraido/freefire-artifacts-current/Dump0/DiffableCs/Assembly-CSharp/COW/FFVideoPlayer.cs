// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FFVideoPlayer : MonoBehaviour // TypeDefIndex: 32063
{

	// Fields
	private ICustomVideoPlayer videoPlayer; // 0x20
	private UITexture rawImage; // 0x28
	private bool m_IsAndroidVideoPlayer; // 0x30
	public Action onVideoPrepare; // 0x38
	public Action onVideoStart; // 0x40
	public Action onVideoEnd; // 0x48
	public Action onVideoSeekTo; // 0x50

	// Properties
	public VideoState videoState { get; }
	public float time { get; }
	public int length { get; }

	// Methods

	// RVA: 0x54C8284 Offset: 0x54C8284 VA: 0x54C8284
	public VideoState get_videoState() { }

	// RVA: 0x54C83A0 Offset: 0x54C83A0 VA: 0x54C83A0
	public float get_time() { }

	// RVA: 0x54C84C4 Offset: 0x54C84C4 VA: 0x54C84C4
	public int get_length() { }

	// RVA: 0x54C85F0 Offset: 0x54C85F0 VA: 0x54C85F0
	private void init() { }

	// RVA: 0x54C8700 Offset: 0x54C8700 VA: 0x54C8700
	private void InitVideoPlayer(bool useUnityVideoPlayer = false) { }

	// RVA: 0x54C8D3C Offset: 0x54C8D3C VA: 0x54C8D3C
	public void InitUnityVideoPLayer() { }

	// RVA: 0x54C9398 Offset: 0x54C9398 VA: 0x54C9398
	public void PrepareWithoutDestory(VideoClip clip, float volume = 100, bool islooping = false, bool useUnityVideoPlayer = false) { }

	// RVA: 0x54C960C Offset: 0x54C960C VA: 0x54C960C
	public void Prepare(string path, int width, int height, float volume = 100, bool islooping = false, bool userUnityVideoPlayer = false) { }

	// RVA: 0x54C9920 Offset: 0x54C9920 VA: 0x54C9920
	public Vector2 GetTextureSize() { }

	// RVA: 0x54C9B34 Offset: 0x54C9B34 VA: 0x54C9B34
	public void DestroyPlay() { }

	// RVA: 0x54CA1CC Offset: 0x54CA1CC VA: 0x54CA1CC
	private void Update() { }

	// RVA: 0x54CA368 Offset: 0x54CA368 VA: 0x54CA368
	private void OnDestroy() { }

	// RVA: 0x54CA3C8 Offset: 0x54CA3C8 VA: 0x54CA3C8
	public bool Play() { }

	// RVA: 0x54CA560 Offset: 0x54CA560 VA: 0x54CA560
	public bool Pause() { }

	// RVA: 0x54CA6F8 Offset: 0x54CA6F8 VA: 0x54CA6F8
	public bool PrepareSeekTo() { }

	// RVA: 0x54CA898 Offset: 0x54CA898 VA: 0x54CA898
	public bool SeekTo(float time) { }

	// RVA: 0x54CAA54 Offset: 0x54CAA54 VA: 0x54CAA54
	private void OnVideoStart() { }

	// RVA: 0x54CAAC8 Offset: 0x54CAAC8 VA: 0x54CAAC8
	private void OnVideoEnd() { }

	// RVA: 0x54CAB3C Offset: 0x54CAB3C VA: 0x54CAB3C
	private void OnVideoPrepareCompleted() { }

	// RVA: 0x54CABB0 Offset: 0x54CABB0 VA: 0x54CABB0
	private void OnVideoSeekCompleted() { }

	// RVA: 0x54CAC24 Offset: 0x54CAC24 VA: 0x54CAC24
	private void OnApplicationPause(bool pause) { }

	// RVA: 0x54CAD3C Offset: 0x54CAD3C VA: 0x54CAD3C
	public void .ctor() { }
}
