// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/NGUI Star Sprite")]
public class UIStarSprite : UISprite // TypeDefIndex: 41811
{

	// Fields
	public int PointsCount; // 0x218
	public float[] NormalizedValue; // 0x220

	// Methods

	// RVA: 0x13F8A7C Offset: 0x13F8A7C VA: 0x13F8A7C Slot: 51
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x13F908C Offset: 0x13F908C VA: 0x13F908C
	private void AddVertex(int index, Vector4 u, Vector4 v, BetterList<Vector3> verts, BetterList<Vector2> uvs) { }

	// RVA: 0x13F9070 Offset: 0x13F9070 VA: 0x13F9070
	private Vector2 MapFromNormalizedVector(Vector4 vec, Vector2 normalized) { }

	// RVA: 0x13F9250 Offset: 0x13F9250 VA: 0x13F9250
	public void .ctor() { }
}
