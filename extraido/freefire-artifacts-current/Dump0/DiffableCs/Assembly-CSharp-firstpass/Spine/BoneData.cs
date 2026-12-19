// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class BoneData // TypeDefIndex: 41894
{

	// Fields
	internal int index; // 0x10
	internal string name; // 0x18
	internal BoneData parent; // 0x20
	internal float length; // 0x28
	internal float x; // 0x2C
	internal float y; // 0x30
	internal float rotation; // 0x34
	internal float scaleX; // 0x38
	internal float scaleY; // 0x3C
	internal float shearX; // 0x40
	internal float shearY; // 0x44
	internal TransformMode transformMode; // 0x48
	internal bool skinRequired; // 0x4C

	// Properties
	public int Index { get; }
	public string Name { get; }
	public BoneData Parent { get; }
	public float Length { get; set; }
	public float X { get; set; }
	public float Y { get; set; }
	public float Rotation { get; set; }
	public float ScaleX { get; set; }
	public float ScaleY { get; set; }
	public float ShearX { get; set; }
	public float ShearY { get; set; }
	public TransformMode TransformMode { get; set; }
	public bool SkinRequired { get; set; }

	// Methods

	// RVA: 0x1419260 Offset: 0x1419260 VA: 0x1419260
	public int get_Index() { }

	// RVA: 0x1419268 Offset: 0x1419268 VA: 0x1419268
	public string get_Name() { }

	// RVA: 0x1419270 Offset: 0x1419270 VA: 0x1419270
	public BoneData get_Parent() { }

	// RVA: 0x1419278 Offset: 0x1419278 VA: 0x1419278
	public float get_Length() { }

	// RVA: 0x1419280 Offset: 0x1419280 VA: 0x1419280
	public void set_Length(float value) { }

	// RVA: 0x1419288 Offset: 0x1419288 VA: 0x1419288
	public float get_X() { }

	// RVA: 0x1419290 Offset: 0x1419290 VA: 0x1419290
	public void set_X(float value) { }

	// RVA: 0x1419298 Offset: 0x1419298 VA: 0x1419298
	public float get_Y() { }

	// RVA: 0x14192A0 Offset: 0x14192A0 VA: 0x14192A0
	public void set_Y(float value) { }

	// RVA: 0x14192A8 Offset: 0x14192A8 VA: 0x14192A8
	public float get_Rotation() { }

	// RVA: 0x14192B0 Offset: 0x14192B0 VA: 0x14192B0
	public void set_Rotation(float value) { }

	// RVA: 0x14192B8 Offset: 0x14192B8 VA: 0x14192B8
	public float get_ScaleX() { }

	// RVA: 0x14192C0 Offset: 0x14192C0 VA: 0x14192C0
	public void set_ScaleX(float value) { }

	// RVA: 0x14192C8 Offset: 0x14192C8 VA: 0x14192C8
	public float get_ScaleY() { }

	// RVA: 0x14192D0 Offset: 0x14192D0 VA: 0x14192D0
	public void set_ScaleY(float value) { }

	// RVA: 0x14192D8 Offset: 0x14192D8 VA: 0x14192D8
	public float get_ShearX() { }

	// RVA: 0x14192E0 Offset: 0x14192E0 VA: 0x14192E0
	public void set_ShearX(float value) { }

	// RVA: 0x14192E8 Offset: 0x14192E8 VA: 0x14192E8
	public float get_ShearY() { }

	// RVA: 0x14192F0 Offset: 0x14192F0 VA: 0x14192F0
	public void set_ShearY(float value) { }

	// RVA: 0x14192F8 Offset: 0x14192F8 VA: 0x14192F8
	public TransformMode get_TransformMode() { }

	// RVA: 0x1419300 Offset: 0x1419300 VA: 0x1419300
	public void set_TransformMode(TransformMode value) { }

	// RVA: 0x1419308 Offset: 0x1419308 VA: 0x1419308
	public bool get_SkinRequired() { }

	// RVA: 0x1419310 Offset: 0x1419310 VA: 0x1419310
	public void set_SkinRequired(bool value) { }

	// RVA: 0x1419318 Offset: 0x1419318 VA: 0x1419318
	public void .ctor(int index, string name, BoneData parent) { }

	// RVA: 0x1419438 Offset: 0x1419438 VA: 0x1419438 Slot: 3
	public override string ToString() { }
}
