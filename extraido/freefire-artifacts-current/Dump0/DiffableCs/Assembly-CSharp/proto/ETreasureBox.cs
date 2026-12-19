// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ETreasureBox // TypeDefIndex: 6534
{

	// Methods

	// RVA: 0x3985AA4 Offset: 0x3985AA4 VA: 0x3985AA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BoxType // TypeDefIndex: 6533
{

	// Fields
	public int value__; // 0x0
	public const ETreasureBox.BoxType BoxType_NONE = 0;
	public const ETreasureBox.BoxType BoxType_STORE = 1;
	public const ETreasureBox.BoxType BoxType_LOADOUT = 2;
	public const ETreasureBox.BoxType BoxType_CRATE = 3;
	public const ETreasureBox.BoxType BoxType_AUTOOPEN = 4;
}
