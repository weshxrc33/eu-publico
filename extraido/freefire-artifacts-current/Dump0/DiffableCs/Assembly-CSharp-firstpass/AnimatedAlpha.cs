// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
public class AnimatedAlpha : MonoBehaviour, IAddComponentCallback, IAnimatedAlpha // TypeDefIndex: 41669
{

	// Fields
	public static float MinDelta; // 0x0
	[Range(0, 1)]
	public float alpha; // 0x20
	private UIWidget mWidget; // 0x28
	private UIPanel mPanel; // 0x30

	// Properties
	public float Alpha { get; set; }

	// Methods

	// RVA: 0x14E2824 Offset: 0x14E2824 VA: 0x14E2824 Slot: 5
	public float get_Alpha() { }

	// RVA: 0x14E282C Offset: 0x14E282C VA: 0x14E282C Slot: 6
	public void set_Alpha(float value) { }

	// RVA: 0x14E2834 Offset: 0x14E2834 VA: 0x14E2834
	private void OnEnable() { }

	// RVA: 0x14E2A00 Offset: 0x14E2A00 VA: 0x14E2A00
	private void LateUpdate() { }

	// RVA: 0x14E2BD4 Offset: 0x14E2BD4 VA: 0x14E2BD4 Slot: 4
	public void OnAddComponent() { }

	// RVA: 0x14E2CE8 Offset: 0x14E2CE8 VA: 0x14E2CE8
	public void .ctor() { }
}
