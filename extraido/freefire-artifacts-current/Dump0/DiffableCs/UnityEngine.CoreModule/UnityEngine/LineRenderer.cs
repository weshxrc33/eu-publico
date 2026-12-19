// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/LineRenderer.h")]
public sealed class LineRenderer : Renderer // TypeDefIndex: 42280
{

	// Properties
	[Obsolete("Use positionCount instead (UnityUpgradable) -> positionCount", false)]
	public int numPositions { get; set; }
	public float startWidth { get; set; }
	public float endWidth { get; set; }
	public float widthMultiplier { get; set; }
	public int numCornerVertices { get; set; }
	public int numCapVertices { get; set; }
	public bool useWorldSpace { get; set; }
	public bool loop { get; set; }
	public Color startColor { get; set; }
	public Color endColor { get; set; }
	[NativeProperty("PositionsCount")]
	public int positionCount { get; set; }
	public Vector2 textureScale { get; set; }
	public float shadowBias { get; set; }
	public bool generateLightingData { get; set; }
	public LineTextureMode textureMode { get; set; }
	public LineAlignment alignment { get; set; }
	public SpriteMaskInteraction maskInteraction { get; set; }
	public AnimationCurve widthCurve { get; set; }
	public Gradient colorGradient { get; set; }

	// Methods

	[Obsolete("Use startWidth, endWidth or widthCurve instead.", false)]
	// RVA: 0x8D585EC Offset: 0x8D585EC VA: 0x8D585EC
	public void SetWidth(float start, float end) { }

	[Obsolete("Use startColor, endColor or colorGradient instead.", false)]
	// RVA: 0x8D58760 Offset: 0x8D58760 VA: 0x8D58760
	public void SetColors(Color start, Color end) { }

	[Obsolete("Use positionCount instead.", false)]
	// RVA: 0x8D588F4 Offset: 0x8D588F4 VA: 0x8D588F4
	public void SetVertexCount(int count) { }

	// RVA: 0x8D589BC Offset: 0x8D589BC VA: 0x8D589BC
	public int get_numPositions() { }

	// RVA: 0x8D58A5C Offset: 0x8D58A5C VA: 0x8D58A5C
	public void set_numPositions(int value) { }

	// RVA: 0x8D58AC0 Offset: 0x8D58AC0 VA: 0x8D58AC0
	public float get_startWidth() { }

	// RVA: 0x8D58698 Offset: 0x8D58698 VA: 0x8D58698
	public void set_startWidth(float value) { }

	// RVA: 0x8D58B10 Offset: 0x8D58B10 VA: 0x8D58B10
	public float get_endWidth() { }

	// RVA: 0x8D586FC Offset: 0x8D586FC VA: 0x8D586FC
	public void set_endWidth(float value) { }

	// RVA: 0x8D58B60 Offset: 0x8D58B60 VA: 0x8D58B60
	public float get_widthMultiplier() { }

	// RVA: 0x8D58BB0 Offset: 0x8D58BB0 VA: 0x8D58BB0
	public void set_widthMultiplier(float value) { }

	// RVA: 0x8D58C14 Offset: 0x8D58C14 VA: 0x8D58C14
	public int get_numCornerVertices() { }

	// RVA: 0x8D58C64 Offset: 0x8D58C64 VA: 0x8D58C64
	public void set_numCornerVertices(int value) { }

	// RVA: 0x8D58CC8 Offset: 0x8D58CC8 VA: 0x8D58CC8
	public int get_numCapVertices() { }

	// RVA: 0x8D58D18 Offset: 0x8D58D18 VA: 0x8D58D18
	public void set_numCapVertices(int value) { }

	// RVA: 0x8D58D7C Offset: 0x8D58D7C VA: 0x8D58D7C
	public bool get_useWorldSpace() { }

	// RVA: 0x8D58DCC Offset: 0x8D58DCC VA: 0x8D58DCC
	public void set_useWorldSpace(bool value) { }

	// RVA: 0x8D58E30 Offset: 0x8D58E30 VA: 0x8D58E30
	public bool get_loop() { }

