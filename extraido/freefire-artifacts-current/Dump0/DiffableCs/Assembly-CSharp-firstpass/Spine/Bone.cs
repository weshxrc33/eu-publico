// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class Bone : IUpdatable // TypeDefIndex: 41893
{

	// Fields
	public static bool yDown; // 0x0
	internal BoneData data; // 0x10
	internal Skeleton skeleton; // 0x18
	internal Bone parent; // 0x20
	internal ExposedList<Bone> children; // 0x28
	internal float x; // 0x30
	internal float y; // 0x34
	internal float rotation; // 0x38
	internal float scaleX; // 0x3C
	internal float scaleY; // 0x40
	internal float shearX; // 0x44
	internal float shearY; // 0x48
	internal float ax; // 0x4C
	internal float ay; // 0x50
	internal float arotation; // 0x54
	internal float ascaleX; // 0x58
	internal float ascaleY; // 0x5C
	internal float ashearX; // 0x60
	internal float ashearY; // 0x64
	internal bool appliedValid; // 0x68
	internal float a; // 0x6C
	internal float b; // 0x70
	internal float worldX; // 0x74
	internal float c; // 0x78
	internal float d; // 0x7C
	internal float worldY; // 0x80
	internal bool sorted; // 0x84
	internal bool active; // 0x85

	// Properties
	public BoneData Data { get; }
	public Skeleton Skeleton { get; }
	public Bone Parent { get; }
	public ExposedList<Bone> Children { get; }
	public bool Active { get; }
	public float X { get; set; }
	public float Y { get; set; }
	public float Rotation { get; set; }
	public float ScaleX { get; set; }
	public float ScaleY { get; set; }
	public float ShearX { get; set; }
	public float ShearY { get; set; }
	public float AppliedRotation { get; set; }
	public float AX { get; set; }
	public float AY { get; set; }
	public float AScaleX { get; set; }
	public float AScaleY { get; set; }
	public float AShearX { get; set; }
	public float AShearY { get; set; }
	public float A { get; }
	public float B { get; }
	public float C { get; }
	public float D { get; }
	public float WorldX { get; }
	public float WorldY { get; }
	public float WorldRotationX { get; }
	public float WorldRotationY { get; }
	public float WorldScaleX { get; }
	public float WorldScaleY { get; }

	// Methods

	// RVA: 0x1417538 Offset: 0x1417538 VA: 0x1417538
	public BoneData get_Data() { }

	// RVA: 0x1417540 Offset: 0x1417540 VA: 0x1417540
	public Skeleton get_Skeleton() { }

	// RVA: 0x1417548 Offset: 0x1417548 VA: 0x1417548
	public Bone get_Parent() { }

	// RVA: 0x1417550 Offset: 0x1417550 VA: 0x1417550
	public ExposedList<Bone> get_Children() { }

	// RVA: 0x1417558 Offset: 0x1417558 VA: 0x1417558 Slot: 5
	public bool get_Active() { }

	// RVA: 0x1417560 Offset: 0x1417560 VA: 0x1417560
	public float get_X() { }

	// RVA: 0x1417568 Offset: 0x1417568 VA: 0x1417568
	public void set_X(float value) { }

	// RVA: 0x1417570 Offset: 0x1417570 VA: 0x1417570
	public float get_Y() { }

	// RVA: 0x1417578 Offset: 0x1417578 VA: 0x1417578
	public void set_Y(float value) { }

	// RVA: 0x1417580 Offset: 0x1417580 VA: 0x1417580
	public float get_Rotation() { }

	// RVA: 0x1417588 Offset: 0x1417588 VA: 0x1417588
	public void set_Rotation(float value) { }

	// RVA: 0x1417590 Offset: 0x1417590 VA: 0x1417590
	public float get_ScaleX() { }

	// RVA: 0x1417598 Offset: 0x1417598 VA: 0x1417598
	public void set_ScaleX(float value) { }

	// RVA: 0x14175A0 Offset: 0x14175A0 VA: 0x14175A0
	public float get_ScaleY() { }

	// RVA: 0x14175A8 Offset: 0x14175A8 VA: 0x14175A8
	public void set_ScaleY(float value) { }

	// RVA: 0x14175B0 Offset: 0x14175B0 VA: 0x14175B0
	public float get_ShearX() { }

	// RVA: 0x14175B8 Offset: 0x14175B8 VA: 0x14175B8
	public void set_ShearX(float value) { }

	// RVA: 0x14175C0 Offset: 0x14175C0 VA: 0x14175C0
	public float get_ShearY() { }

	// RVA: 0x14175C8 Offset: 0x14175C8 VA: 0x14175C8
	public void set_ShearY(float value) { }

	// RVA: 0x14175D0 Offset: 0x14175D0 VA: 0x14175D0
	public float get_AppliedRotation() { }

	// RVA: 0x14175D8 Offset: 0x14175D8 VA: 0x14175D8
	public void set_AppliedRotation(float value) { }

	// RVA: 0x14175E0 Offset: 0x14175E0 VA: 0x14175E0
	public float get_AX() { }

	// RVA: 0x14175E8 Offset: 0x14175E8 VA: 0x14175E8
	public void set_AX(float value) { }

	// RVA: 0x14175F0 Offset: 0x14175F0 VA: 0x14175F0
	public float get_AY() { }

	// RVA: 0x14175F8 Offset: 0x14175F8 VA: 0x14175F8
	public void set_AY(float value) { }

	// RVA: 0x1417600 Offset: 0x1417600 VA: 0x1417600
	public float get_AScaleX() { }

	// RVA: 0x1417608 Offset: 0x1417608 VA: 0x1417608
	public void set_AScaleX(float value) { }

	// RVA: 0x1417610 Offset: 0x1417610 VA: 0x1417610
	public float get_AScaleY() { }

	// RVA: 0x1417618 Offset: 0x1417618 VA: 0x1417618
	public void set_AScaleY(float value) { }

	// RVA: 0x1417620 Offset: 0x1417620 VA: 0x1417620
	public float get_AShearX() { }

	// RVA: 0x1417628 Offset: 0x1417628 VA: 0x1417628
	public void set_AShearX(float value) { }

	// RVA: 0x1417630 Offset: 0x1417630 VA: 0x1417630
	public float get_AShearY() { }

	// RVA: 0x1417638 Offset: 0x1417638 VA: 0x1417638
	public void set_AShearY(float value) { }

	// RVA: 0x1417640 Offset: 0x1417640 VA: 0x1417640
	public float get_A() { }

	// RVA: 0x1417648 Offset: 0x1417648 VA: 0x1417648
	public float get_B() { }

	// RVA: 0x1417650 Offset: 0x1417650 VA: 0x1417650
	public float get_C() { }

	// RVA: 0x1417658 Offset: 0x1417658 VA: 0x1417658
	public float get_D() { }

	// RVA: 0x1417660 Offset: 0x1417660 VA: 0x1417660
	public float get_WorldX() { }

	// RVA: 0x1417668 Offset: 0x1417668 VA: 0x1417668
	public float get_WorldY() { }

	// RVA: 0x1417670 Offset: 0x1417670 VA: 0x1417670
	public float get_WorldRotationX() { }

	// RVA: 0x141776C Offset: 0x141776C VA: 0x141776C
	public float get_WorldRotationY() { }

	// RVA: 0x1417868 Offset: 0x1417868 VA: 0x1417868
	public float get_WorldScaleX() { }

	// RVA: 0x14178E4 Offset: 0x14178E4 VA: 0x14178E4
	public float get_WorldScaleY() { }

	// RVA: 0x1417960 Offset: 0x1417960 VA: 0x1417960
	public void .ctor(BoneData data, Skeleton skeleton, Bone parent) { }

	// RVA: 0x1417B28 Offset: 0x1417B28 VA: 0x1417B28 Slot: 4
	public void Update() { }

	// RVA: 0x1418BD8 Offset: 0x1418BD8 VA: 0x1418BD8
	public void UpdateWorldTransform() { }

	// RVA: 0x1417B3C Offset: 0x1417B3C VA: 0x1417B3C
	public void UpdateWorldTransform(float x, float y, float rotation, float scaleX, float scaleY, float shearX, float shearY) { }

	// RVA: 0x1417AF8 Offset: 0x1417AF8 VA: 0x1417AF8
	public void SetToSetupPose() { }

	// RVA: 0x1418D24 Offset: 0x1418D24 VA: 0x1418D24
	internal void UpdateAppliedTransform() { }

	// RVA: 0x14191E8 Offset: 0x14191E8 VA: 0x14191E8
	public void WorldToLocal(float worldX, float worldY, out float localX, out float localY) { }

	// RVA: 0x1416430 Offset: 0x1416430 VA: 0x1416430
	public void LocalToWorld(float localX, float localY, out float worldX, out float worldY) { }

	// RVA: 0x1419244 Offset: 0x1419244 VA: 0x1419244 Slot: 3
	public override string ToString() { }
}
