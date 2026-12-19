// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_TextureController : UIHUDUGC_WidgetBaseController // TypeDefIndex: 19678
{

	// Fields
	private UGCHudTextureRepItem m_TextureCmpt; // 0xB0
	private UGCTexture m_TextureRes; // 0xB8
	private string m_CurrentTextureName; // 0xC0
	private UGCResource.OnUGCResourceChanged m_OnTextureReloaded; // 0xC8

	// Properties
	protected virtual bool UsesTextureResource { get; }

	// Methods

	// RVA: 0x2CBDEE8 Offset: 0x2CBDEE8 VA: 0x2CBDEE8 Slot: 34
	protected virtual bool get_UsesTextureResource() { }

	// RVA: 0x2CBDF48 Offset: 0x2CBDF48 VA: 0x2CBDF48 Slot: 6
	protected override void InitEntityData() { }

	// RVA: 0x2CBE64C Offset: 0x2CBE64C VA: 0x2CBE64C Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x2CBE6FC Offset: 0x2CBE6FC VA: 0x2CBE6FC
	private void ReleaseTextureRes() { }

	// RVA: 0x2CBE7D4 Offset: 0x2CBE7D4 VA: 0x2CBE7D4
	private void OnTextureReloaded(UGCResource res) { }

	// RVA: 0x2CBE8F4 Offset: 0x2CBE8F4 VA: 0x2CBE8F4
	private void ApplyTexture(Texture2D tex, string textureName, bool isReloaded) { }

	// RVA: 0x2CBEBE8 Offset: 0x2CBEBE8 VA: 0x2CBEBE8 Slot: 17
	protected override void RefreshWidgetInfo() { }

	// RVA: 0x2CBEE10 Offset: 0x2CBEE10 VA: 0x2CBEE10
	private void OnTextureChanged(string cur) { }

	// RVA: 0x2CBF058 Offset: 0x2CBF058 VA: 0x2CBF058
	private void OnShaderChanged(string cur) { }

	// RVA: 0x2CBF26C Offset: 0x2CBF26C VA: 0x2CBF26C
	private void OnUVRectXYChanged(Vector2 cur) { }

	// RVA: 0x2CBF438 Offset: 0x2CBF438 VA: 0x2CBF438
	private void OnUVRectWHChanged(Vector2 cur) { }

	// RVA: 0x2CBF604 Offset: 0x2CBF604 VA: 0x2CBF604
	private void OnFillTypeChanged(int cur) { }

	// RVA: 0x2CBF78C Offset: 0x2CBF78C VA: 0x2CBF78C
	private void OnBorderLRChanged(Vector2 cur) { }

	// RVA: 0x2CBF9B4 Offset: 0x2CBF9B4 VA: 0x2CBF9B4
	private void OnBorderTBChanged(Vector2 cur) { }

	// RVA: 0x2CBFBDC Offset: 0x2CBFBDC VA: 0x2CBFBDC
	private void OnCenterInvisibleChanged(bool cur) { }

	// RVA: 0x2CBFD88 Offset: 0x2CBFD88 VA: 0x2CBFD88
	private void OnFillDirChanged(int cur) { }

	// RVA: 0x2CBFEF4 Offset: 0x2CBFEF4 VA: 0x2CBFEF4
	private void OnFillAmountChanged(float cur) { }

	// RVA: 0x2CC0070 Offset: 0x2CC0070 VA: 0x2CC0070
	private void OnInvertFillChanged(bool cur) { }

	// RVA: 0x2CC01DC Offset: 0x2CC01DC VA: 0x2CC01DC
	private void OnFlipChanged(int cur) { }

	// RVA: 0x2CC0348 Offset: 0x2CC0348 VA: 0x2CC0348
	private void OnGradientChanged(int cur) { }

	// RVA: 0x2CC04B4 Offset: 0x2CC04B4 VA: 0x2CC04B4
	private void OnGradientTopChanged(int cur) { }

	// RVA: 0x2CC067C Offset: 0x2CC067C VA: 0x2CC067C
	private void OnGradientBottomChanged(int cur) { }

	// RVA: 0x2CC0844 Offset: 0x2CC0844 VA: 0x2CC0844
	public void OnGradientTopAlphaChanged(float cur) { }

	// RVA: 0x2CC0A3C Offset: 0x2CC0A3C VA: 0x2CC0A3C
	public void OnGradientBottomAlphaChanged(float cur) { }

	// RVA: 0x2CC0C3C Offset: 0x2CC0C3C VA: 0x2CC0C3C Slot: 25
	public override void RefreshAlpha() { }

	// RVA: 0x2CC0CCC Offset: 0x2CC0CCC VA: 0x2CC0CCC
	public void .ctor() { }

	// RVA: 0x2CC0D30 Offset: 0x2CC0D30 VA: 0x2CC0D30
	public void <>iFixBaseProxy_InitEntityData() { }

	// RVA: 0x2CC0D38 Offset: 0x2CC0D38 VA: 0x2CC0D38
	public void <>iFixBaseProxy_RefreshWidgetInfo() { }

	// RVA: 0x2CC0D40 Offset: 0x2CC0D40 VA: 0x2CC0D40
	public void <>iFixBaseProxy_RefreshAlpha() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 19677
{

	// Fields
	public UIHUDUGC_TextureController <>4__this; // 0x10
	public string cur; // 0x18

	// Methods

	// RVA: 0x2CC0C34 Offset: 0x2CC0C34 VA: 0x2CC0C34
	public void .ctor() { }

	// RVA: 0x2CC0D48 Offset: 0x2CC0D48 VA: 0x2CC0D48
	internal void <OnTextureChanged>b__0(bool succ, Texture2D tex, UGCTexture resObj) { }
}
