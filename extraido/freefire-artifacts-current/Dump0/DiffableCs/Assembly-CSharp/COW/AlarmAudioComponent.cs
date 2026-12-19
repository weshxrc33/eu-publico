// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AlarmAudioComponent : MonoBehaviour // TypeDefIndex: 13542
{

	// Fields
	public float m_StartAlarmSecound; // 0x20
	public float m_EndAlarmSecound; // 0x24
	private AudioSource m_AlarmAudioSource; // 0x28
	private SafeZone m_SafeZone; // 0x30
	private AudioClip m_NormalAlarmSound; // 0x38
	private AudioClip m_SpecialAlarmSound; // 0x40
	private uint m_NormalAlarmLoadTicket; // 0x48
	private uint m_SpecialAlarmLoadTicket; // 0x4C
	private bool m_HasRequestedUnityAlarmClips; // 0x50
	private float m_OriginVolume; // 0x54
	private bool m_IsRegisterEvent; // 0x58

	// Methods

	// RVA: 0x5F1AF08 Offset: 0x5F1AF08 VA: 0x5F1AF08
	private void Awake() { }

	// RVA: 0x5F1B284 Offset: 0x5F1B284 VA: 0x5F1B284
	private void OnDestroy() { }

	// RVA: 0x5F1B4BC Offset: 0x5F1B4BC VA: 0x5F1B4BC
	private void OnSoundVolumeChanged() { }

	// RVA: 0x5F1B1C0 Offset: 0x5F1B1C0 VA: 0x5F1B1C0
	private void LoadUnityAlarmClips() { }

	// RVA: 0x5F1B870 Offset: 0x5F1B870 VA: 0x5F1B870
	private void EnsureUnityAlarmClips() { }

	// RVA: 0x5F1B5E0 Offset: 0x5F1B5E0 VA: 0x5F1B5E0
	private void LoadUnityAlarmClipsAsync() { }

	// RVA: 0x5F1BB30 Offset: 0x5F1BB30 VA: 0x5F1BB30
	private void OnNormalAlarmClipLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x5F1BC4C Offset: 0x5F1BC4C VA: 0x5F1BC4C
	private void OnSpecialAlarmClipLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x5F1B3E8 Offset: 0x5F1B3E8 VA: 0x5F1B3E8
	private void CancelUnityAlarmClipLoads() { }

	// RVA: 0x5F1BD68 Offset: 0x5F1BD68 VA: 0x5F1BD68
	private void Update() { }

	// RVA: 0x5F1C218 Offset: 0x5F1C218 VA: 0x5F1C218
	private void StopAlam() { }

	// RVA: 0x5F1C314 Offset: 0x5F1C314 VA: 0x5F1C314
	private void StartAlarm() { }

	// RVA: 0x5F1BEB8 Offset: 0x5F1BEB8 VA: 0x5F1BEB8
	private void UpdateAlarm() { }

	// RVA: 0x5F1C5D4 Offset: 0x5F1C5D4 VA: 0x5F1C5D4
	public void .ctor() { }
}
