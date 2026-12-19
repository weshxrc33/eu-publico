// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GMapThrowerStateChangeEvent : GEvent // TypeDefIndex: 17391
{

	// Fields
	public ulong UniqueID; // 0x10
	public uint ItemId; // 0x18
	public uint LevelObjectId; // 0x1C
	public DJPPHMNBDGN LevelObjectType; // 0x20
	public Vector3 Position; // 0x24
	public bool IsShow; // 0x30

	// Methods

	// RVA: 0x2233B6C Offset: 0x2233B6C VA: 0x2233B6C
	public void .ctor(ulong uniqueID, uint itemId, uint levelObjectId, DJPPHMNBDGN levelObjectType, Vector3 position) { }

	// RVA: 0x2233BE8 Offset: 0x2233BE8 VA: 0x2233BE8
	public void .ctor(ulong uniqueID) { }
}
