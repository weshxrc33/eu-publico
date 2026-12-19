// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class PathConstraintData : ConstraintData // TypeDefIndex: 41907
{

	// Fields
	internal ExposedList<BoneData> bones; // 0x20
	internal SlotData target; // 0x28
	internal PositionMode positionMode; // 0x30
	internal SpacingMode spacingMode; // 0x34
	internal RotateMode rotateMode; // 0x38
	internal float offsetRotation; // 0x3C
	internal float position; // 0x40
	internal float spacing; // 0x44
	internal float rotateMix; // 0x48
	internal float translateMix; // 0x4C

	// Properties
	public ExposedList<BoneData> Bones { get; }
	public SlotData Target { get; set; }
	public PositionMode PositionMode { get; set; }
	public SpacingMode SpacingMode { get; set; }
	public RotateMode RotateMode { get; set; }
	public float OffsetRotation { get; set; }
	public float Position { get; set; }
	public float Spacing { get; set; }
	public float RotateMix { get; set; }
	public float TranslateMix { get; set; }

	// Methods

	// RVA: 0x141DC48 Offset: 0x141DC48 VA: 0x141DC48
	public void .ctor(string name) { }

	// RVA: 0x141DCE0 Offset: 0x141DCE0 VA: 0x141DCE0
	public ExposedList<BoneData> get_Bones() { }

	// RVA: 0x141DCE8 Offset: 0x141DCE8 VA: 0x141DCE8
	public SlotData get_Target() { }

	// RVA: 0x141DCF0 Offset: 0x141DCF0 VA: 0x141DCF0
	public void set_Target(SlotData value) { }

	// RVA: 0x141DCF8 Offset: 0x141DCF8 VA: 0x141DCF8
	public PositionMode get_PositionMode() { }

	// RVA: 0x141DD00 Offset: 0x141DD00 VA: 0x141DD00
	public void set_PositionMode(PositionMode value) { }

	// RVA: 0x141DD08 Offset: 0x141DD08 VA: 0x141DD08
	public SpacingMode get_SpacingMode() { }

	// RVA: 0x141DD10 Offset: 0x141DD10 VA: 0x141DD10
	public void set_SpacingMode(SpacingMode value) { }

	// RVA: 0x141DD18 Offset: 0x141DD18 VA: 0x141DD18
	public RotateMode get_RotateMode() { }

	// RVA: 0x141DD20 Offset: 0x141DD20 VA: 0x141DD20
	public void set_RotateMode(RotateMode value) { }

	// RVA: 0x141DD28 Offset: 0x141DD28 VA: 0x141DD28
	public float get_OffsetRotation() { }

	// RVA: 0x141DD30 Offset: 0x141DD30 VA: 0x141DD30
	public void set_OffsetRotation(float value) { }

	// RVA: 0x141DD38 Offset: 0x141DD38 VA: 0x141DD38
	public float get_Position() { }

	// RVA: 0x141DD40 Offset: 0x141DD40 VA: 0x141DD40
	public void set_Position(float value) { }

	// RVA: 0x141DD48 Offset: 0x141DD48 VA: 0x141DD48
	public float get_Spacing() { }

	// RVA: 0x141DD50 Offset: 0x141DD50 VA: 0x141DD50
	public void set_Spacing(float value) { }

	// RVA: 0x141DD58 Offset: 0x141DD58 VA: 0x141DD58
	public float get_RotateMix() { }

	// RVA: 0x141DD60 Offset: 0x141DD60 VA: 0x141DD60
	public void set_RotateMix(float value) { }

	// RVA: 0x141DD68 Offset: 0x141DD68 VA: 0x141DD68
	public float get_TranslateMix() { }

	// RVA: 0x141DD70 Offset: 0x141DD70 VA: 0x141DD70
	public void set_TranslateMix(float value) { }
}
