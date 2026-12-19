// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public class AudioGroup : ISoundInstanceOwner // TypeDefIndex: 39513
{

	// Fields
	private readonly SoundGroupDesignData m_DesignData; // 0x10
	private readonly List<SoundInstance_Unity> m_Instances2D; // 0x18
	private readonly List<SoundInstance_Unity> m_Instances3D; // 0x20
	private readonly List<SoundInstance_Unity> m_VirtualVoices; // 0x28
	private readonly AudioDiscardLogic m_DiscardLogic; // 0x30
	private const float c_VirtualVoiceMoveThresholdDistSqr = 4;
	private Vector3 m_LastVirtualVoiceListenerPos; // 0x34

	// Methods

	// RVA: 0x731DFF0 Offset: 0x731DFF0 VA: 0x731DFF0
	public void .ctor() { }

	// RVA: 0x731E15C Offset: 0x731E15C VA: 0x731E15C
	public void .ctor(int instanceLimit3D, int maxPlayDistance) { }

	// RVA: 0x731E2DC Offset: 0x731E2DC VA: 0x731E2DC
	public void .ctor(SoundGroupDesignData data) { }

	// RVA: 0x731E420 Offset: 0x731E420 VA: 0x731E420
	public void RegisterVoice(SoundInstance_Unity voice, bool is3D) { }

	// RVA: 0x731E53C Offset: 0x731E53C VA: 0x731E53C
	public PlaySoundResult Can3DSoundPlay(Vector3 worldPos, Vector3 listenerPos) { }

	// RVA: 0x731EE30 Offset: 0x731EE30 VA: 0x731EE30
	private bool Is2DSoundInstanceLimited() { }

	// RVA: 0x731EF20 Offset: 0x731EF20 VA: 0x731EF20
	public bool CanPlay2DShot(ResourceID sound) { }

	// RVA: 0x731EB8C Offset: 0x731EB8C VA: 0x731EB8C
	public void KillOrVirtualize3DSound(SoundInstance_Unity sound) { }

	// RVA: 0x731E930 Offset: 0x731E930 VA: 0x731E930
	private int GetRealVoiceCount() { }

	// RVA: 0x731EFF0 Offset: 0x731EFF0 VA: 0x731EFF0
	private SoundInstance_Unity TryGetNearestVirtualVoice(Vector3 listenerPos, out float nearestDistanceSqr) { }

	// RVA: 0x731F1E4 Offset: 0x731F1E4 VA: 0x731F1E4
	private SoundInstance_Unity TryGetFarthestRealVoice(Vector3 listenerPos, out float farthestDistanceSqr) { }

	// RVA: 0x731F3EC Offset: 0x731F3EC VA: 0x731F3EC
	private void ResumeVirtualVoice(SoundInstance_Unity voice) { }

	// RVA: 0x731F5C4 Offset: 0x731F5C4 VA: 0x731F5C4 Slot: 4
	public void OnSoundInstanceStopped(SoundInstance instance) { }

	// RVA: 0x731F6A4 Offset: 0x731F6A4 VA: 0x731F6A4
	private void AutoResumeVirtualVoices() { }

	// RVA: 0x731F874 Offset: 0x731F874 VA: 0x731F874
	public void RunOneFrame() { }

	// RVA: 0x731F878 Offset: 0x731F878 VA: 0x731F878
	public void Clear() { }

	// RVA: 0x731F944 Offset: 0x731F944 VA: 0x731F944
	public void UpdatePlayParams(GameObject emitter, bool is3D, AudioPlaybackParams_Unity playParams) { }
}
