// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class PathAttachment : VertexAttachment // TypeDefIndex: 41888
{

	// Fields
	internal float[] lengths; // 0x40
	internal bool closed; // 0x48
	internal bool constantSpeed; // 0x49

	// Properties
	public float[] Lengths { get; set; }
	public bool Closed { get; set; }
	public bool ConstantSpeed { get; set; }

	// Methods

	// RVA: 0x1416260 Offset: 0x1416260 VA: 0x1416260
	public float[] get_Lengths() { }

	// RVA: 0x1416268 Offset: 0x1416268 VA: 0x1416268
	public void set_Lengths(float[] value) { }

	// RVA: 0x1416270 Offset: 0x1416270 VA: 0x1416270
	public bool get_Closed() { }

	// RVA: 0x1416278 Offset: 0x1416278 VA: 0x1416278
	public void set_Closed(bool value) { }

	// RVA: 0x1416280 Offset: 0x1416280 VA: 0x1416280
	public bool get_ConstantSpeed() { }

	// RVA: 0x1416288 Offset: 0x1416288 VA: 0x1416288
	public void set_ConstantSpeed(bool value) { }

	// RVA: 0x14151B4 Offset: 0x14151B4 VA: 0x14151B4
	public void .ctor(string name) { }

	// RVA: 0x1416290 Offset: 0x1416290 VA: 0x1416290 Slot: 4
	public override Attachment Copy() { }
}
