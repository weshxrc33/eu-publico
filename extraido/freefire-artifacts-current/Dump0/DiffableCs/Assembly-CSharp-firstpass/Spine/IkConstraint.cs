// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class IkConstraint : IUpdatable // TypeDefIndex: 41901
{

	// Fields
	internal IkConstraintData data; // 0x10
	internal ExposedList<Bone> bones; // 0x18
	internal Bone target; // 0x20
	internal int bendDirection; // 0x28
	internal bool compress; // 0x2C
	internal bool stretch; // 0x2D
	internal float mix; // 0x30
	internal float softness; // 0x34
	internal bool active; // 0x38

	// Properties
	public ExposedList<Bone> Bones { get; }
	public Bone Target { get; set; }
	public float Mix { get; set; }
	public float Softness { get; set; }
	public int BendDirection { get; set; }
	public bool Compress { get; set; }
	public bool Stretch { get; set; }
	public bool Active { get; }
	public IkConstraintData Data { get; }

	// Methods

	// RVA: 0x1419728 Offset: 0x1419728 VA: 0x1419728
	public void .ctor(IkConstraintData data, Skeleton skeleton) { }

	// RVA: 0x1419B80 Offset: 0x1419B80 VA: 0x1419B80
	public void .ctor(IkConstraint constraint, Skeleton skeleton) { }

	// RVA: 0x1419F30 Offset: 0x1419F30 VA: 0x1419F30 Slot: 4
	public void Update() { }

	// RVA: 0x141ACF4 Offset: 0x141ACF4 VA: 0x141ACF4
	public ExposedList<Bone> get_Bones() { }

	// RVA: 0x141ACFC Offset: 0x141ACFC VA: 0x141ACFC
	public Bone get_Target() { }

	// RVA: 0x141AD04 Offset: 0x141AD04 VA: 0x141AD04
	public void set_Target(Bone value) { }

	// RVA: 0x141AD0C Offset: 0x141AD0C VA: 0x141AD0C
	public float get_Mix() { }

	// RVA: 0x141AD14 Offset: 0x141AD14 VA: 0x141AD14
	public void set_Mix(float value) { }

	// RVA: 0x141AD1C Offset: 0x141AD1C VA: 0x141AD1C
	public float get_Softness() { }

	// RVA: 0x141AD24 Offset: 0x141AD24 VA: 0x141AD24
	public void set_Softness(float value) { }

	// RVA: 0x141AD2C Offset: 0x141AD2C VA: 0x141AD2C
	public int get_BendDirection() { }

	// RVA: 0x141AD34 Offset: 0x141AD34 VA: 0x141AD34
	public void set_BendDirection(int value) { }

	// RVA: 0x141AD3C Offset: 0x141AD3C VA: 0x141AD3C
	public bool get_Compress() { }

	// RVA: 0x141AD44 Offset: 0x141AD44 VA: 0x141AD44
	public void set_Compress(bool value) { }

	// RVA: 0x141AD4C Offset: 0x141AD4C VA: 0x141AD4C
	public bool get_Stretch() { }

	// RVA: 0x141AD54 Offset: 0x141AD54 VA: 0x141AD54
	public void set_Stretch(bool value) { }

	// RVA: 0x141AD5C Offset: 0x141AD5C VA: 0x141AD5C Slot: 5
	public bool get_Active() { }

	// RVA: 0x141AD64 Offset: 0x141AD64 VA: 0x141AD64
	public IkConstraintData get_Data() { }

	// RVA: 0x141AD6C Offset: 0x141AD6C VA: 0x141AD6C Slot: 3
	public override string ToString() { }

	// RVA: 0x1419FEC Offset: 0x1419FEC VA: 0x1419FEC
	public static void Apply(Bone bone, float targetX, float targetY, bool compress, bool stretch, bool uniform, float alpha) { }

	// RVA: 0x141A378 Offset: 0x141A378 VA: 0x141A378
	public static void Apply(Bone parent, Bone child, float targetX, float targetY, int bendDir, bool stretch, float softness, float alpha) { }
}
