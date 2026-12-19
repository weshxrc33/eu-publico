// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class PointAttachment : Attachment // TypeDefIndex: 41889
{

	// Fields
	internal float x; // 0x18
	internal float y; // 0x1C
	internal float rotation; // 0x20

	// Properties
	public float X { get; set; }
	public float Y { get; set; }
	public float Rotation { get; set; }

	// Methods

	// RVA: 0x14163B0 Offset: 0x14163B0 VA: 0x14163B0
	public float get_X() { }

	// RVA: 0x14163B8 Offset: 0x14163B8 VA: 0x14163B8
	public void set_X(float value) { }

	// RVA: 0x14163C0 Offset: 0x14163C0 VA: 0x14163C0
	public float get_Y() { }

	// RVA: 0x14163C8 Offset: 0x14163C8 VA: 0x14163C8
	public void set_Y(float value) { }

	// RVA: 0x14163D0 Offset: 0x14163D0 VA: 0x14163D0
	public float get_Rotation() { }

	// RVA: 0x14163D8 Offset: 0x14163D8 VA: 0x14163D8
	public void set_Rotation(float value) { }

	// RVA: 0x14152A4 Offset: 0x14152A4 VA: 0x14152A4
	public void .ctor(string name) { }

	// RVA: 0x14163E0 Offset: 0x14163E0 VA: 0x14163E0
	public void ComputeWorldPosition(Bone bone, out float ox, out float oy) { }

	// RVA: 0x141646C Offset: 0x141646C VA: 0x141646C
	public float ComputeWorldRotation(Bone bone) { }

	// RVA: 0x14167B0 Offset: 0x14167B0 VA: 0x14167B0 Slot: 4
	public override Attachment Copy() { }
}
