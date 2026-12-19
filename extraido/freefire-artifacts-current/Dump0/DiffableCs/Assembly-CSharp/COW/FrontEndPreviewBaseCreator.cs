// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FrontEndPreviewBaseCreator // TypeDefIndex: 24173
{

	// Fields
	protected bool m_HasExamplePreviewPos; // 0x10
	protected float modelPosX; // 0x14
	protected bool m_UseCenterPreviewPos; // 0x18
	protected float examplePreviewModelPosX; // 0x1C
	protected float ModelPosY; // 0x20
	[CompilerGenerated]
	private FrontendPreviewType <PreviewType>k__BackingField; // 0x24
	protected UIBaseController m_ParentController; // 0x28
	protected FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0x30
	protected FrontEndPreviewConfigData m_FrontEndPreviewConfigData; // 0x38
	protected FrontEndPreviewUIConfigData m_FrontEndPreviewUIConfigData; // 0x40
	protected UIWidget m_PreviewBorder; // 0x48
	protected FrontEndPreviewContentCreator m_ContentCreator; // 0x50
	protected FrontEndPreviewComponent.Cameratype m_Cameratype; // 0x58
	protected Camera m_Camera; // 0x60
	protected GameObject m_CameraGo; // 0x68
	protected PreviewCameraMove m_CameraMove; // 0x70
	protected GameObject m_Preview3DItem; // 0x78
	protected GameObject m_GroundShadow; // 0x80
	protected UIModelAvatar m_ModelAvatar; // 0x88
	protected UIModelHyperBook m_ModelHyperBook; // 0x90
	protected UIModelTailor m_ModelTailor; // 0x98
	private int m_Degree360PreviewItemReadyFlag; // 0xA0
	protected int Degree360PreviewItemAllReady; // 0xA4

	// Properties
	protected float ModelPosX { get; set; }
	protected float ExamplePreviewModelPosX { get; set; }
	public FrontendPreviewType PreviewType { get; set; }
	public Camera Camera { get; }
	public GameObject CameraGo { get; }
	public GameObject Preview3DItem { get; }
	protected int Degree360PreviewItemReadyFlag { get; set; }

	// Methods

	// RVA: 0x42B7A70 Offset: 0x42B7A70 VA: 0x42B7A70
	protected float get_ModelPosX() { }

	// RVA: 0x42B7B74 Offset: 0x42B7B74 VA: 0x42B7B74
	protected void set_ModelPosX(float value) { }

	// RVA: 0x42B7B10 Offset: 0x42B7B10 VA: 0x42B7B10
	protected float get_ExamplePreviewModelPosX() { }

	// RVA: 0x42B7BE0 Offset: 0x42B7BE0 VA: 0x42B7BE0
	protected void set_ExamplePreviewModelPosX(float value) { }

	[CompilerGenerated]
	// RVA: 0x42B7C4C Offset: 0x42B7C4C VA: 0x42B7C4C
	public FrontendPreviewType get_PreviewType() { }

	[CompilerGenerated]
	// RVA: 0x42B7C54 Offset: 0x42B7C54 VA: 0x42B7C54
	public void set_PreviewType(FrontendPreviewType value) { }

	// RVA: 0x42B7C5C Offset: 0x42B7C5C VA: 0x42B7C5C
	public Camera get_Camera() { }

	// RVA: 0x42B7CB4 Offset: 0x42B7CB4 VA: 0x42B7CB4
	public GameObject get_CameraGo() { }

	// RVA: 0x42B7D0C Offset: 0x42B7D0C VA: 0x42B7D0C
	public GameObject get_Preview3DItem() { }

	// RVA: 0x42B7D64 Offset: 0x42B7D64 VA: 0x42B7D64
	protected void set_Degree360PreviewItemReadyFlag(int value) { }

	// RVA: 0x42B7DC4 Offset: 0x42B7DC4 VA: 0x42B7DC4
	protected int get_Degree360PreviewItemReadyFlag() { }

	// RVA: 0x42B7E1C Offset: 0x42B7E1C VA: 0x42B7E1C Slot: 4
	public virtual void Init(FrontEndPreviewComponent comp, UIBaseController parentCtrl, FrontEndPreviewContentCreator creator, GameObject groundShadow) { }

	// RVA: 0x42B8034 Offset: 0x42B8034 VA: 0x42B8034 Slot: 5
	public virtual void SetPreviewMoveBg(UITexture tex) { }

	// RVA: 0x42B8164 Offset: 0x42B8164 VA: 0x42B8164
	public void SetPreviewBorder(UIWidget previewBorder) { }

	// RVA: 0x42B81CC Offset: 0x42B81CC VA: 0x42B81CC Slot: 6
	public virtual void OnTempHidePreview() { }

	// RVA: 0x42B832C Offset: 0x42B832C VA: 0x42B832C Slot: 7
	public virtual void OnClosePreview() { }

	// RVA: 0x42B83F4 Offset: 0x42B83F4 VA: 0x42B83F4 Slot: 8
	protected virtual FrontEndPreviewComponent.Cameratype GetPreviewCameratype() { }

	// RVA: 0x42B8448 Offset: 0x42B8448 VA: 0x42B8448
	public void ClearPreview3DItem() { }

	// RVA: 0x42B8548 Offset: 0x42B8548 VA: 0x42B8548 Slot: 9
	public virtual void OnSwitchCamera(FrontEndPreviewComponent.Cameratype type) { }

	// RVA: 0x42B85D0 Offset: 0x42B85D0 VA: 0x42B85D0
	public void ResetCamera() { }

	// RVA: 0x42B86F0 Offset: 0x42B86F0 VA: 0x42B86F0 Slot: 10
	public virtual void CloseCamera() { }

	// RVA: 0x42B6BD4 Offset: 0x42B6BD4 VA: 0x42B6BD4
	public void SetGroundShadowPos(Vector3 pos) { }

	[IDTag(0)]
	// RVA: 0x42B87C4 Offset: 0x42B87C4 VA: 0x42B87C4
	public void AutoModifyPreviewModelAccordingToResolution(ref GameObject go, bool calculateYPos = false, float scaley = 0.5, bool isAvatar = false, bool calcaulateCenterPriviewAnchorPoint = true, float offsetX = 0) { }

	[IDTag(1)]
	// RVA: 0x42B8F94 Offset: 0x42B8F94 VA: 0x42B8F94
	public void AutoModifyPreviewModelAccordingToResolution(ref GameObject go, GameObject boxGo, bool calculateYPos = false, float scaley = 0.5, bool isAvatar = false, bool calcaulateCenterPriviewAnchorPoint = true) { }

	// RVA: 0x42B9168 Offset: 0x42B9168 VA: 0x42B9168 Slot: 11
	protected virtual void AutoShift3DPreview(ref GameObject go, float scalex, float scaley, bool useY, bool calcaulateCenterPriviewAnchorPoint = true, float offsetX = 0) { }

	// RVA: 0x42B89A0 Offset: 0x42B89A0 VA: 0x42B89A0
	private void AutoGen3DPreviewCollider(GameObject go, bool isAvatar = false) { }

	// RVA: 0x42B9264 Offset: 0x42B9264 VA: 0x42B9264
	protected bool CheckInvaildCollider(Renderer render) { }

	// RVA: 0x42B9450 Offset: 0x42B9450 VA: 0x42B9450
	protected void SetCameraFovAccordingToResolution(Camera camera) { }

	// RVA: 0x42B9674 Offset: 0x42B9674 VA: 0x42B9674
	public void SetModelPos(float modelPosX, float modelPosY) { }

	// RVA: 0x42B9730 Offset: 0x42B9730 VA: 0x42B9730
	public void ResetExamplePreviewState() { }

	// RVA: 0x42B9890 Offset: 0x42B9890 VA: 0x42B9890
	public void SetExamplePreviewModelPosX(float x, bool setPan = false) { }

	// RVA: 0x42B9A8C Offset: 0x42B9A8C VA: 0x42B9A8C
	protected void InJectPreviewComponentToScript(GameObject go) { }

	// RVA: 0x42B9BE4 Offset: 0x42B9BE4 VA: 0x42B9BE4
	public void .ctor() { }
}
