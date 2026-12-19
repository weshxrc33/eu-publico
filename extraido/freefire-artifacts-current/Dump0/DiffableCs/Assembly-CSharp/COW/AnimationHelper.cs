// Dll : Assembly-CSharp.dll
// Namespace: COW
[RequireComponent]
public class AnimationHelper : MonoBehaviour // TypeDefIndex: 32098
{

	// Fields
	private Animation m_Animation; // 0x20
	private List<string> m_AnimStateNames; // 0x28
	private string[] m_AnimClipNameArray; // 0x30

	// Methods

	// RVA: 0x551ACB8 Offset: 0x551ACB8 VA: 0x551ACB8
	private void Awake() { }

	// RVA: 0x551AD18 Offset: 0x551AD18 VA: 0x551AD18
	private void EnsureInitialized() { }

	// RVA: 0x551B1FC Offset: 0x551B1FC VA: 0x551B1FC
	public AnimationState GetAnimStateByIndex(int index) { }

	// RVA: 0x551B2E8 Offset: 0x551B2E8 VA: 0x551B2E8
	public string[] GetAnimClipNamesArray() { }

	// RVA: 0x551B3A8 Offset: 0x551B3A8 VA: 0x551B3A8
	public void PlayByIndexSetDuration(int index, float duration) { }

	// RVA: 0x551B4E4 Offset: 0x551B4E4 VA: 0x551B4E4
	public void PlayByIndex(int index) { }

	// RVA: 0x551B5CC Offset: 0x551B5CC VA: 0x551B5CC
	public void Play(int clipIndex, float startTime, float speed) { }

	// RVA: 0x551B6B8 Offset: 0x551B6B8 VA: 0x551B6B8
	public void SampleByIndex(int clipIndex, float samplePercentage) { }

	// RVA: 0x551B7C8 Offset: 0x551B7C8 VA: 0x551B7C8
	public void PlayQueuedByIndex(int index, QueueMode queue = 0) { }

	// RVA: 0x551B8C4 Offset: 0x551B8C4 VA: 0x551B8C4
	public void .ctor() { }
}
