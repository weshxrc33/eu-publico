// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class UIRectCOWData // TypeDefIndex: 41663
{

	// Fields
	public static readonly UIRectCOWData Default; // 0x0
	public Vector4 drawRegion; // 0x10
	public UIRoot root; // 0x20
	public BetterList<UIRect> children; // 0x28
	public UIWidget.OnPostFillCallback onPostFill; // 0x30
	public UIDrawCall.OnRenderCallback onRender; // 0x38
	public UIWidget.HitCheck hitCheck; // 0x40
	public UIWidget.OnDimensionsChanged onChange; // 0x48
	public Action<int> spriteDestroyCallback; // 0x50
	public Action<int> spriteChangeCallback; // 0x58
	public string lastAsyncSetSpriteName; // 0x60
	public int customMatPMA; // 0x68
	public bool rootSet; // 0x6C

	// Methods

	// RVA: 0x14DD0E8 Offset: 0x14DD0E8 VA: 0x14DD0E8
	public UIRectCOWData Clone() { }

	// RVA: 0x14E2140 Offset: 0x14E2140 VA: 0x14E2140
	public void .ctor() { }

	// RVA: 0x14E215C Offset: 0x14E215C VA: 0x14E215C
	private static void .cctor() { }
}
