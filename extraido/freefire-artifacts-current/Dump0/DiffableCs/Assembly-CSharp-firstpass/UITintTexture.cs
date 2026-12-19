// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/NGUI TintTexture")]
[ExecuteInEditMode]
public class UITintTexture : UITexture, ITint // TypeDefIndex: 41819
{

	// Fields
	private const string TintShaderName = "BRMobile/ArtVFX/UIFX/Tint";
	private Material mCurTintMat; // 0x228

	// Properties
	public override UIBasicSprite.BlendType ColorOverlay { get; set; }

	// Methods

	// RVA: 0x13FE5D4 Offset: 0x13FE5D4 VA: 0x13FE5D4 Slot: 57
	public override UIBasicSprite.BlendType get_ColorOverlay() { }

	// RVA: 0x13FE5DC Offset: 0x13FE5DC VA: 0x13FE5DC Slot: 58
	public override void set_ColorOverlay(UIBasicSprite.BlendType value) { }

	// RVA: 0x13FE638 Offset: 0x13FE638 VA: 0x13FE638 Slot: 60
	public void EnableTint(bool enable) { }

	// RVA: 0x13FE67C Offset: 0x13FE67C VA: 0x13FE67C Slot: 59
	public override void OnColorOverLayChange(bool ignoreNormal = false) { }

	// RVA: 0x13FE7E8 Offset: 0x13FE7E8 VA: 0x13FE7E8
	public void .ctor() { }
}
