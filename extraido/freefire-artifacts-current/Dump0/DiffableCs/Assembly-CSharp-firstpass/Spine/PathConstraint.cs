// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class PathConstraint : IUpdatable // TypeDefIndex: 41906
{

	// Fields
	private const int NONE = -1;
	private const int BEFORE = -2;
	private const int AFTER = -3;
	private const float Epsilon = 0.00001;
	internal PathConstraintData data; // 0x10
	internal ExposedList<Bone> bones; // 0x18
	internal Slot target; // 0x20
	internal float position; // 0x28
	internal float spacing; // 0x2C
	internal float rotateMix; // 0x30
	internal float translateMix; // 0x34
	internal bool active; // 0x38
	internal ExposedList<float> spaces; // 0x40
	internal ExposedList<float> positions; // 0x48
	internal ExposedList<float> world; // 0x50
	internal ExposedList<float> curves; // 0x58
	internal ExposedList<float> lengths; // 0x60
	internal float[] segments; // 0x68

	// Properties
	public float Position { get; set; }
	public float Spacing { get; set; }
	public float RotateMix { get; set; }
	public float TranslateMix { get; set; }
	public ExposedList<Bone> Bones { get; }
	public Slot Target { get; set; }
	public bool Active { get; }
	public PathConstraintData Data { get; }

	// Methods

	// RVA: 0x141AFE0 Offset: 0x141AFE0 VA: 0x141AFE0
	public void .ctor(PathConstraintData data, Skeleton skeleton) { }

	// RVA: 0x141B4B0 Offset: 0x141B4B0 VA: 0x141B4B0
	public void .ctor(PathConstraint constraint, Skeleton skeleton) { }

	// RVA: 0x141B8DC Offset: 0x141B8DC VA: 0x141B8DC Slot: 4
	public void Update() { }

	// RVA: 0x141C530 Offset: 0x141C530 VA: 0x141C530
	private float[] ComputeWorldPositions(PathAttachment path, int spacesCount, bool tangents, bool percentPosition, bool percentSpacing) { }

	// RVA: 0x141D4E0 Offset: 0x141D4E0 VA: 0x141D4E0
	private static void AddBeforePosition(float p, float[] temp, int i, float[] output, int o) { }

	// RVA: 0x141D734 Offset: 0x141D734 VA: 0x141D734
	private static void AddAfterPosition(float p, float[] temp, int i, float[] output, int o) { }

	// RVA: 0x141D988 Offset: 0x141D988 VA: 0x141D988
	private static void AddCurvePosition(float p, float x1, float y1, float cx1, float cy1, float cx2, float cy2, float x2, float y2, float[] output, int o, bool tangents) { }

	// RVA: 0x141DBE0 Offset: 0x141DBE0 VA: 0x141DBE0
	public float get_Position() { }

	// RVA: 0x141DBE8 Offset: 0x141DBE8 VA: 0x141DBE8
	public void set_Position(float value) { }

	// RVA: 0x141DBF0 Offset: 0x141DBF0 VA: 0x141DBF0
	public float get_Spacing() { }

	// RVA: 0x141DBF8 Offset: 0x141DBF8 VA: 0x141DBF8
	public void set_Spacing(float value) { }

	// RVA: 0x141DC00 Offset: 0x141DC00 VA: 0x141DC00
	public float get_RotateMix() { }

	// RVA: 0x141DC08 Offset: 0x141DC08 VA: 0x141DC08
	public void set_RotateMix(float value) { }

	// RVA: 0x141DC10 Offset: 0x141DC10 VA: 0x141DC10
	public float get_TranslateMix() { }

	// RVA: 0x141DC18 Offset: 0x141DC18 VA: 0x141DC18
	public void set_TranslateMix(float value) { }

	// RVA: 0x141DC20 Offset: 0x141DC20 VA: 0x141DC20
	public ExposedList<Bone> get_Bones() { }

	// RVA: 0x141DC28 Offset: 0x141DC28 VA: 0x141DC28
	public Slot get_Target() { }

	// RVA: 0x141DC30 Offset: 0x141DC30 VA: 0x141DC30
	public void set_Target(Slot value) { }

	// RVA: 0x141DC38 Offset: 0x141DC38 VA: 0x141DC38 Slot: 5
	public bool get_Active() { }

	// RVA: 0x141DC40 Offset: 0x141DC40 VA: 0x141DC40
	public PathConstraintData get_Data() { }
}
