// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBehaviourTreeAttachableForClientRepItem // TypeDefIndex: 13936
{

	// Fields
	public const int PROP_ID_BTREEID = -461000;
	public const int PROP_ID_TARGETTREE = -461001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnBTreeIDChangeEvent; // 0x18
	public Action<string> OnTargetTreeChangeEvent; // 0x20
	[CompilerGenerated]
	private string <BTreeID>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <TargetTree>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public string BTreeID { get; set; }
	public string TargetTree { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAE944 Offset: 0x6EAE944 VA: 0x6EAE944
	public string get_BTreeID() { }

	[CompilerGenerated]
	// RVA: 0x6EAE94C Offset: 0x6EAE94C VA: 0x6EAE94C
	private void set_BTreeID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAE954 Offset: 0x6EAE954 VA: 0x6EAE954
	public string get_TargetTree() { }

	[CompilerGenerated]
	// RVA: 0x6EAE95C Offset: 0x6EAE95C VA: 0x6EAE95C
	private void set_TargetTree(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAE964 Offset: 0x6EAE964 VA: 0x6EAE964
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAE96C Offset: 0x6EAE96C VA: 0x6EAE96C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAE974 Offset: 0x6EAE974 VA: 0x6EAE974
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAEB30 Offset: 0x6EAEB30 VA: 0x6EAEB30
	public void OnDestroy() { }

	// RVA: 0x6EAEC38 Offset: 0x6EAEC38 VA: 0x6EAEC38
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
