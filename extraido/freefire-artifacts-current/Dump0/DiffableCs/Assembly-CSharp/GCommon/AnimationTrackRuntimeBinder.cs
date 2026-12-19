// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[RequireComponent]
public class AnimationTrackRuntimeBinder : MonoBehaviour // TypeDefIndex: 38714
{

	// Fields
	public AnimationTrackBindingPreset[] Presets; // 0x20
	private bool m_Processed; // 0x28
	private PlayableDirector m_Director; // 0x30
	private TimelineAsset m_TimelineAsset; // 0x38
	private List<AnimationTrackProcessedBinding> m_ProcessedBindings; // 0x40

	// Methods

	// RVA: 0x711EE14 Offset: 0x711EE14 VA: 0x711EE14
	private void Awake() { }

	// RVA: 0x711F0E8 Offset: 0x711F0E8 VA: 0x711F0E8
	public void BindWithPreset() { }

	// RVA: 0x711FD00 Offset: 0x711FD00 VA: 0x711FD00
	public void UnbindWithPreset() { }

	// RVA: 0x711FE58 Offset: 0x711FE58 VA: 0x711FE58
	public void Restore() { }

	// RVA: 0x711F240 Offset: 0x711F240 VA: 0x711F240
	private bool ValidationCheck() { }

	// RVA: 0x711F304 Offset: 0x711F304 VA: 0x711F304
	private void ProcessBindingPreset(TimelineAsset timelineAsset) { }

	// RVA: 0x711FFAC Offset: 0x711FFAC VA: 0x711FFAC
	public void .ctor() { }
}
