// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditTemplateSaveController : UIPopupWindowController // TypeDefIndex: 18817
{

	// Fields
	private UIHudSceneEditTemplateSaveView m_View; // 0xF0
	private SceneEditObjectBase m_TemplateObj; // 0xF8
	private string m_Name; // 0x100
	private List<byte[]> m_Reviews; // 0x108
	private Texture2D m_CoverTexture; // 0x110
	private UISceneEditGameScene m_Scene; // 0x118
	private SceneEditFocus m_Focus; // 0x120
	private BNOIPMIBMLF m_Game; // 0x128
	private List<string> m_TipsCombine; // 0x130

	// Properties
	private SceneEditFocus Focus { get; }

	// Methods

	// RVA: 0x28FE978 Offset: 0x28FE978 VA: 0x28FE978
	private SceneEditFocus get_Focus() { }

	// RVA: 0x28FEA88 Offset: 0x28FEA88 VA: 0x28FEA88
	public static ResourceID GetResourceID() { }

	// RVA: 0x28FEB34 Offset: 0x28FEB34 VA: 0x28FEB34 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28FF17C Offset: 0x28FF17C VA: 0x28FF17C
	public void SetData(SceneEditObjectBase editObj) { }

	// RVA: 0x28FF36C Offset: 0x28FF36C VA: 0x28FF36C
	private void RefreshCover() { }

	// RVA: 0x28FF550 Offset: 0x28FF550 VA: 0x28FF550
	private void RefreshShow() { }

	// RVA: 0x28FF6CC Offset: 0x28FF6CC VA: 0x28FF6CC
	private void OnBtnCover() { }

	// RVA: 0x28FF75C Offset: 0x28FF75C VA: 0x28FF75C
	private void OnNameReset() { }

	// RVA: 0x28FF868 Offset: 0x28FF868 VA: 0x28FF868
	private void OnNameSubmit() { }

	// RVA: 0x28FFA08 Offset: 0x28FFA08 VA: 0x28FFA08
	private void OnBtnCreate() { }

	// RVA: 0x28FFE14 Offset: 0x28FFE14 VA: 0x28FFE14
	private void LogExportTemplateBoundingBoxInfo() { }

	// RVA: 0x28FFFB8 Offset: 0x28FFFB8 VA: 0x28FFFB8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2900080 Offset: 0x2900080 VA: 0x2900080
	private void OnTipsCombineClick() { }

	// RVA: 0x29001AC Offset: 0x29001AC VA: 0x29001AC
	public void .ctor() { }

	// RVA: 0x2900210 Offset: 0x2900210 VA: 0x2900210
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2900218 Offset: 0x2900218 VA: 0x2900218
	public void <>iFixBaseProxy_OnUIClose() { }
}
