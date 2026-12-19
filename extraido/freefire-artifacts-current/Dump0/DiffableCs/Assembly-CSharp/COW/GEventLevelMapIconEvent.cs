// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class GEventLevelMapIconEvent : GEvent // TypeDefIndex: 21420
{

	// Fields
	public uint ObjectId; // 0x10
	public Vector3 Pos; // 0x14
	public bool ShowOrHide; // 0x20
	public HMGPJFPFGNN OwnerID; // 0x28
	public DJPPHMNBDGN ObjectType; // 0x40
	public string MinimapIcon; // 0x48
	public static GEventLevelMapIconEvent LevelMapIconEvent; // 0x0

	// Methods

	[IDTag(1)]
	// RVA: 0x357CB70 Offset: 0x357CB70 VA: 0x357CB70
	public GEvent Reset(uint objectId, bool show, DJPPHMNBDGN eType) { }

	[IDTag(0)]
	// RVA: 0x357CD68 Offset: 0x357CD68 VA: 0x357CD68
	public GEvent Reset(uint objectId, bool show, DJPPHMNBDGN eType, Vector3 pos, HMGPJFPFGNN pId, string icon = "") { }

	// RVA: 0x357CE6C Offset: 0x357CE6C VA: 0x357CE6C
	public void .ctor() { }

	// RVA: 0x357CE74 Offset: 0x357CE74 VA: 0x357CE74
	private static void .cctor() { }
}
