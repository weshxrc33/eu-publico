// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCObserverRepItem // TypeDefIndex: 14062
{

	// Fields
	public const int PROP_ID_CUSTOMCAMERA = -462000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnCustomCameraChangeEvent; // 0x18
	[CompilerGenerated]
	private string <CustomCamera>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public string CustomCamera { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7777400 Offset: 0x7777400 VA: 0x7777400
	public string get_CustomCamera() { }

	[CompilerGenerated]
	// RVA: 0x7777408 Offset: 0x7777408 VA: 0x7777408
	private void set_CustomCamera(string value) { }

	[CompilerGenerated]
	// RVA: 0x7777410 Offset: 0x7777410 VA: 0x7777410
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7777418 Offset: 0x7777418 VA: 0x7777418
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7777420 Offset: 0x7777420 VA: 0x7777420
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777759C Offset: 0x777759C VA: 0x777759C
	public void OnDestroy() { }

	// RVA: 0x7777694 Offset: 0x7777694 VA: 0x7777694
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
