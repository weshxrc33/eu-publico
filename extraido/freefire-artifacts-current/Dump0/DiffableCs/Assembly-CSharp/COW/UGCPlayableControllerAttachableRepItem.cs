// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayableControllerAttachableRepItem // TypeDefIndex: 14072
{

	// Fields
	public const int PROP_ID_PLAYABLECONTROLLER = -446000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnPlayableControllerChangeEvent; // 0x18
	[CompilerGenerated]
	private string <PlayableController>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public string PlayableController { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777AB50 Offset: 0x777AB50 VA: 0x777AB50
	public string get_PlayableController() { }

	[CompilerGenerated]
	// RVA: 0x777AB58 Offset: 0x777AB58 VA: 0x777AB58
	private void set_PlayableController(string value) { }

	[CompilerGenerated]
	// RVA: 0x777AB60 Offset: 0x777AB60 VA: 0x777AB60
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777AB68 Offset: 0x777AB68 VA: 0x777AB68
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777AB70 Offset: 0x777AB70 VA: 0x777AB70
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777ACEC Offset: 0x777ACEC VA: 0x777ACEC
	public void OnDestroy() { }

	// RVA: 0x777ADE4 Offset: 0x777ADE4 VA: 0x777ADE4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
