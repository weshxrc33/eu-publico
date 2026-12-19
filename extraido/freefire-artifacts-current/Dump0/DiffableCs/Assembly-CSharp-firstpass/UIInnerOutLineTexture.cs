// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/NGUI InnerOutLineTexture")]
public class UIInnerOutLineTexture : UITexture, IInnerOutLine // TypeDefIndex: 41779
{

	// Fields
	[HideInInspector]
	[SerializeField]
	private Color mLineColor; // 0x224
	[SerializeField]
	[HideInInspector]
	private float mLineWidth; // 0x234
	[SerializeField]
	[HideInInspector]
	private bool mIsOut; // 0x238
	private Material mCurLineMat; // 0x240

	// Properties
	public override UIBasicSprite.BlendType ColorOverlay { get; set; }

	// Methods

	// RVA: 0x1520E10 Offset: 0x1520E10 VA: 0x1520E10 Slot: 57
	public override UIBasicSprite.BlendType get_ColorOverlay() { }

	// RVA: 0x1520E18 Offset: 0x1520E18 VA: 0x1520E18 Slot: 58
	public override void set_ColorOverlay(UIBasicSprite.BlendType value) { }

	// RVA: 0x1520E74 Offset: 0x1520E74 VA: 0x1520E74 Slot: 60
	public void EnableInnerOutLine(bool enable) { }

	// RVA: 0x1520EB8 Offset: 0x1520EB8 VA: 0x1520EB8 Slot: 59
	public override void OnColorOverLayChange(bool ignoreNormal = false) { }

	// RVA: 0x1521120 Offset: 0x1521120 VA: 0x1521120
	public void .ctor() { }
}
