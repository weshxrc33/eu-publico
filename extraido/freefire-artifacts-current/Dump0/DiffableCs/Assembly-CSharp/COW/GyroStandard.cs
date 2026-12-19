// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GyroStandard : MonoBehaviour // TypeDefIndex: 16849
{

	// Fields
	[SerializeField]
	private float width; // 0x20
	[SerializeField]
	private float height; // 0x24

	// Properties
	public float Width { get; set; }
	public float Height { get; set; }
	public float ScaledWidth { get; }
	public float ScaledHeight { get; }
	public Vector3 TopLeft { get; }
	public Vector3 TopRight { get; }
	public Vector3 BottomRight { get; }
	public Vector3 BottomLeft { get; }

	// Methods

	// RVA: 0x1F68EB4 Offset: 0x1F68EB4 VA: 0x1F68EB4
	public float get_Width() { }

	// RVA: 0x1F68F14 Offset: 0x1F68F14 VA: 0x1F68F14
	public void set_Width(float value) { }

	// RVA: 0x1F68F88 Offset: 0x1F68F88 VA: 0x1F68F88
	public float get_Height() { }

	// RVA: 0x1F68FE8 Offset: 0x1F68FE8 VA: 0x1F68FE8
	public void set_Height(float value) { }

	// RVA: 0x1F6905C Offset: 0x1F6905C VA: 0x1F6905C
	public float get_ScaledWidth() { }

	// RVA: 0x1F690D0 Offset: 0x1F690D0 VA: 0x1F690D0
	public float get_ScaledHeight() { }

	// RVA: 0x1F69144 Offset: 0x1F69144 VA: 0x1F69144
	public Vector3 get_TopLeft() { }

	// RVA: 0x1F69238 Offset: 0x1F69238 VA: 0x1F69238
	public Vector3 get_TopRight() { }

	// RVA: 0x1F6932C Offset: 0x1F6932C VA: 0x1F6932C
	public Vector3 get_BottomRight() { }

	// RVA: 0x1F69420 Offset: 0x1F69420 VA: 0x1F69420
	public Vector3 get_BottomLeft() { }

	// RVA: 0x1F69514 Offset: 0x1F69514 VA: 0x1F69514
	private void OnDrawGizmos() { }

	[ContextMenu("ResetCamera")]
	// RVA: 0x1F6968C Offset: 0x1F6968C VA: 0x1F6968C
	public void ResetStandard() { }

	// RVA: 0x1F69724 Offset: 0x1F69724 VA: 0x1F69724
	public void .ctor() { }
}
