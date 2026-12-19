// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class UmaTPose : ScriptableObject // TypeDefIndex: 1167
{

	// Fields
	public SkeletonBone[] boneInfo; // 0x18
	public HumanBone[] humanInfo; // 0x20
	public float armStretch; // 0x28
	public float feetSpacing; // 0x2C
	public float legStretch; // 0x30
	public float lowerArmTwist; // 0x34
	public float lowerLegTwist; // 0x38
	public float upperArmTwist; // 0x3C
	public float upperLegTwist; // 0x40
	public bool extendedInfo; // 0x44
	public byte[] serializedChunk; // 0x48

	// Methods

	// RVA: 0x1ABA534 Offset: 0x1ABA534 VA: 0x1ABA534
	public void DeSerialize() { }

	// RVA: 0x1ACE964 Offset: 0x1ACE964 VA: 0x1ACE964
	private SkeletonBone DeSerializeSkeletonBone(BinaryReader br) { }

	// RVA: 0x1ACEC38 Offset: 0x1ACEC38 VA: 0x1ACEC38
	private Quaternion DeSerializeQuaternion(BinaryReader br) { }

	// RVA: 0x1ACEAE4 Offset: 0x1ACEAE4 VA: 0x1ACEAE4
	private HumanBone DeSerializeHumanBone(BinaryReader br) { }

	// RVA: 0x1ACECF8 Offset: 0x1ACECF8 VA: 0x1ACECF8
	private HumanLimit DeSerializeHumanLimit(BinaryReader br) { }

	// RVA: 0x1ACEBA4 Offset: 0x1ACEBA4 VA: 0x1ACEBA4
	private Vector3 DeserializeVector3(BinaryReader br) { }

	// RVA: 0x1ACEEF8 Offset: 0x1ACEEF8 VA: 0x1ACEEF8
	public void .ctor() { }
}
