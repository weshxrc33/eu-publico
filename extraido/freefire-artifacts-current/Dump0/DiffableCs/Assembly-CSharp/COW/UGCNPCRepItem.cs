// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCNPCRepItem // TypeDefIndex: 14061
{

	// Fields
	public const int PROP_ID_TRANSFORMCLOTHINFO = -413000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTransformClothInfoChangeEvent; // 0x18
	[CompilerGenerated]
	private string <TransformClothInfo>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public string TransformClothInfo { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777706C Offset: 0x777706C VA: 0x777706C
	public string get_TransformClothInfo() { }

	[CompilerGenerated]
	// RVA: 0x7777074 Offset: 0x7777074 VA: 0x7777074
	private void set_TransformClothInfo(string value) { }

	[CompilerGenerated]
	// RVA: 0x777707C Offset: 0x777707C VA: 0x777707C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7777084 Offset: 0x7777084 VA: 0x7777084
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777708C Offset: 0x777708C VA: 0x777708C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7777208 Offset: 0x7777208 VA: 0x7777208
	public void OnDestroy() { }

	// RVA: 0x7777300 Offset: 0x7777300 VA: 0x7777300
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
