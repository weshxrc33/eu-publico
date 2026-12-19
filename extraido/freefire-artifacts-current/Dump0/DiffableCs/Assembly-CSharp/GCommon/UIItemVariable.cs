// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[AddComponentMenu("")]
public class UIItemVariable : MonoBehaviour // TypeDefIndex: 39379
{

	// Fields
	public EUIItemExportType ExportType; // 0x20
	[HideInInspector]
	[SerializeField]
	public string CustomExportTypeName; // 0x28
	public string ExportName; // 0x30
	[HideInInspector]
	public Object ExportObject; // 0x38

	// Methods

	// RVA: 0x72EBF38 Offset: 0x72EBF38 VA: 0x72EBF38
	public void TryToAttachObject() { }

	// RVA: 0x72EBE08 Offset: 0x72EBE08 VA: 0x72EBE08
	public string GetExportedName() { }

	// RVA: 0x72EC46C Offset: 0x72EC46C VA: 0x72EC46C
	public string GetEUIItemExportTypeCorrespondOriginTypeName(EUIItemExportType euiItemExportType, UIItemVariable InItemVar) { }

	// RVA: 0x72EC9B4 Offset: 0x72EC9B4 VA: 0x72EC9B4
	public void .ctor() { }
}
