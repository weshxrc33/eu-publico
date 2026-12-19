// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceAudioClip : UGCResource // TypeDefIndex: 33333
{

	// Fields
	private bool m_isCustomAudioClip; // 0x50
	private AudioClip m_unityAudioClip; // 0x58
	private byte[] m_cacheData; // 0x60

	// Properties
	public AudioClip Clip { get; }

	// Methods

	// RVA: 0x590AE34 Offset: 0x590AE34 VA: 0x590AE34
	public AudioClip get_Clip() { }

	// RVA: 0x590AE8C Offset: 0x590AE8C VA: 0x590AE8C Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x590B260 Offset: 0x590B260 VA: 0x590B260 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x590B348 Offset: 0x590B348 VA: 0x590B348 Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x590B3DC Offset: 0x590B3DC VA: 0x590B3DC
	public static void Play3DLoopStart(string ffResNameOrUUID, Transform parent, ResourceID audioSourceID, Action<GameObject> callback, float volume = 1, float distance = -1) { }

	// RVA: 0x590B7EC Offset: 0x590B7EC VA: 0x590B7EC
	public static void Play2DLoopStart(string ffResNameOrUUID, Action<AudioResource> callback, float volume = 1, ESoundOwner owner_type = 0, int inGameGroup = -1) { }

	// RVA: 0x590BF80 Offset: 0x590BF80 VA: 0x590BF80
	public static void PlayOneShot(string ffResNameOrUUID, float volume = 1, float speed = 1, Action<GameObject> callback) { }

	// RVA: 0x590C3AC Offset: 0x590C3AC VA: 0x590C3AC
	public static void StopPlayShot(GameObject go) { }

	// RVA: 0x590C57C Offset: 0x590C57C VA: 0x590C57C
	public void .ctor() { }

	// RVA: 0x590C58C Offset: 0x590C58C VA: 0x590C58C
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x590C5F0 Offset: 0x590C5F0 VA: 0x590C5F0
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x590C668 Offset: 0x590C668 VA: 0x590C668
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 33330
{

	// Fields
	public AudioEngine_Unity unityAudioEngine; // 0x10
	public float volume; // 0x18
	public float speed; // 0x1C
	public Action<GameObject> callback; // 0x20

	// Methods

	// RVA: 0x590C3A4 Offset: 0x590C3A4 VA: 0x590C3A4
	public void .ctor() { }

	// RVA: 0x590C6BC Offset: 0x590C6BC VA: 0x590C6BC
	internal void <PlayOneShot>b__0(bool succ, UGCResourceAudioClip resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 33331
{

	// Fields
	public AudioSource audioSource; // 0x10
	public Action<GameObject> callback; // 0x18
	public GameObject objUsePlayer; // 0x20

	// Methods

	// RVA: 0x590B7E4 Offset: 0x590B7E4 VA: 0x590B7E4
	public void .ctor() { }

	// RVA: 0x590C818 Offset: 0x590C818 VA: 0x590C818
	internal void <Play3DLoopStart>b__0(bool _, UGCResourceAudioClip resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 33332
{

	// Fields
	public string ffResNameOrUUID; // 0x10
	public AudioResource audioRes; // 0x18
	public AudioEngine_Unity unityAudioEngine; // 0x20
	public Action<AudioResource> callback; // 0x28

	// Methods

	// RVA: 0x590BF78 Offset: 0x590BF78 VA: 0x590BF78
	public void .ctor() { }

	// RVA: 0x590C964 Offset: 0x590C964 VA: 0x590C964
	internal void <Play2DLoopStart>b__0(bool succ, UGCResourceAudioClip resObj) { }
}
