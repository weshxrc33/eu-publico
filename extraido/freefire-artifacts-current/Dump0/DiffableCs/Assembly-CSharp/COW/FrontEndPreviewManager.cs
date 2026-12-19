// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FrontEndPreviewManager : SingletonModule<FrontEndPreviewManager> // TypeDefIndex: 24118
{

	// Fields
	private List<FrontEndPreviewComponent> m_FrontEndPreviewComponents; // 0x18

	// Properties
	public FrontEndPreviewComponent CurrentFrontEndPreviewComponent { get; }

	// Methods

	// RVA: 0x427FF3C Offset: 0x427FF3C VA: 0x427FF3C
	public FrontEndPreviewComponent get_CurrentFrontEndPreviewComponent() { }

	// RVA: 0x4280010 Offset: 0x4280010 VA: 0x4280010 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x42800D4 Offset: 0x42800D4 VA: 0x42800D4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4280134 Offset: 0x4280134 VA: 0x4280134
	public void AddFrontEndPreviewComponent(FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x4280314 Offset: 0x4280314 VA: 0x4280314
	public void RemoveFrontEndPreviewComponent(FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x4278E10 Offset: 0x4278E10 VA: 0x4278E10
	public void CloseAllPreview() { }

	// RVA: 0x428051C Offset: 0x428051C VA: 0x428051C
	public void ClearResourceRefCache() { }

	// RVA: 0x4280694 Offset: 0x4280694 VA: 0x4280694
	public void .ctor() { }
}
