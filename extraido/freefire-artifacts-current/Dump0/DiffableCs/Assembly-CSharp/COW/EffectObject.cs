// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EffectObject // TypeDefIndex: 15906
{

	// Fields
	public EEffectType effectType; // 0x10
	public bool isLoop; // 0x14
	public GameObject gameObject; // 0x18
	public SkinnedMeshRenderer[] effectHeadRenderers; // 0x20
	public int resHash; // 0x28
	public bool isTailor; // 0x2C
	public bool isSoloEffectTrigger; // 0x2D
	public uint ShowTime; // 0x30
	public uint multiEffectTrigerType; // 0x34
	public uint ClothID; // 0x38
	public bool extraEffect; // 0x3C
	public bool ControlBySkeleton; // 0x3D
	public bool ControlByMultiStateSkeleton; // 0x3E
	public bool ProcessedMultiStateBoneNameRef; // 0x3F
	public List<GameObject> BoneObjects; // 0x40
	public bool VFXMandatoryDisplay; // 0x48
	public uint EffectsTriggerID; // 0x4C
	public bool IsTweenProperty; // 0x50
	public bool isFaceMask; // 0x51
	public List<GameObject> faceMaskHiddenGos; // 0x58

	// Methods

	// RVA: 0x1B3D1F8 Offset: 0x1B3D1F8 VA: 0x1B3D1F8
	public void .ctor() { }
}
