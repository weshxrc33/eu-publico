// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class UIRollTexture : UITexture // TypeDefIndex: 41804
{

	// Fields
	[SerializeField]
	private float m_RollValue; // 0x224
	[SerializeField]
	private UIRollTexture.Forward m_RollForward; // 0x228
	[SerializeField]
	private int m_Col; // 0x22C
	[SerializeField]
	private int m_Row; // 0x230
	private float mUvHeight; // 0x234
	private float mUvWidth; // 0x238

	// Properties
	public float RollValue { set; }
	public UIRollTexture.Forward RollForward { set; }
	public int Col { set; }
	public int Row { set; }
	public override UIBasicSprite.Type type { get; set; }

	// Methods

	// RVA: 0x13F0E38 Offset: 0x13F0E38 VA: 0x13F0E38
	public void set_RollValue(float value) { }

	// RVA: 0x13F0E84 Offset: 0x13F0E84 VA: 0x13F0E84
	public void set_RollForward(UIRollTexture.Forward value) { }

	// RVA: 0x13F0ED0 Offset: 0x13F0ED0 VA: 0x13F0ED0
	public void set_Col(int value) { }

	// RVA: 0x13F0F40 Offset: 0x13F0F40 VA: 0x13F0F40
	public void set_Row(int value) { }

	// RVA: 0x13F0FB0 Offset: 0x13F0FB0 VA: 0x13F0FB0 Slot: 52
	public override UIBasicSprite.Type get_type() { }

	// RVA: 0x13F0FB8 Offset: 0x13F0FB8 VA: 0x13F0FB8 Slot: 53
	public override void set_type(UIBasicSprite.Type value) { }

	// RVA: 0x13F0FC4 Offset: 0x13F0FC4 VA: 0x13F0FC4 Slot: 23
	protected override void Awake() { }

	// RVA: 0x13F1114 Offset: 0x13F1114 VA: 0x13F1114 Slot: 51
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x13F1514 Offset: 0x13F1514 VA: 0x13F1514
	private void Fill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, float x1, float x2, float y1, float y2, Rect rect, float scaleX, float scaleY, int index, int total_count, float ratio1 = 0, float ratio2 = 1) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x13F1900 Offset: 0x13F1900 VA: 0x13F1900
	private void AddVertexColours(BetterList<Color> cols, ref Color color, int x, int y, float ratio1, float ratio2) { }

	// RVA: 0x13F1B50 Offset: 0x13F1B50 VA: 0x13F1B50
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Forward // TypeDefIndex: 41803
{

	// Fields
	public int value__; // 0x0
	public const UIRollTexture.Forward LeftRight = 0;
	public const UIRollTexture.Forward BottomTop = 1;
}
