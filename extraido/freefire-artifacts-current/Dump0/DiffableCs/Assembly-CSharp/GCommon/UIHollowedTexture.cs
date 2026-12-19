// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[AddComponentMenu("Hollowed Texture")]
[ExecuteInEditMode]
public class UIHollowedTexture : UITexture // TypeDefIndex: 39376
{

	// Fields
	[Range(1, 20)]
	[HideInInspector]
	[SerializeField]
	protected int mRow; // 0x224
	[Range(1, 20)]
	[SerializeField]
	[HideInInspector]
	protected int mCloumn; // 0x228
	[HideInInspector]
	[SerializeField]
	protected List<int> mHollowIndex; // 0x230
	private int alpahIndex; // 0x238
	private float alphaVaule; // 0x23C
	private float alphaTime; // 0x240

	// Methods

	// RVA: 0x72EB454 Offset: 0x72EB454 VA: 0x72EB454
	public void SetRowAndCloumn(int row, int cloumn) { }

	// RVA: 0x72EB4BC Offset: 0x72EB4BC VA: 0x72EB4BC
	public void SetHollowedIndexs(List<int> indexs) { }

	// RVA: 0x72EB554 Offset: 0x72EB554 VA: 0x72EB554
	public void PlayHollowedAlphaTween(int alpahIndex, float alphaTime = 1) { }

	// RVA: 0x72EB5A4 Offset: 0x72EB5A4 VA: 0x72EB5A4
	private void Update() { }

	// RVA: 0x72EB634 Offset: 0x72EB634 VA: 0x72EB634 Slot: 56
	protected override void SimpleFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x72EBA90 Offset: 0x72EBA90 VA: 0x72EBA90
	public void .ctor() { }
}
