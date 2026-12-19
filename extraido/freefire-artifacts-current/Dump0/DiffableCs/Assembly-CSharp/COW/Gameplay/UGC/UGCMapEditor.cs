// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCMapEditor : IUGCEditor<IHGAMHKEIJB> // TypeDefIndex: 33417
{

	// Fields
	private BNOIPMIBMLF m_OwnerGame; // 0x10
	private EditorEntityData m_sharedEntityData; // 0x18
	[CompilerGenerated]
	private string <CachedProjectDataJsonString>k__BackingField; // 0x20

	// Properties
	public string CachedProjectDataJsonString { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x593A828 Offset: 0x593A828 VA: 0x593A828
	public string get_CachedProjectDataJsonString() { }

	[CompilerGenerated]
	// RVA: 0x593A830 Offset: 0x593A830 VA: 0x593A830
	public void set_CachedProjectDataJsonString(string value) { }

	// RVA: 0x593A838 Offset: 0x593A838 VA: 0x593A838
	public void .ctor(BNOIPMIBMLF ownerGame) { }

	// RVA: 0x593A86C Offset: 0x593A86C VA: 0x593A86C Slot: 4
	public bool LoadProject(byte[] projectDataBytes, OJPNCONCAAP version, EditorEntityData editorEntityData) { }

	// RVA: 0x593AF78 Offset: 0x593AF78 VA: 0x593AF78 Slot: 5
	public bool UnloadProject() { }

	// RVA: 0x593AFD8 Offset: 0x593AFD8 VA: 0x593AFD8 Slot: 6
	public bool Export(out byte[] projectDataBytes, out IHGAMHKEIJB allSceneRuntimeData, ref EditorMiscData miscData) { }

	// RVA: 0x593B9A0 Offset: 0x593B9A0 VA: 0x593B9A0 Slot: 7
	public bool CheckLegality(ref EditorMiscData miscData) { }

	// RVA: 0x593C168 Offset: 0x593C168 VA: 0x593C168
	private IHGAMHKEIJB ExportRuntimeData(uint mapID, List<SceneEditObjectBase> allSceneEditObject, EditorMiscData miscData) { }

	// RVA: 0x593BE8C Offset: 0x593BE8C VA: 0x593BE8C
	private void CollectSceneEditObj(ref List<SceneEditObjectBase> all, ref List<SceneEditObjectBase> root) { }
}
