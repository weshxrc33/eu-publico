// Dll : Assembly-CSharp.dll
// Namespace: 
public class UnityVideoPlayer : ICustomVideoPlayer // TypeDefIndex: 548
{

	// Fields
	private VideoPlayer videoPlayer; // 0x10
	private RenderTexture mRT; // 0x18
	[CompilerGenerated]
	private bool <isInit>k__BackingField; // 0x20
	private bool islooping; // 0x21
	[CompilerGenerated]
	private Action <onVideoPrepare>k__BackingField; // 0x28
	[CompilerGenerated]
	private Action <onVideoStart>k__BackingField; // 0x30
	[CompilerGenerated]
	private Action <onVideoEnd>k__BackingField; // 0x38
	[CompilerGenerated]
	private Action <onVideoSeek>k__BackingField; // 0x40
	[CompilerGenerated]
	private VideoState <videoState>k__BackingField; // 0x48
	private VideoState mLastVideoState; // 0x4C
	private bool isSeekTo; // 0x50
	private GameObject gameObject; // 0x58
	private uint iDelayKey; // 0x60

	// Properties
	public bool isInit { get; set; }
	public bool isLooping { get; set; }
	public float time { get; }
	public float length { get; }
	public Action onVideoPrepare { get; set; }
	public Action onVideoStart { get; set; }
	public Action onVideoEnd { get; set; }
	public Action onVideoSeek { get; set; }
	public VideoState videoState { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3FAE7D4 Offset: 0x3FAE7D4 VA: 0x3FAE7D4 Slot: 13
	public bool get_isInit() { }

	[CompilerGenerated]
	// RVA: 0x3FAE7DC Offset: 0x3FAE7DC VA: 0x3FAE7DC
	private void set_isInit(bool value) { }

	// RVA: 0x3FAE7E4 Offset: 0x3FAE7E4 VA: 0x3FAE7E4 Slot: 15
	public void set_isLooping(bool value) { }

	// RVA: 0x3FAE8AC Offset: 0x3FAE8AC VA: 0x3FAE8AC Slot: 14
	public bool get_isLooping() { }

	// RVA: 0x3FAE8B4 Offset: 0x3FAE8B4 VA: 0x3FAE8B4 Slot: 16
	public float get_time() { }

	// RVA: 0x3FAE97C Offset: 0x3FAE97C VA: 0x3FAE97C Slot: 17
	public float get_length() { }

	[CompilerGenerated]
	// RVA: 0x3FAEA44 Offset: 0x3FAEA44 VA: 0x3FAEA44 Slot: 19
	public Action get_onVideoPrepare() { }

	[CompilerGenerated]
	// RVA: 0x3FAEA4C Offset: 0x3FAEA4C VA: 0x3FAEA4C Slot: 20
	public void set_onVideoPrepare(Action value) { }

	[CompilerGenerated]
	// RVA: 0x3FAEA54 Offset: 0x3FAEA54 VA: 0x3FAEA54 Slot: 21
	public Action get_onVideoStart() { }

	[CompilerGenerated]
	// RVA: 0x3FAEA5C Offset: 0x3FAEA5C VA: 0x3FAEA5C Slot: 22
	public void set_onVideoStart(Action value) { }

	[CompilerGenerated]
	// RVA: 0x3FAEA64 Offset: 0x3FAEA64 VA: 0x3FAEA64 Slot: 23
	public Action get_onVideoEnd() { }

	[CompilerGenerated]
	// RVA: 0x3FAEA6C Offset: 0x3FAEA6C VA: 0x3FAEA6C Slot: 24
	public void set_onVideoEnd(Action value) { }

	[CompilerGenerated]
	// RVA: 0x3FAEA74 Offset: 0x3FAEA74 VA: 0x3FAEA74 Slot: 25
	public Action get_onVideoSeek() { }

	[CompilerGenerated]
	// RVA: 0x3FAEA7C Offset: 0x3FAEA7C VA: 0x3FAEA7C Slot: 26
	public void set_onVideoSeek(Action value) { }

	[CompilerGenerated]
	// RVA: 0x3FAEA84 Offset: 0x3FAEA84 VA: 0x3FAEA84 Slot: 18
	public VideoState get_videoState() { }

	[CompilerGenerated]
	// RVA: 0x3FAEA8C Offset: 0x3FAEA8C VA: 0x3FAEA8C
	private void set_videoState(VideoState value) { }

	// RVA: 0x3FAEA94 Offset: 0x3FAEA94 VA: 0x3FAEA94
	public void .ctor(GameObject go) { }

	// RVA: 0x3FAEAC8 Offset: 0x3FAEAC8 VA: 0x3FAEAC8
	private void Oninit() { }

	// RVA: 0x3FAEE80 Offset: 0x3FAEE80 VA: 0x3FAEE80 Slot: 12
	public Texture GetTexture() { }

	// RVA: 0x3FAEE9C Offset: 0x3FAEE9C VA: 0x3FAEE9C Slot: 4
	public void Prepare(VideoClip clip, float volume = 100, bool islooping = false) { }

	// RVA: 0x3FAF0D4 Offset: 0x3FAF0D4 VA: 0x3FAF0D4 Slot: 5
	public void Prepare(string path, int width, int height, float volume = 100, bool islooping = false) { }

	// RVA: 0x3FAF300 Offset: 0x3FAF300 VA: 0x3FAF300 Slot: 8
	public void Destroy() { }

	// RVA: 0x3FAF688 Offset: 0x3FAF688 VA: 0x3FAF688 Slot: 6
	public bool Play() { }

	// RVA: 0x3FAF898 Offset: 0x3FAF898 VA: 0x3FAF898 Slot: 7
	public bool Pause() { }

	// RVA: 0x3FAF964 Offset: 0x3FAF964 VA: 0x3FAF964 Slot: 10
	public bool PrepareSeekTo() { }

	// RVA: 0x3FAF9F8 Offset: 0x3FAF9F8 VA: 0x3FAF9F8 Slot: 11
	public bool SeekTo(float time) { }

	// RVA: 0x3FAFAF4 Offset: 0x3FAFAF4 VA: 0x3FAFAF4 Slot: 9
	public void Update() { }

	// RVA: 0x3FAFAF8 Offset: 0x3FAFAF8 VA: 0x3FAFAF8
	private void OnVideoStart(VideoPlayer source) { }

	// RVA: 0x3FAFB28 Offset: 0x3FAFB28 VA: 0x3FAFB28
	private void OnVideoEnd(VideoPlayer source) { }

	// RVA: 0x3FAFB58 Offset: 0x3FAFB58 VA: 0x3FAFB58
	private void OnVideoPrepareCompleted(VideoPlayer source) { }

	// RVA: 0x3FAFB88 Offset: 0x3FAFB88 VA: 0x3FAFB88
	private void OnVideoSeekCompleted(VideoPlayer source) { }

	// RVA: 0x3FAFCD4 Offset: 0x3FAFCD4 VA: 0x3FAFCD4
	private void OnErrorReceived(VideoPlayer source, string message) { }

	// RVA: 0x3FAFD78 Offset: 0x3FAFD78 VA: 0x3FAFD78 Slot: 27
	public void OnApplicationPause(bool pause) { }

	[CompilerGenerated]
	// RVA: 0x3FAFD7C Offset: 0x3FAFD7C VA: 0x3FAFD7C
	private void <OnVideoSeekCompleted>b__52_0() { }
}
