// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/TrailRenderer.h")]
public sealed class TrailRenderer : Renderer // TypeDefIndex: 42279
{

	// Properties
	[Obsolete("Use positionCount instead (UnityUpgradable) -> positionCount", false)]
	public int numPositions { get; }
	public float time { get; set; }
	public float startWidth { get; set; }
	public float endWidth { get; set; }
	public float widthMultiplier { get; set; }
	public bool autodestruct { get; set; }
	public bool emitting { get; set; }
	public int numCornerVertices { get; set; }
	public int numCapVertices { get; set; }
	public float minVertexDistance { get; set; }
	public Color startColor { get; set; }
	public Color endColor { get; set; }
	[NativeProperty("PositionsCount")]
	public int positionCount { get; }
	public Vector2 textureScale { get; set; }
	public float shadowBias { get; set; }
	public bool generateLightingData { get; set; }
	public LineTextureMode textureMode { get; set; }
	public LineAlignment alignment { get; set; }
	public SpriteMaskInteraction maskInteraction { get; set; }
	public AnimationCurve widthCurve { get; set; }
	public Gradient colorGradient { get; set; }

	// Methods

	// RVA: 0x8D56698 Offset: 0x8D56698 VA: 0x8D56698
	public int get_numPositions() { }

	// RVA: 0x8D56738 Offset: 0x8D56738 VA: 0x8D56738
	public float get_time() { }

	// RVA: 0x8D56788 Offset: 0x8D56788 VA: 0x8D56788
	public void set_time(float value) { }

	// RVA: 0x8D567EC Offset: 0x8D567EC VA: 0x8D567EC
	public float get_startWidth() { }

	// RVA: 0x8D5683C Offset: 0x8D5683C VA: 0x8D5683C
	public void set_startWidth(float value) { }

	// RVA: 0x8D568A0 Offset: 0x8D568A0 VA: 0x8D568A0
	public float get_endWidth() { }

	// RVA: 0x8D568F0 Offset: 0x8D568F0 VA: 0x8D568F0
	public void set_endWidth(float value) { }

	// RVA: 0x8D56954 Offset: 0x8D56954 VA: 0x8D56954
	public float get_widthMultiplier() { }

	// RVA: 0x8D569A4 Offset: 0x8D569A4 VA: 0x8D569A4
	public void set_widthMultiplier(float value) { }

	// RVA: 0x8D56A08 Offset: 0x8D56A08 VA: 0x8D56A08
	public bool get_autodestruct() { }

	// RVA: 0x8D56A58 Offset: 0x8D56A58 VA: 0x8D56A58
	public void set_autodestruct(bool value) { }

	// RVA: 0x8D56ABC Offset: 0x8D56ABC VA: 0x8D56ABC
	public bool get_emitting() { }

	// RVA: 0x8D56B0C Offset: 0x8D56B0C VA: 0x8D56B0C
	public void set_emitting(bool value) { }

	// RVA: 0x8D56B70 Offset: 0x8D56B70 VA: 0x8D56B70
	public int get_numCornerVertices() { }

	// RVA: 0x8D56BC0 Offset: 0x8D56BC0 VA: 0x8D56BC0
	public void set_numCornerVertices(int value) { }

	// RVA: 0x8D56C24 Offset: 0x8D56C24 VA: 0x8D56C24
	public int get_numCapVertices() { }

	// RVA: 0x8D56C74 Offset: 0x8D56C74 VA: 0x8D56C74
	public void set_numCapVertices(int value) { }

	// RVA: 0x8D56CD8 Offset: 0x8D56CD8 VA: 0x8D56CD8
	public float get_minVertexDistance() { }

	// RVA: 0x8D56D28 Offset: 0x8D56D28 VA: 0x8D56D28
	public void set_minVertexDistance(float value) { }

	// RVA: 0x8D56D8C Offset: 0x8D56D8C VA: 0x8D56D8C
	public Color get_startColor() { }

	// RVA: 0x8D56E50 Offset: 0x8D56E50 VA: 0x8D56E50
	public void set_startColor(Color value) { }

	// RVA: 0x8D56F28 Offset: 0x8D56F28 VA: 0x8D56F28
	public Color get_endColor() { }

	// RVA: 0x8D56FEC Offset: 0x8D56FEC VA: 0x8D56FEC
	public void set_endColor(Color value) { }

	// RVA: 0x8D566E8 Offset: 0x8D566E8 VA: 0x8D566E8
	public int get_positionCount() { }

	// RVA: 0x8D570C4 Offset: 0x8D570C4 VA: 0x8D570C4
	public void SetPosition(int index, Vector3 position) { }

