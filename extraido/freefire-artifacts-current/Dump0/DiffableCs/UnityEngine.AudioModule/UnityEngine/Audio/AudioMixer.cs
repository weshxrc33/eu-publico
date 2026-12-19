// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine.Audio
[ExcludeFromObjectFactory]
[NativeHeader("Modules/Audio/Public/AudioMixer.h")]
[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioMixer.bindings.h")]
[ExcludeFromPreset]
public class AudioMixer : Object // TypeDefIndex: 44248
{

	// Methods

	// RVA: 0x8D3A544 Offset: 0x8D3A544 VA: 0x8D3A544
	internal void .ctor() { }

	[NativeMethod("FindSnapshotFromName")]
	// RVA: 0x8D3A5CC Offset: 0x8D3A5CC VA: 0x8D3A5CC
	public AudioMixerSnapshot FindSnapshot(string name) { }

	[NativeMethod("AudioMixerBindings::FindMatchingGroups", IsFreeFunction = true, HasExplicitThis = true)]
	// RVA: 0x8D3A630 Offset: 0x8D3A630 VA: 0x8D3A630
	public AudioMixerGroup[] FindMatchingGroups(string subPath) { }

	// RVA: 0x8D3A694 Offset: 0x8D3A694 VA: 0x8D3A694
	internal void TransitionToSnapshot(AudioMixerSnapshot snapshot, float timeToReach) { }

	[NativeMethod("TransitionToSnapshot")]
	// RVA: 0x8D3A994 Offset: 0x8D3A994 VA: 0x8D3A994
	private void TransitionToSnapshotInternal(AudioMixerSnapshot snapshot, float timeToReach) { }

	[NativeMethod]
	// RVA: 0x8D3AA0C Offset: 0x8D3AA0C VA: 0x8D3AA0C
	public bool SetFloat(string name, float value) { }
}
