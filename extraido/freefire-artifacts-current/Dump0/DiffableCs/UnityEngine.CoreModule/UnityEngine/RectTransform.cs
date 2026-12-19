// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeClass("UI::RectTransform")]
[NativeHeader("Runtime/Transform/RectTransform.h")]
public sealed class RectTransform : Transform // TypeDefIndex: 42490
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static RectTransform.ReapplyDrivenProperties reapplyDrivenProperties; // 0x0

	// Properties
	public Rect rect { get; }
	public Vector2 anchorMin { get; set; }
	public Vector2 anchorMax { get; set; }
	public Vector2 anchoredPosition { get; set; }
	public Vector2 sizeDelta { get; set; }
	public Vector2 pivot { get; set; }
	public Vector3 anchoredPosition3D { get; set; }
	public Vector2 offsetMin { get; set; }
	public Vector2 offsetMax { get; set; }
	public Object drivenByObject { get; set; }
	internal DrivenTransformProperties drivenProperties { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8DA7910 Offset: 0x8DA7910 VA: 0x8DA7910
	public static void add_reapplyDrivenProperties(RectTransform.ReapplyDrivenProperties value) { }

	[CompilerGenerated]
	// RVA: 0x8DA79D0 Offset: 0x8DA79D0 VA: 0x8DA79D0
	public static void remove_reapplyDrivenProperties(RectTransform.ReapplyDrivenProperties value) { }

	// RVA: 0x8DA7A90 Offset: 0x8DA7A90 VA: 0x8DA7A90
	public Rect get_rect() { }

	// RVA: 0x8DA7B54 Offset: 0x8DA7B54 VA: 0x8DA7B54
	public Vector2 get_anchorMin() { }

	// RVA: 0x8DA7C14 Offset: 0x8DA7C14 VA: 0x8DA7C14
	public void set_anchorMin(Vector2 value) { }

	// RVA: 0x8DA7CE8 Offset: 0x8DA7CE8 VA: 0x8DA7CE8
	public Vector2 get_anchorMax() { }

	// RVA: 0x8DA7DA8 Offset: 0x8DA7DA8 VA: 0x8DA7DA8
	public void set_anchorMax(Vector2 value) { }

	// RVA: 0x8DA7E7C Offset: 0x8DA7E7C VA: 0x8DA7E7C
	public Vector2 get_anchoredPosition() { }

	// RVA: 0x8DA7F3C Offset: 0x8DA7F3C VA: 0x8DA7F3C
	public void set_anchoredPosition(Vector2 value) { }

	// RVA: 0x8DA8010 Offset: 0x8DA8010 VA: 0x8DA8010
	public Vector2 get_sizeDelta() { }

	// RVA: 0x8DA80D0 Offset: 0x8DA80D0 VA: 0x8DA80D0
	public void set_sizeDelta(Vector2 value) { }

	// RVA: 0x8DA81A4 Offset: 0x8DA81A4 VA: 0x8DA81A4
	public Vector2 get_pivot() { }

	// RVA: 0x8DA8264 Offset: 0x8DA8264 VA: 0x8DA8264
	public void set_pivot(Vector2 value) { }

	// RVA: 0x8DA8338 Offset: 0x8DA8338 VA: 0x8DA8338
	public Vector3 get_anchoredPosition3D() { }

	// RVA: 0x8DA843C Offset: 0x8DA843C VA: 0x8DA843C
	public void set_anchoredPosition3D(Vector3 value) { }

	// RVA: 0x8DA857C Offset: 0x8DA857C VA: 0x8DA857C
	public Vector2 get_offsetMin() { }

	// RVA: 0x8DA8650 Offset: 0x8DA8650 VA: 0x8DA8650
	public void set_offsetMin(Vector2 value) { }

	// RVA: 0x8DA8890 Offset: 0x8DA8890 VA: 0x8DA8890
	public Vector2 get_offsetMax() { }

	// RVA: 0x8DA89AC Offset: 0x8DA89AC VA: 0x8DA89AC
	public void set_offsetMax(Vector2 value) { }

	// RVA: 0x8DA8BF4 Offset: 0x8DA8BF4 VA: 0x8DA8BF4
	public Object get_drivenByObject() { }

	// RVA: 0x8DA8C44 Offset: 0x8DA8C44 VA: 0x8DA8C44
	internal void set_drivenByObject(Object value) { }

	// RVA: 0x8DA8CA8 Offset: 0x8DA8CA8 VA: 0x8DA8CA8
	internal DrivenTransformProperties get_drivenProperties() { }

	// RVA: 0x8DA8CF8 Offset: 0x8DA8CF8 VA: 0x8DA8CF8
	internal void set_drivenProperties(DrivenTransformProperties value) { }

	[NativeMethod("UpdateIfTransformDispatchIsDirty")]
	// RVA: 0x8DA8D5C Offset: 0x8DA8D5C VA: 0x8DA8D5C
	public void ForceUpdateRectTransforms() { }

	// RVA: 0x8DA8DAC Offset: 0x8DA8DAC VA: 0x8DA8DAC
	public void GetLocalCorners(Vector3[] fourCornersArray) { }

	// RVA: 0x8DA8ED8 Offset: 0x8DA8ED8 VA: 0x8DA8ED8
	public void GetWorldCorners(Vector3[] fourCornersArray) { }

	// RVA: 0x8DA9148 Offset: 0x8DA9148 VA: 0x8DA9148
	public void SetInsetAndSizeFromParentEdge(RectTransform.Edge edge, float inset, float size) { }

	// RVA: 0x8DA9438 Offset: 0x8DA9438 VA: 0x8DA9438
	public void SetSizeWithCurrentAnchors(RectTransform.Axis axis, float size) { }

	[RequiredByNativeCode]
	// RVA: 0x8DA980C Offset: 0x8DA980C VA: 0x8DA980C
	internal static void SendReapplyDrivenProperties(RectTransform driven) { }

	// RVA: 0x8DA9888 Offset: 0x8DA9888 VA: 0x8DA9888
	internal Rect GetRectInParentSpace() { }

	// RVA: 0x8DA95FC Offset: 0x8DA95FC VA: 0x8DA95FC
	private Vector2 GetParentSize() { }

	// RVA: 0x8DA9CE0 Offset: 0x8DA9CE0 VA: 0x8DA9CE0
	public void .ctor() { }

	// RVA: 0x8DA7AF0 Offset: 0x8DA7AF0 VA: 0x8DA7AF0
	private void get_rect_Injected(out Rect ret) { }

	// RVA: 0x8DA7BB0 Offset: 0x8DA7BB0 VA: 0x8DA7BB0
	private void get_anchorMin_Injected(out Vector2 ret) { }

	// RVA: 0x8DA7C84 Offset: 0x8DA7C84 VA: 0x8DA7C84
	private void set_anchorMin_Injected(ref Vector2 value) { }

	// RVA: 0x8DA7D44 Offset: 0x8DA7D44 VA: 0x8DA7D44
	private void get_anchorMax_Injected(out Vector2 ret) { }

	// RVA: 0x8DA7E18 Offset: 0x8DA7E18 VA: 0x8DA7E18
	private void set_anchorMax_Injected(ref Vector2 value) { }

	// RVA: 0x8DA7ED8 Offset: 0x8DA7ED8 VA: 0x8DA7ED8
	private void get_anchoredPosition_Injected(out Vector2 ret) { }

	// RVA: 0x8DA7FAC Offset: 0x8DA7FAC VA: 0x8DA7FAC
	private void set_anchoredPosition_Injected(ref Vector2 value) { }

	// RVA: 0x8DA806C Offset: 0x8DA806C VA: 0x8DA806C
	private void get_sizeDelta_Injected(out Vector2 ret) { }

	// RVA: 0x8DA8140 Offset: 0x8DA8140 VA: 0x8DA8140
	private void set_sizeDelta_Injected(ref Vector2 value) { }

	// RVA: 0x8DA8200 Offset: 0x8DA8200 VA: 0x8DA8200
	private void get_pivot_Injected(out Vector2 ret) { }

	// RVA: 0x8DA82D4 Offset: 0x8DA82D4 VA: 0x8DA82D4
	private void set_pivot_Injected(ref Vector2 value) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public enum Edge // TypeDefIndex: 42487
{

	// Fields
	public int value__; // 0x0
	public const RectTransform.Edge Left = 0;
	public const RectTransform.Edge Right = 1;
	public const RectTransform.Edge Top = 2;
	public const RectTransform.Edge Bottom = 3;
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public enum Axis // TypeDefIndex: 42488
{

	// Fields
	public int value__; // 0x0
	public const RectTransform.Axis Horizontal = 0;
	public const RectTransform.Axis Vertical = 1;
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public sealed class ReapplyDrivenProperties : MulticastDelegate // TypeDefIndex: 42489
{

	// Methods

	// RVA: 0x8DA9E74 Offset: 0x8DA9E74 VA: 0x8DA9E74
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8DA9F28 Offset: 0x8DA9F28 VA: 0x8DA9F28 Slot: 13
	public virtual void Invoke(RectTransform driven);
}
