// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/LOD/LODGroup.h")]
[NativeHeader("Runtime/Graphics/LOD/LODGroupManager.h")]
[StaticAccessor("GetLODGroupManager()")]
[NativeHeader(HasExplicitThis = )]
public class LODGroup : Component // TypeDefIndex: 42332
{

	// Properties
	public Vector3 localReferencePoint { get; set; }
	public float size { get; set; }
	public int lodCount { get; }
	public bool lastLODBillboard { get; set; }
	public LODFadeMode fadeMode { get; set; }
	public bool animateCrossFading { get; set; }
	public bool enabled { get; set; }
	[StaticAccessor("GetLODGroupManager()")]
	public static float crossFadeAnimationDuration { get; set; }
	internal Vector3 worldReferencePoint { get; }

	// Methods

	// RVA: 0x8D69CD0 Offset: 0x8D69CD0 VA: 0x8D69CD0
	public Vector3 get_localReferencePoint() { }

	// RVA: 0x8D69D98 Offset: 0x8D69D98 VA: 0x8D69D98
	public void set_localReferencePoint(Vector3 value) { }

	// RVA: 0x8D69E70 Offset: 0x8D69E70 VA: 0x8D69E70
	public float get_size() { }

	// RVA: 0x8D69EC0 Offset: 0x8D69EC0 VA: 0x8D69EC0
	public void set_size(float value) { }

	[NativeMethod("GetLODCount")]
	// RVA: 0x8D69F24 Offset: 0x8D69F24 VA: 0x8D69F24
	public int get_lodCount() { }

	[NativeMethod("GetLastLODIsBillboard")]
	// RVA: 0x8D69F74 Offset: 0x8D69F74 VA: 0x8D69F74
	public bool get_lastLODBillboard() { }

	[NativeMethod("SetLastLODIsBillboard")]
	// RVA: 0x8D69FC4 Offset: 0x8D69FC4 VA: 0x8D69FC4
	public void set_lastLODBillboard(bool value) { }

	// RVA: 0x8D6A028 Offset: 0x8D6A028 VA: 0x8D6A028
	public LODFadeMode get_fadeMode() { }

	// RVA: 0x8D6A078 Offset: 0x8D6A078 VA: 0x8D6A078
	public void set_fadeMode(LODFadeMode value) { }

	// RVA: 0x8D6A0DC Offset: 0x8D6A0DC VA: 0x8D6A0DC
	public bool get_animateCrossFading() { }

	// RVA: 0x8D6A12C Offset: 0x8D6A12C VA: 0x8D6A12C
	public void set_animateCrossFading(bool value) { }

	// RVA: 0x8D6A190 Offset: 0x8D6A190 VA: 0x8D6A190
	public bool get_enabled() { }

	// RVA: 0x8D6A1E0 Offset: 0x8D6A1E0 VA: 0x8D6A1E0
	public void set_enabled(bool value) { }

	[FreeFunction("UpdateLODGroupBoundingBox", HasExplicitThis = true)]
	// RVA: 0x8D6A244 Offset: 0x8D6A244 VA: 0x8D6A244
	public void RecalculateBounds() { }

	[FreeFunction("GetLODs_Binding", HasExplicitThis = true)]
	// RVA: 0x8D6A294 Offset: 0x8D6A294 VA: 0x8D6A294
	public LOD[] GetLODs() { }

	[Obsolete("Use SetLODs instead.")]
	// RVA: 0x8D6A2E4 Offset: 0x8D6A2E4 VA: 0x8D6A2E4
	public void SetLODS(LOD[] lods) { }

	[FreeFunction("SetLODs_Binding", HasExplicitThis = true)]
	// RVA: 0x8D6A348 Offset: 0x8D6A348 VA: 0x8D6A348
	public void SetLODs(LOD[] lods) { }

	[FreeFunction("ForceLODLevel", HasExplicitThis = true)]
	// RVA: 0x8D6A3AC Offset: 0x8D6A3AC VA: 0x8D6A3AC
	public void ForceLOD(int index) { }

	// RVA: 0x8D6A410 Offset: 0x8D6A410 VA: 0x8D6A410
	public static float get_crossFadeAnimationDuration() { }

	// RVA: 0x8D6A450 Offset: 0x8D6A450 VA: 0x8D6A450
	public static void set_crossFadeAnimationDuration(float value) { }

	// RVA: 0x8D6A4A4 Offset: 0x8D6A4A4 VA: 0x8D6A4A4
	internal Vector3 get_worldReferencePoint() { }

	// RVA: 0x8D6A56C Offset: 0x8D6A56C VA: 0x8D6A56C
	public void .ctor() { }

	// RVA: 0x8D69D34 Offset: 0x8D69D34 VA: 0x8D69D34
	private void get_localReferencePoint_Injected(out Vector3 ret) { }

	// RVA: 0x8D69E0C Offset: 0x8D69E0C VA: 0x8D69E0C
	private void set_localReferencePoint_Injected(ref Vector3 value) { }

	// RVA: 0x8D6A508 Offset: 0x8D6A508 VA: 0x8D6A508
	private void get_worldReferencePoint_Injected(out Vector3 ret) { }
}