	// RVA: 0x8D58E80 Offset: 0x8D58E80 VA: 0x8D58E80
	public void set_loop(bool value) { }

	// RVA: 0x8D58EE4 Offset: 0x8D58EE4 VA: 0x8D58EE4
	public Color get_startColor() { }

	// RVA: 0x8D5880C Offset: 0x8D5880C VA: 0x8D5880C
	public void set_startColor(Color value) { }

	// RVA: 0x8D5900C Offset: 0x8D5900C VA: 0x8D5900C
	public Color get_endColor() { }

	// RVA: 0x8D58880 Offset: 0x8D58880 VA: 0x8D58880
	public void set_endColor(Color value) { }

	// RVA: 0x8D58A0C Offset: 0x8D58A0C VA: 0x8D58A0C
	public int get_positionCount() { }

	// RVA: 0x8D58958 Offset: 0x8D58958 VA: 0x8D58958
	public void set_positionCount(int value) { }

	// RVA: 0x8D59134 Offset: 0x8D59134 VA: 0x8D59134
	public void SetPosition(int index, Vector3 position) { }

	// RVA: 0x8D5920C Offset: 0x8D5920C VA: 0x8D5920C
	public Vector3 GetPosition(int index) { }

	// RVA: 0x8D592EC Offset: 0x8D592EC VA: 0x8D592EC
	public Vector2 get_textureScale() { }

	// RVA: 0x8D593AC Offset: 0x8D593AC VA: 0x8D593AC
	public void set_textureScale(Vector2 value) { }

	// RVA: 0x8D59480 Offset: 0x8D59480 VA: 0x8D59480
	public float get_shadowBias() { }

	// RVA: 0x8D594D0 Offset: 0x8D594D0 VA: 0x8D594D0
	public void set_shadowBias(float value) { }

	// RVA: 0x8D59534 Offset: 0x8D59534 VA: 0x8D59534
	public bool get_generateLightingData() { }

	// RVA: 0x8D59584 Offset: 0x8D59584 VA: 0x8D59584
	public void set_generateLightingData(bool value) { }

	// RVA: 0x8D595E8 Offset: 0x8D595E8 VA: 0x8D595E8
	public LineTextureMode get_textureMode() { }

	// RVA: 0x8D59638 Offset: 0x8D59638 VA: 0x8D59638
	public void set_textureMode(LineTextureMode value) { }

	// RVA: 0x8D5969C Offset: 0x8D5969C VA: 0x8D5969C
	public LineAlignment get_alignment() { }

	// RVA: 0x8D596EC Offset: 0x8D596EC VA: 0x8D596EC
	public void set_alignment(LineAlignment value) { }

	// RVA: 0x8D59750 Offset: 0x8D59750 VA: 0x8D59750
	public SpriteMaskInteraction get_maskInteraction() { }

	// RVA: 0x8D597A0 Offset: 0x8D597A0 VA: 0x8D597A0
	public void set_maskInteraction(SpriteMaskInteraction value) { }

	// RVA: 0x8D59804 Offset: 0x8D59804 VA: 0x8D59804
	public void Simplify(float tolerance) { }

	// RVA: 0x8D59868 Offset: 0x8D59868 VA: 0x8D59868
	public void BakeMesh(Mesh mesh, bool useTransform = false) { }

	// RVA: 0x8D59908 Offset: 0x8D59908 VA: 0x8D59908
	public void BakeMesh(Mesh mesh, Camera camera, bool useTransform = false) { }

	// RVA: 0x8D59988 Offset: 0x8D59988 VA: 0x8D59988
	public AnimationCurve get_widthCurve() { }

	// RVA: 0x8D59A28 Offset: 0x8D59A28 VA: 0x8D59A28
	public void set_widthCurve(AnimationCurve value) { }

	// RVA: 0x8D59AF0 Offset: 0x8D59AF0 VA: 0x8D59AF0
	public Gradient get_colorGradient() { }

