// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public abstract class ConstraintData // TypeDefIndex: 41896
{

	// Fields
	internal readonly string name; // 0x10
	internal int order; // 0x18
	internal bool skinRequired; // 0x1C

	// Properties
	public string Name { get; }
	public int Order { get; set; }
	public bool SkinRequired { get; set; }

	// Methods

	// RVA: 0x1419440 Offset: 0x1419440 VA: 0x1419440
	public void .ctor(string name) { }

	// RVA: 0x14194D4 Offset: 0x14194D4 VA: 0x14194D4
	public string get_Name() { }

	// RVA: 0x14194DC Offset: 0x14194DC VA: 0x14194DC
	public int get_Order() { }

	// RVA: 0x14194E4 Offset: 0x14194E4 VA: 0x14194E4
	public void set_Order(int value) { }

	// RVA: 0x14194EC Offset: 0x14194EC VA: 0x14194EC
	public bool get_SkinRequired() { }

	// RVA: 0x14194F4 Offset: 0x14194F4 VA: 0x14194F4
	public void set_SkinRequired(bool value) { }

	// RVA: 0x14194FC Offset: 0x14194FC VA: 0x14194FC Slot: 3
	public override string ToString() { }
}
