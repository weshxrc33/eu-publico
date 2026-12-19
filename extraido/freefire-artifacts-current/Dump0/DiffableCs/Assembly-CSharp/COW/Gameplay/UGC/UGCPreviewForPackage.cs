// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public abstract class UGCPreviewForPackage : UGCPreview // TypeDefIndex: 33265
{

	// Fields
	[CompilerGenerated]
	private UGCCustomLevelObjectEditorPackageInfo <packageInfo>k__BackingField; // 0x68

	// Properties
	public UGCCustomLevelObjectEditorPackageInfo packageInfo { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x58EE620 Offset: 0x58EE620 VA: 0x58EE620
	public UGCCustomLevelObjectEditorPackageInfo get_packageInfo() { }

	[CompilerGenerated]
	// RVA: 0x58EE628 Offset: 0x58EE628 VA: 0x58EE628
	public void set_packageInfo(UGCCustomLevelObjectEditorPackageInfo value) { }

	// RVA: 0x58EE630 Offset: 0x58EE630 VA: 0x58EE630 Slot: 4
	public virtual void Load(Action<Object> action) { }

	//  Slot: 5
	protected abstract void LoadFromUUID(string assetUUID, Action<Object> action);

	// RVA: 0x58EE724 Offset: 0x58EE724 VA: 0x58EE724
	protected void .ctor() { }
}
