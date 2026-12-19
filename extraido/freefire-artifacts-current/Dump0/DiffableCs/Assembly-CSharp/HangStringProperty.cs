// Dll : Assembly-CSharp.dll
// Namespace: 
public class HangStringProperty : ScriptableObject // TypeDefIndex: 597
{

	// Fields
	[Range(0, 4)]
	public int CalcPriorityId; // 0x18
	public string StringFirstBonTrans; // 0x20
	[Range(0, 1000)]
	public float Hardness; // 0x28
	public AnimationCurve HardnessCurve; // 0x30
	[Range(0, 1)]
	public float AirResistance; // 0x38
	public AnimationCurve AirResistanceCurve; // 0x40
	public float StringRad; // 0x48
	public AnimationCurve StringRadCurve; // 0x50
	public float StringGravity; // 0x58
	public List<float> NodeGravity; // 0x60
	public List<string> ExcludeTrans; // 0x68
	public HangString.FREEZE_AXIS FreezeAxis; // 0x70
	public float FarClipCalcDist; // 0x74
	[Tooltip("Collision settings ... Drag and drop the collision-set game object")]
	public List<HangColliderSphereProperty> HangCollider_SphereList; // 0x78
	public List<HangColliderCapsuleProperty> HangCollider_CapsuleList; // 0x80
	public List<HangColliderPlaneProperty> HangCollider_PlaneList; // 0x88
	public bool DBG_AngleLimitDisp; // 0x90
	public List<ANGLELIMIT_PROPERTY> AngleLimit; // 0x98
	public float FirstBoneRotZOffset; // 0xA0
	public List<float> NodeWindForcePercentage; // 0xA8
	public HangString.StringType StringSetting; // 0xB0

	// Methods

	// RVA: 0x54E5F28 Offset: 0x54E5F28 VA: 0x54E5F28
	public void .ctor() { }
}
