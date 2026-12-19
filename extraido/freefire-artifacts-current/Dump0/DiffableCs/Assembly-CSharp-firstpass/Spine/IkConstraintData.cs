// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class IkConstraintData : ConstraintData // TypeDefIndex: 41902
{

	// Fields
	internal ExposedList<BoneData> bones; // 0x20
	internal BoneData target; // 0x28
	internal int bendDirection; // 0x30
	internal bool compress; // 0x34
	internal bool stretch; // 0x35
	internal bool uniform; // 0x36
	internal float mix; // 0x38
	internal float softness; // 0x3C

	// Properties
	public ExposedList<BoneData> Bones { get; }
	public BoneData Target { get; set; }
	public float Mix { get; set; }
	public float Softness { get; set; }
	public int BendDirection { get; set; }
	public bool Compress { get; set; }
	public bool Stretch { get; set; }
	public bool Uniform { get; set; }

	// Methods

	// RVA: 0x141AD88 Offset: 0x141AD88 VA: 0x141AD88
	public void .ctor(string name) { }

	// RVA: 0x141AE30 Offset: 0x141AE30 VA: 0x141AE30
	public ExposedList<BoneData> get_Bones() { }

	// RVA: 0x141AE38 Offset: 0x141AE38 VA: 0x141AE38
	public BoneData get_Target() { }

	// RVA: 0x141AE40 Offset: 0x141AE40 VA: 0x141AE40
	public void set_Target(BoneData value) { }

	// RVA: 0x141AE48 Offset: 0x141AE48 VA: 0x141AE48
	public float get_Mix() { }

	// RVA: 0x141AE50 Offset: 0x141AE50 VA: 0x141AE50
	public void set_Mix(float value) { }

	// RVA: 0x141AE58 Offset: 0x141AE58 VA: 0x141AE58
	public float get_Softness() { }

	// RVA: 0x141AE60 Offset: 0x141AE60 VA: 0x141AE60
	public void set_Softness(float value) { }

	// RVA: 0x141AE68 Offset: 0x141AE68 VA: 0x141AE68
	public int get_BendDirection() { }

	// RVA: 0x141AE70 Offset: 0x141AE70 VA: 0x141AE70
	public void set_BendDirection(int value) { }

	// RVA: 0x141AE78 Offset: 0x141AE78 VA: 0x141AE78
	public bool get_Compress() { }

	// RVA: 0x141AE80 Offset: 0x141AE80 VA: 0x141AE80
	public void set_Compress(bool value) { }

	// RVA: 0x141AE88 Offset: 0x141AE88 VA: 0x141AE88
	public bool get_Stretch() { }

	// RVA: 0x141AE90 Offset: 0x141AE90 VA: 0x141AE90
	public void set_Stretch(bool value) { }

	// RVA: 0x141AE98 Offset: 0x141AE98 VA: 0x141AE98
	public bool get_Uniform() { }

	// RVA: 0x141AEA0 Offset: 0x141AEA0 VA: 0x141AEA0
	public void set_Uniform(bool value) { }
}