	// RVA: 0x8D5719C Offset: 0x8D5719C VA: 0x8D5719C
	public Vector3 GetPosition(int index) { }

	// RVA: 0x8D5727C Offset: 0x8D5727C VA: 0x8D5727C
	public Vector2 get_textureScale() { }

	// RVA: 0x8D5733C Offset: 0x8D5733C VA: 0x8D5733C
	public void set_textureScale(Vector2 value) { }

	// RVA: 0x8D57410 Offset: 0x8D57410 VA: 0x8D57410
	public float get_shadowBias() { }

	// RVA: 0x8D57460 Offset: 0x8D57460 VA: 0x8D57460
	public void set_shadowBias(float value) { }

	// RVA: 0x8D574C4 Offset: 0x8D574C4 VA: 0x8D574C4
	public bool get_generateLightingData() { }

	// RVA: 0x8D57514 Offset: 0x8D57514 VA: 0x8D57514
	public void set_generateLightingData(bool value) { }

	// RVA: 0x8D57578 Offset: 0x8D57578 VA: 0x8D57578
	public LineTextureMode get_textureMode() { }

	// RVA: 0x8D575C8 Offset: 0x8D575C8 VA: 0x8D575C8
	public void set_textureMode(LineTextureMode value) { }

	// RVA: 0x8D5762C Offset: 0x8D5762C VA: 0x8D5762C
	public LineAlignment get_alignment() { }

	// RVA: 0x8D5767C Offset: 0x8D5767C VA: 0x8D5767C
	public void set_alignment(LineAlignment value) { }

	// RVA: 0x8D576E0 Offset: 0x8D576E0 VA: 0x8D576E0
	public SpriteMaskInteraction get_maskInteraction() { }

	// RVA: 0x8D57730 Offset: 0x8D57730 VA: 0x8D57730
	public void set_maskInteraction(SpriteMaskInteraction value) { }

	// RVA: 0x8D57794 Offset: 0x8D57794 VA: 0x8D57794
	public void Clear() { }

	// RVA: 0x8D577E4 Offset: 0x8D577E4 VA: 0x8D577E4
	public void BakeMesh(Mesh mesh, bool useTransform = false) { }

	// RVA: 0x8D57884 Offset: 0x8D57884 VA: 0x8D57884
	public void BakeMesh(Mesh mesh, Camera camera, bool useTransform = false) { }

	// RVA: 0x8D57904 Offset: 0x8D57904 VA: 0x8D57904
	public AnimationCurve get_widthCurve() { }

	// RVA: 0x8D579A4 Offset: 0x8D579A4 VA: 0x8D579A4
	public void set_widthCurve(AnimationCurve value) { }

	// RVA: 0x8D57A6C Offset: 0x8D57A6C VA: 0x8D57A6C
	public Gradient get_colorGradient() { }

	// RVA: 0x8D57B0C Offset: 0x8D57B0C VA: 0x8D57B0C
	public void set_colorGradient(Gradient value) { }

	// RVA: 0x8D57954 Offset: 0x8D57954 VA: 0x8D57954
	private AnimationCurve GetWidthCurveCopy() { }

	// RVA: 0x8D57A08 Offset: 0x8D57A08 VA: 0x8D57A08
	private void SetWidthCurve(AnimationCurve curve) { }

	// RVA: 0x8D57ABC Offset: 0x8D57ABC VA: 0x8D57ABC
	private Gradient GetColorGradientCopy() { }

	// RVA: 0x8D57B70 Offset: 0x8D57B70 VA: 0x8D57B70
	private void SetColorGradient(Gradient curve) { }

	[FreeFunction(Name = "TrailRendererScripting::GetPositions", HasExplicitThis = true)]
	// RVA: 0x8D57BD4 Offset: 0x8D57BD4 VA: 0x8D57BD4
	public int GetPositions([Out] Vector3[] positions) { }

	[FreeFunction(Name = "TrailRendererScripting::GetVisiblePositions", HasExplicitThis = true)]
	// RVA: 0x8D57C38 Offset: 0x8D57C38 VA: 0x8D57C38
	public int GetVisiblePositions([Out] Vector3[] positions) { }

	[FreeFunction(Name = "TrailRendererScripting::SetPositions", HasExplicitThis = true)]
	// RVA: 0x8D57C9C Offset: 0x8D57C9C VA: 0x8D57C9C
	public void SetPositions(Vector3[] positions) { }

	[FreeFunction(Name = "TrailRendererScripting::AddPosition", HasExplicitThis = true)]
	// RVA: 0x8D57D00 Offset: 0x8D57D00 VA: 0x8D57D00
	public void AddPosition(Vector3 position) { }

