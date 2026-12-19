// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class Slot // TypeDefIndex: 41922
{

	// Fields
	internal SlotData data; // 0x10
	internal Bone bone; // 0x18
	internal float r; // 0x20
	internal float g; // 0x24
	internal float b; // 0x28
	internal float a; // 0x2C
	internal float r2; // 0x30
	internal float g2; // 0x34
	internal float b2; // 0x38
	internal bool hasSecondColor; // 0x3C
	internal Attachment attachment; // 0x40
	internal float attachmentTime; // 0x48
	internal ExposedList<float> deform; // 0x50
	internal int attachmentState; // 0x58

	// Properties
	public SlotData Data { get; }
	public Bone Bone { get; }
	public Skeleton Skeleton { get; }
	public float R { get; set; }
	public float G { get; set; }
	public float B { get; set; }
	public float A { get; set; }
	public float R2 { get; set; }
	public float G2 { get; set; }
	public float B2 { get; set; }
	public bool HasSecondColor { get; set; }
	public Attachment Attachment { get; set; }
	public float AttachmentTime { get; set; }
	public ExposedList<float> Deform { get; set; }

	// Methods

	// RVA: 0x14387C4 Offset: 0x14387C4 VA: 0x14387C4
	public void .ctor(SlotData data, Bone bone) { }

	// RVA: 0x14389DC Offset: 0x14389DC VA: 0x14389DC
	public void .ctor(Slot slot, Bone bone) { }

	// RVA: 0x1438BA8 Offset: 0x1438BA8 VA: 0x1438BA8
	public SlotData get_Data() { }

	// RVA: 0x1438BB0 Offset: 0x1438BB0 VA: 0x1438BB0
	public Bone get_Bone() { }

	// RVA: 0x1438BB8 Offset: 0x1438BB8 VA: 0x1438BB8
	public Skeleton get_Skeleton() { }

	// RVA: 0x1438BD4 Offset: 0x1438BD4 VA: 0x1438BD4
	public float get_R() { }

	// RVA: 0x1438BDC Offset: 0x1438BDC VA: 0x1438BDC
	public void set_R(float value) { }

	// RVA: 0x1438BE4 Offset: 0x1438BE4 VA: 0x1438BE4
	public float get_G() { }

	// RVA: 0x1438BEC Offset: 0x1438BEC VA: 0x1438BEC
	public void set_G(float value) { }

	// RVA: 0x1438BF4 Offset: 0x1438BF4 VA: 0x1438BF4
	public float get_B() { }

	// RVA: 0x1438BFC Offset: 0x1438BFC VA: 0x1438BFC
	public void set_B(float value) { }

	// RVA: 0x1438C04 Offset: 0x1438C04 VA: 0x1438C04
	public float get_A() { }

	// RVA: 0x1438C0C Offset: 0x1438C0C VA: 0x1438C0C
	public void set_A(float value) { }

	// RVA: 0x1438C14 Offset: 0x1438C14 VA: 0x1438C14
	public void ClampColor() { }

	// RVA: 0x1438CDC Offset: 0x1438CDC VA: 0x1438CDC
	public float get_R2() { }

	// RVA: 0x1438CE4 Offset: 0x1438CE4 VA: 0x1438CE4
	public void set_R2(float value) { }

	// RVA: 0x1438CEC Offset: 0x1438CEC VA: 0x1438CEC
	public float get_G2() { }

	// RVA: 0x1438CF4 Offset: 0x1438CF4 VA: 0x1438CF4
	public void set_G2(float value) { }

	// RVA: 0x1438CFC Offset: 0x1438CFC VA: 0x1438CFC
	public float get_B2() { }

	// RVA: 0x1438D04 Offset: 0x1438D04 VA: 0x1438D04
	public void set_B2(float value) { }

	// RVA: 0x1438D0C Offset: 0x1438D0C VA: 0x1438D0C
	public bool get_HasSecondColor() { }

	// RVA: 0x1438D28 Offset: 0x1438D28 VA: 0x1438D28
	public void set_HasSecondColor(bool value) { }

	// RVA: 0x1438D44 Offset: 0x1438D44 VA: 0x1438D44
	public void ClampSecondColor() { }

	// RVA: 0x1438DF4 Offset: 0x1438DF4 VA: 0x1438DF4
	public Attachment get_Attachment() { }

	// RVA: 0x1438600 Offset: 0x1438600 VA: 0x1438600
	public void set_Attachment(Attachment value) { }

	// RVA: 0x1438DFC Offset: 0x1438DFC VA: 0x1438DFC
	public float get_AttachmentTime() { }

	// RVA: 0x1438E2C Offset: 0x1438E2C VA: 0x1438E2C
	public void set_AttachmentTime(float value) { }

	// RVA: 0x1438E5C Offset: 0x1438E5C VA: 0x1438E5C
	public ExposedList<float> get_Deform() { }

	// RVA: 0x1438E64 Offset: 0x1438E64 VA: 0x1438E64
	public void set_Deform(ExposedList<float> value) { }

	// RVA: 0x1438930 Offset: 0x1438930 VA: 0x1438930
	public void SetToSetupPose() { }

	// RVA: 0x1438EDC Offset: 0x1438EDC VA: 0x1438EDC Slot: 3
	public override string ToString() { }
}
