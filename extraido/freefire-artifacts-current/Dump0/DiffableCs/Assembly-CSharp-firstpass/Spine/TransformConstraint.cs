// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class TransformConstraint : IUpdatable // TypeDefIndex: 41924
{

	// Fields
	internal TransformConstraintData data; // 0x10
	internal ExposedList<Bone> bones; // 0x18
	internal Bone target; // 0x20
	internal float rotateMix; // 0x28
	internal float translateMix; // 0x2C
	internal float scaleMix; // 0x30
	internal float shearMix; // 0x34
	internal bool active; // 0x38

	// Properties
	public ExposedList<Bone> Bones { get; }
	public Bone Target { get; set; }
	public float RotateMix { get; set; }
	public float TranslateMix { get; set; }
	public float ScaleMix { get; set; }
	public float ShearMix { get; set; }
	public bool Active { get; }
	public TransformConstraintData Data { get; }

	// Methods

	// RVA: 0x1438FB8 Offset: 0x1438FB8 VA: 0x1438FB8
	public void .ctor(TransformConstraintData data, Skeleton skeleton) { }

	// RVA: 0x1439278 Offset: 0x1439278 VA: 0x1439278
	public void .ctor(TransformConstraint constraint, Skeleton skeleton) { }

	// RVA: 0x1439598 Offset: 0x1439598 VA: 0x1439598 Slot: 4
	public void Update() { }

	// RVA: 0x1439EC8 Offset: 0x1439EC8 VA: 0x1439EC8
	private void ApplyAbsoluteWorld() { }

	// RVA: 0x1439A6C Offset: 0x1439A6C VA: 0x1439A6C
	private void ApplyRelativeWorld() { }

	// RVA: 0x14397B4 Offset: 0x14397B4 VA: 0x14397B4
	private void ApplyAbsoluteLocal() { }

	// RVA: 0x14395D4 Offset: 0x14395D4 VA: 0x14395D4
	private void ApplyRelativeLocal() { }

	// RVA: 0x143A464 Offset: 0x143A464 VA: 0x143A464
	public ExposedList<Bone> get_Bones() { }

	// RVA: 0x143A46C Offset: 0x143A46C VA: 0x143A46C
	public Bone get_Target() { }

	// RVA: 0x143A474 Offset: 0x143A474 VA: 0x143A474
	public void set_Target(Bone value) { }

	// RVA: 0x143A47C Offset: 0x143A47C VA: 0x143A47C
	public float get_RotateMix() { }

	// RVA: 0x143A484 Offset: 0x143A484 VA: 0x143A484
	public void set_RotateMix(float value) { }

	// RVA: 0x143A48C Offset: 0x143A48C VA: 0x143A48C
	public float get_TranslateMix() { }

	// RVA: 0x143A494 Offset: 0x143A494 VA: 0x143A494
	public void set_TranslateMix(float value) { }

	// RVA: 0x143A49C Offset: 0x143A49C VA: 0x143A49C
	public float get_ScaleMix() { }

	// RVA: 0x143A4A4 Offset: 0x143A4A4 VA: 0x143A4A4
	public void set_ScaleMix(float value) { }

	// RVA: 0x143A4AC Offset: 0x143A4AC VA: 0x143A4AC
	public float get_ShearMix() { }

	// RVA: 0x143A4B4 Offset: 0x143A4B4 VA: 0x143A4B4
	public void set_ShearMix(float value) { }

	// RVA: 0x143A4BC Offset: 0x143A4BC VA: 0x143A4BC Slot: 5
	public bool get_Active() { }

	// RVA: 0x143A4C4 Offset: 0x143A4C4 VA: 0x143A4C4
	public TransformConstraintData get_Data() { }

	// RVA: 0x143A4CC Offset: 0x143A4CC VA: 0x143A4CC Slot: 3
	public override string ToString() { }
}