	[FreeFunction(Name = "TrailRendererScripting::AddPositions", HasExplicitThis = true)]
	// RVA: 0x8D57DD8 Offset: 0x8D57DD8 VA: 0x8D57DD8
	public void AddPositions(Vector3[] positions) { }

	// RVA: 0x8D57E3C Offset: 0x8D57E3C VA: 0x8D57E3C
	public void SetPositions(NativeArray<Vector3> positions) { }

	// RVA: 0x8D57F4C Offset: 0x8D57F4C VA: 0x8D57F4C
	public void SetPositions(NativeSlice<Vector3> positions) { }

	// RVA: 0x8D58024 Offset: 0x8D58024 VA: 0x8D58024
	public int GetPositions([Out] NativeArray<Vector3> positions) { }

	// RVA: 0x8D58134 Offset: 0x8D58134 VA: 0x8D58134
	public int GetPositions([Out] NativeSlice<Vector3> positions) { }

	// RVA: 0x8D5820C Offset: 0x8D5820C VA: 0x8D5820C
	public int GetVisiblePositions([Out] NativeArray<Vector3> positions) { }

	// RVA: 0x8D5831C Offset: 0x8D5831C VA: 0x8D5831C
	public int GetVisiblePositions([Out] NativeSlice<Vector3> positions) { }

	// RVA: 0x8D583F4 Offset: 0x8D583F4 VA: 0x8D583F4
	public void AddPositions([Out] NativeArray<Vector3> positions) { }

	// RVA: 0x8D58504 Offset: 0x8D58504 VA: 0x8D58504
	public void AddPositions([Out] NativeSlice<Vector3> positions) { }

	[FreeFunction(Name = "TrailRendererScripting::SetPositionsWithNativeContainer", HasExplicitThis = true)]
	// RVA: 0x8D57EE0 Offset: 0x8D57EE0 VA: 0x8D57EE0
	private void SetPositionsWithNativeContainer(IntPtr positions, int count) { }

	[FreeFunction(Name = "TrailRendererScripting::GetPositionsWithNativeContainer", HasExplicitThis = true)]
	// RVA: 0x8D580C8 Offset: 0x8D580C8 VA: 0x8D580C8
	private int GetPositionsWithNativeContainer(IntPtr positions, int length) { }

	[FreeFunction(Name = "TrailRendererScripting::GetVisiblePositionsWithNativeContainer", HasExplicitThis = true)]
	// RVA: 0x8D582B0 Offset: 0x8D582B0 VA: 0x8D582B0
	private int GetVisiblePositionsWithNativeContainer(IntPtr positions, int length) { }

	[FreeFunction(Name = "TrailRendererScripting::AddPositionsWithNativeContainer", HasExplicitThis = true)]
	// RVA: 0x8D58498 Offset: 0x8D58498 VA: 0x8D58498
	private void AddPositionsWithNativeContainer(IntPtr positions, int length) { }

	// RVA: 0x8D585DC Offset: 0x8D585DC VA: 0x8D585DC
	public void .ctor() { }

	// RVA: 0x8D56DEC Offset: 0x8D56DEC VA: 0x8D56DEC
	private void get_startColor_Injected(out Color ret) { }

	// RVA: 0x8D56EC4 Offset: 0x8D56EC4 VA: 0x8D56EC4
	private void set_startColor_Injected(ref Color value) { }

	// RVA: 0x8D56F88 Offset: 0x8D56F88 VA: 0x8D56F88
	private void get_endColor_Injected(out Color ret) { }

	// RVA: 0x8D57060 Offset: 0x8D57060 VA: 0x8D57060
	private void set_endColor_Injected(ref Color value) { }

	// RVA: 0x8D57130 Offset: 0x8D57130 VA: 0x8D57130
	private void SetPosition_Injected(int index, ref Vector3 position) { }

	// RVA: 0x8D57210 Offset: 0x8D57210 VA: 0x8D57210
	private void GetPosition_Injected(int index, out Vector3 ret) { }

	// RVA: 0x8D572D8 Offset: 0x8D572D8 VA: 0x8D572D8
	private void get_textureScale_Injected(out Vector2 ret) { }

	// RVA: 0x8D573AC Offset: 0x8D573AC VA: 0x8D573AC
	private void set_textureScale_Injected(ref Vector2 value) { }

	// RVA: 0x8D57D74 Offset: 0x8D57D74 VA: 0x8D57D74
	private void AddPosition_Injected(ref Vector3 position) { }
}