	// RVA: 0x8D59B90 Offset: 0x8D59B90 VA: 0x8D59B90
	public void set_colorGradient(Gradient value) { }

	// RVA: 0x8D599D8 Offset: 0x8D599D8 VA: 0x8D599D8
	private AnimationCurve GetWidthCurveCopy() { }

	// RVA: 0x8D59A8C Offset: 0x8D59A8C VA: 0x8D59A8C
	private void SetWidthCurve(AnimationCurve curve) { }

	// RVA: 0x8D59B40 Offset: 0x8D59B40 VA: 0x8D59B40
	private Gradient GetColorGradientCopy() { }

	// RVA: 0x8D59BF4 Offset: 0x8D59BF4 VA: 0x8D59BF4
	private void SetColorGradient(Gradient curve) { }

	[FreeFunction(Name = "LineRendererScripting::GetPositions", HasExplicitThis = true)]
	// RVA: 0x8D59C58 Offset: 0x8D59C58 VA: 0x8D59C58
	public int GetPositions([Out] Vector3[] positions) { }

	[FreeFunction(Name = "LineRendererScripting::SetPositions", HasExplicitThis = true)]
	// RVA: 0x8D59CBC Offset: 0x8D59CBC VA: 0x8D59CBC
	public void SetPositions(Vector3[] positions) { }

	// RVA: 0x8D59D20 Offset: 0x8D59D20 VA: 0x8D59D20
	public void SetPositions(NativeArray<Vector3> positions) { }

	// RVA: 0x8D59E30 Offset: 0x8D59E30 VA: 0x8D59E30
	public void SetPositions(NativeSlice<Vector3> positions) { }

	// RVA: 0x8D59F08 Offset: 0x8D59F08 VA: 0x8D59F08
	public int GetPositions([Out] NativeArray<Vector3> positions) { }

	// RVA: 0x8D5A018 Offset: 0x8D5A018 VA: 0x8D5A018
	public int GetPositions([Out] NativeSlice<Vector3> positions) { }

	[FreeFunction(Name = "LineRendererScripting::SetPositionsWithNativeContainer", HasExplicitThis = true)]
	// RVA: 0x8D59DC4 Offset: 0x8D59DC4 VA: 0x8D59DC4
	private void SetPositionsWithNativeContainer(IntPtr positions, int count) { }

	[FreeFunction(Name = "LineRendererScripting::GetPositionsWithNativeContainer", HasExplicitThis = true)]
	// RVA: 0x8D59FAC Offset: 0x8D59FAC VA: 0x8D59FAC
	private int GetPositionsWithNativeContainer(IntPtr positions, int length) { }

	// RVA: 0x8D5A0F0 Offset: 0x8D5A0F0 VA: 0x8D5A0F0
	public void .ctor() { }

	// RVA: 0x8D58F44 Offset: 0x8D58F44 VA: 0x8D58F44
	private void get_startColor_Injected(out Color ret) { }

	// RVA: 0x8D58FA8 Offset: 0x8D58FA8 VA: 0x8D58FA8
	private void set_startColor_Injected(ref Color value) { }

	// RVA: 0x8D5906C Offset: 0x8D5906C VA: 0x8D5906C
	private void get_endColor_Injected(out Color ret) { }

	// RVA: 0x8D590D0 Offset: 0x8D590D0 VA: 0x8D590D0
	private void set_endColor_Injected(ref Color value) { }

	// RVA: 0x8D591A0 Offset: 0x8D591A0 VA: 0x8D591A0
	private void SetPosition_Injected(int index, ref Vector3 position) { }

	// RVA: 0x8D59280 Offset: 0x8D59280 VA: 0x8D59280
	private void GetPosition_Injected(int index, out Vector3 ret) { }

	// RVA: 0x8D59348 Offset: 0x8D59348 VA: 0x8D59348
	private void get_textureScale_Injected(out Vector2 ret) { }

	// RVA: 0x8D5941C Offset: 0x8D5941C VA: 0x8D5941C
	private void set_textureScale_Injected(ref Vector2 value) { }
}
