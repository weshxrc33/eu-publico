// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarLookAtData : CSVBaseData // TypeDefIndex: 8
{

	// Fields
	public uint AvatarID; // 0x10
	public uint[] UIType; // 0x18
	public uint[] EyeUIType; // 0x20
	public float EyeAngleMax; // 0x28
	public float EyeAngleMin; // 0x2C
	public float EyeAngleInMax; // 0x30
	public float EyeAngleInMin; // 0x34
	public float EyeTurnSpeed; // 0x38
	public float EyeInLerpSpeed; // 0x3C
	public float EyeNewFrameAngleWeight; // 0x40

	// Methods

	// RVA: 0x15381FC Offset: 0x15381FC VA: 0x15381FC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x1538208 Offset: 0x1538208 VA: 0x1538208 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x1538484 Offset: 0x1538484 VA: 0x1538484
	public void .ctor() { }
}
