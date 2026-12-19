// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCWorkflowEditor : IUGCEditor<CODKNFLIBBP> // TypeDefIndex: 33427
{

	// Methods

	// RVA: 0x5944D7C Offset: 0x5944D7C VA: 0x5944D7C Slot: 4
	public bool LoadProject(byte[] projectDataBytes, OJPNCONCAAP version, EditorEntityData editorEntityData) { }

	// RVA: 0x5944E00 Offset: 0x5944E00 VA: 0x5944E00 Slot: 5
	public bool UnloadProject() { }

	[IDTag(0)]
	// RVA: 0x5944E60 Offset: 0x5944E60 VA: 0x5944E60
	public bool Export(uint gameMode, int templateID, UIModeEditData editData, out byte[] projectDataBytes, out CODKNFLIBBP runtimeData, ref EditorMiscData miscData) { }

	[IDTag(1)]
	// RVA: 0x594701C Offset: 0x594701C VA: 0x594701C Slot: 6
	public bool Export(out byte[] projectDataBytes, out CODKNFLIBBP runtimeData, ref EditorMiscData miscData) { }

	// RVA: 0x5946484 Offset: 0x5946484 VA: 0x5946484
	public bool ExportImpl(out byte[] projectDataBytes, out CODKNFLIBBP runtimeData, ref EditorMiscData miscData) { }

	// RVA: 0x59470AC Offset: 0x59470AC VA: 0x59470AC Slot: 7
	public bool CheckLegality(ref EditorMiscData miscData) { }

	// RVA: 0x5944F8C Offset: 0x5944F8C VA: 0x5944F8C
	public bool ExportInfection(out byte[] projectDataBytes, out CODKNFLIBBP runtimeData, ref EditorMiscData miscData) { }

	// RVA: 0x5945990 Offset: 0x5945990 VA: 0x5945990
	public bool ExportTemplate10(UIModeEditData editData, out byte[] projectDataBytes, out CODKNFLIBBP runtimeData, ref EditorMiscData miscData) { }

	// RVA: 0x5947114 Offset: 0x5947114 VA: 0x5947114
	public void .ctor() { }
}
