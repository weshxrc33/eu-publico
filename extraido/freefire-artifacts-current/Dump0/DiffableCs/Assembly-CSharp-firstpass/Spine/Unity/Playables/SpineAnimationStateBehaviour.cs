// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity.Playables
[Serializable]
public class SpineAnimationStateBehaviour : PlayableBehaviour // TypeDefIndex: 42029
{

	// Fields
	public AnimationReferenceAsset animationReference; // 0x10
	public bool loop; // 0x18
	public bool customDuration; // 0x19
	public bool useBlendDuration; // 0x1A
	[SerializeField]
	private bool isInitialized; // 0x1B
	public float mixDuration; // 0x1C
	public bool holdPrevious; // 0x20
	[Range(0, 1)]
	public float attachmentThreshold; // 0x24
	[Range(0, 1)]
	public float eventThreshold; // 0x28
	[Range(0, 1)]
	public float drawOrderThreshold; // 0x2C

	// Methods

	// RVA: 0x145DCE4 Offset: 0x145DCE4 VA: 0x145DCE4
	public void .ctor() { }
}
