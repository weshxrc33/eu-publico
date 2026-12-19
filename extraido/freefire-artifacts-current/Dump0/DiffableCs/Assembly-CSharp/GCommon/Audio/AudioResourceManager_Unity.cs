// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public class AudioResourceManager_Unity : AudioResourceManager, IReusableObjectOwner // TypeDefIndex: 39536
{

	// Fields
	private ResourceRefCache m_AudioClipCache; // 0x10
	private readonly Dictionary<GameObject, ObjectPool<AudioResource>> m_AudioResourcePool; // 0x18
	private GameObject m_OwnedObject; // 0x20
	private readonly Dictionary<int, GameObject> m_OneShotPool; // 0x28
	private readonly Dictionary<int, Action> m_CallBackPool; // 0x30
	private const int ForcePositive = 251658240;
	private float m_AsyncLoadMaxDelay; // 0x38
	public bool EnableAutoAsyncLoad; // 0x3C
	private readonly SortedDictionary<uint, AudioAsyncLoadData_Unity> m_AsyncLoadingData; // 0x40
	private readonly Dictionary<uint, uint> m_PlayingIDTicketMap; // 0x48
	private readonly List<uint> m_AsyncLoadingToRemove; // 0x50
	private readonly Stack<AudioAsyncLoadData_Unity> m_PooledAsyncLoadingData; // 0x58
	private Action<uint, bool, Object> m_OnAudioAsyncLoaded; // 0x60
	private ResourceRefCache m_MultiSoundCache; // 0x68

	// Methods

	// RVA: 0x732A734 Offset: 0x732A734 VA: 0x732A734 Slot: 4
	public override void OnInit() { }

	// RVA: 0x732A81C Offset: 0x732A81C VA: 0x732A81C Slot: 5
	public override void RunOneFrame(float deltaTime) { }

	// RVA: 0x732AC98 Offset: 0x732AC98 VA: 0x732AC98 Slot: 6
	public override void OnGameDestroy() { }

	// RVA: 0x732B1B4 Offset: 0x732B1B4 VA: 0x732B1B4 Slot: 7
	public override void OnCleanUp() { }

	// RVA: 0x73266B0 Offset: 0x73266B0 VA: 0x73266B0
	public void RecycleReusableObject(int ticket) { }

	// RVA: 0x732B1E4 Offset: 0x732B1E4 VA: 0x732B1E4 Slot: 10
	public void OnReusableObjectRecycled(ResourceID rID, GameObject obj) { }

	// RVA: 0x732B3F8 Offset: 0x732B3F8 VA: 0x732B3F8
	public void BindOnwer(GameObject owner) { }

	// RVA: 0x73278A8 Offset: 0x73278A8 VA: 0x73278A8
	public AudioResource AllocAudioResource(ResourceID sound, GameObject emitter, bool loadClip = true) { }

	// RVA: 0x7326A80 Offset: 0x7326A80 VA: 0x7326A80
	public int AllocAudioObject(ResourceID sound, float volume, out AudioSource audio, out ReusableObject reusableObject, Action endCallback) { }

	// RVA: 0x732B5EC Offset: 0x732B5EC VA: 0x732B5EC
	public GameObject GetPresetPrefab(ResourceID resourceID) { }

	// RVA: 0x732B684 Offset: 0x732B684 VA: 0x732B684
	public void RecyclePresetPrefab(ResourceID resourceID, GameObject prefab) { }

	// RVA: 0x7327D1C Offset: 0x7327D1C VA: 0x7327D1C
	public void CollectAudioResource(AudioResource res, GameObject emitter) { }

	// RVA: 0x7327298 Offset: 0x7327298 VA: 0x7327298
	public void CollectAudioObject(int ticket) { }

	// RVA: 0x732751C Offset: 0x732751C VA: 0x732751C
	public bool IsOneShotPlaying(int ticket) { }

	// RVA: 0x732B400 Offset: 0x732B400 VA: 0x732B400
	public AudioClip LoadAudioClip(ResourceID sound) { }

	// RVA: 0x732B798 Offset: 0x732B798 VA: 0x732B798
	public bool IsAudioLoaded(ResourceID sound) { }

	// RVA: 0x732ACBC Offset: 0x732ACBC VA: 0x732ACBC
	public void UnloadAllAudio() { }

	// RVA: 0x732B6F4 Offset: 0x732B6F4 VA: 0x732B6F4
	public void UnloadAudio(ResourceID sound) { }

	// RVA: 0x732B7B8 Offset: 0x732B7B8 VA: 0x732B7B8
	public void UnloadAudiosByABPath(string abPath) { }

	// RVA: 0x732B85C Offset: 0x732B85C VA: 0x732B85C
	private void ClearAudioClip(ResourceID soundID, Object obj) { }

	// RVA: 0x732B99C Offset: 0x732B99C VA: 0x732B99C Slot: 8
	public override void SetAsyncLoad(bool enable, float maxDelay) { }

	// RVA: 0x732B9A8 Offset: 0x732B9A8 VA: 0x732B9A8
	private void PoolReturnAsyncLoadingData(AudioAsyncLoadData_Unity data) { }

	// RVA: 0x732BA54 Offset: 0x732BA54 VA: 0x732BA54
	public AudioAsyncLoadData PoolGetAsyncLoadData() { }

	// RVA: 0x732BB08 Offset: 0x732BB08 VA: 0x732BB08
	public bool IsSoundLoading(uint playingID) { }

	// RVA: 0x732BBC8 Offset: 0x732BBC8 VA: 0x732BBC8
	public uint LoadAudioClipAsync(AudioAsyncLoadData_Unity data) { }

	// RVA: 0x732BCF0 Offset: 0x732BCF0 VA: 0x732BCF0
	private void OnAudioClipAsyncLoaded(uint ticket, bool ok, Object obj) { }

	// RVA: 0x732C108 Offset: 0x732C108 VA: 0x732C108
	private void PlayAsyncLoadedSound(AudioAsyncLoadData_Unity data) { }

	// RVA: 0x732A898 Offset: 0x732A898 VA: 0x732A898
	private void CheckAsyncLoadingTimeOut() { }

	// RVA: 0x732AFD4 Offset: 0x732AFD4 VA: 0x732AFD4
	private void CancelAllAsyncLoadings() { }

	// RVA: 0x732C28C Offset: 0x732C28C VA: 0x732C28C Slot: 9
	public override void CancelAsyncLoading(uint playingID) { }

	// RVA: 0x732C214 Offset: 0x732C214 VA: 0x732C214
	private void CancelAsyncLoading(AudioAsyncLoadData_Unity data) { }

	// RVA: 0x732C3A4 Offset: 0x732C3A4 VA: 0x732C3A4
	internal MultiSound LoadMultiSound(ResourceID soundID) { }

	// RVA: 0x732C594 Offset: 0x732C594 VA: 0x732C594
	public void .ctor() { }
}
