// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/NGUI Label")]
[ExecuteInEditMode]
public class UILabel : UIWidget // TypeDefIndex: 41798
{

	// Fields
	public UILabel.Crispness keepCrispWhenShrunk; // 0x168
	[SerializeField]
	[HideInInspector]
	private Font mTrueTypeFont; // 0x170
	[SerializeField]
	[HideInInspector]
	private UIFont mFont; // 0x178
	[Multiline(6)]
	[HideInInspector]
	[SerializeField]
	private string mText; // 0x180
	[HideInInspector]
	[SerializeField]
	private bool mMandatoryUppercase; // 0x188
	[HideInInspector]
	[Range(0, 99)]
	[SerializeField]
	private int mFontSize; // 0x18C
	[HideInInspector]
	[SerializeField]
	private FontStyle mFontStyle; // 0x190
	[SerializeField]
	[HideInInspector]
	public bool mIsUnderLine; // 0x194
	[SerializeField]
	[HideInInspector]
	private NGUIText.Alignment mAlignment; // 0x198
	[SerializeField]
	[HideInInspector]
	private NGUIText.AlignmentVertical mAlignmentVertical; // 0x19C
	[HideInInspector]
	[SerializeField]
	private bool mEncoding; // 0x1A0
	[HideInInspector]
	[SerializeField]
	private int mMaxLineCount; // 0x1A4
	[SerializeField]
	[HideInInspector]
	private UILabel.Effect mEffectStyle; // 0x1A8
	[HideInInspector]
	[SerializeField]
	private UILabel.Effect mEffectStyle2; // 0x1AC
	[HideInInspector]
	[SerializeField]
	private Color mEffectColor; // 0x1B0
	[HideInInspector]
	[SerializeField]
	private Color mEffectColor2; // 0x1C0
	[HideInInspector]
	[SerializeField]
	private NGUIText.SymbolStyle mSymbols; // 0x1D0
	[HideInInspector]
	[SerializeField]
	private Vector2 mEffectDistance; // 0x1D4
	[SerializeField]
	[HideInInspector]
	private Vector2 mEffectDistance2; // 0x1DC
	[HideInInspector]
	[SerializeField]
	private UILabel.Overflow mOverflow; // 0x1E4
	[HideInInspector]
	[SerializeField]
	private bool mLineWrap; // 0x1E8
	[HideInInspector]
	[SerializeField]
	private bool mScrollOnlyOnce; // 0x1E9
	[HideInInspector]
	[SerializeField]
	private Material mMaterial; // 0x1F0
	[HideInInspector]
	[SerializeField]
	private bool mSelfAdaptToAutoScroll; // 0x1F8
	private bool mKeepAutoScrollOriginClip; // 0x1F9
	[HideInInspector]
	[SerializeField]
	private NGUIText.GradientType mGradientType; // 0x1FC
	[SerializeField]
	[HideInInspector]
	private bool mApplyGradient; // 0x200
	[SerializeField]
	[HideInInspector]
	private Color mGradientTop; // 0x204
	[HideInInspector]
	[SerializeField]
	private Color mGradientBottom; // 0x214
	[HideInInspector]
	[SerializeField]
	private Color mGradientMiddle; // 0x224
	[HideInInspector]
	[SerializeField]
	[Range(0.01, 0.99)]
	private float mGradientMidPos; // 0x234
	[HideInInspector]
	[SerializeField]
	private int mSpacingX; // 0x238
	[HideInInspector]
	[SerializeField]
	private int mSpacingY; // 0x23C
	[HideInInspector]
	[SerializeField]
	private bool mUseFloatSpacing; // 0x240
	[SerializeField]
	[HideInInspector]
	private float mFloatSpacingX; // 0x244
	[HideInInspector]
	[SerializeField]
	private float mFloatSpacingY; // 0x248
	[HideInInspector]
	[SerializeField]
	private bool mOverflowEllipsis; // 0x24C
	[HideInInspector]
	[SerializeField]
	private int mOverflowWidth; // 0x250
	[HideInInspector]
	[SerializeField]
	private UILabel.Modifier mModifier; // 0x254
	[HideInInspector]
	[SerializeField]
	private float mScrollSpeed; // 0x258
	[HideInInspector]
	[SerializeField]
	private float mScrollPauseTime; // 0x25C
	[SerializeField]
	[HideInInspector]
	private float mScrollFadeTime; // 0x260
	[SerializeField]
	[HideInInspector]
	private UIWidget mMask; // 0x268
	[SerializeField]
	[HideInInspector]
	private bool mShrinkToFit; // 0x270
	[HideInInspector]
	[SerializeField]
	private int mMaxLineWidth; // 0x274
	[HideInInspector]
	[SerializeField]
	private int mMaxLineHeight; // 0x278
	[SerializeField]
	[HideInInspector]
	private float mLineWidth; // 0x27C
	[SerializeField]
	[HideInInspector]
	private bool mMultiline; // 0x280
	[SerializeField]
	[HideInInspector]
	public bool mNeedDoLoc; // 0x281
	[SerializeField]
	[HideInInspector]
	public static Type LocComponentType; // 0x0
	[HideInInspector]
	[SerializeField]
	private bool m_UseCustomFontSizeInText; // 0x282
	[HideInInspector]
	[SerializeField]
	private bool m_UseSpriteInText; // 0x283
	[HideInInspector]
	[SerializeField]
	private bool m_SpriteResize; // 0x284
	[HideInInspector]
	[SerializeField]
	private bool m_SymbolFollowGradient; // 0x285
	[SerializeField]
	[HideInInspector]
	private NGUIText.SpriteTexAlignment m_SpriteInTextAlignment; // 0x288
	[HideInInspector]
	[SerializeField]
	private NGUIText.SpriteTexAlignment m_CustomFontSizeTextInTextAlignment; // 0x28C
	[HideInInspector]
	[SerializeField]
	private bool m_HasSpriteInText; // 0x290
	[HideInInspector]
	[SerializeField]
	private UIAtlas m_Atlas; // 0x298
	[HideInInspector]
	[SerializeField]
	private List<BMSymbol> m_Symbols; // 0x2A0
	private Font mActiveTTF; // 0x2A8
	private float mDensity; // 0x2B0
	private bool mShouldBeProcessed; // 0x2B4
	private string mProcessedText; // 0x2B8
	private bool mPremultiply; // 0x2C0
	private Vector2 mCalculatedSize; // 0x2C4
	private float mScale; // 0x2CC
	private int mFinalFontSize; // 0x2D0
	private int mLastWidth; // 0x2D4
	private int mLastHeight; // 0x2D8
	private int mOriginalWidth; // 0x2DC
	private float mOriginalPosX; // 0x2E0
	private float mShrinkToAutoScrollMinScale; // 0x2E4
	private bool mProcessingShrinkToAutoScroll; // 0x2E8
	private UIPanel mScrollPanel; // 0x2F0
	private UIPanel mMaskPanel; // 0x2F8
	private bool mIsArabic; // 0x300
	private bool mIsSpecialEllipse; // 0x301
	private bool mFixArabicNoRegion; // 0x302
	public static bool IsMiddleEastRegion; // 0x8
	public UILabel.DeformationType mDeformationType; // 0x304
	public float mCurveAmountOrRadius; // 0x308
	public float mCylinderForwardRad; // 0x30C
	private bool mNeedShape; // 0x310
	private HarfBuzz.Lang mshapeLang; // 0x314
	private UITexture m_SpritesTexture; // 0x318
	private BetterList<string> m_currTextSymbols; // 0x320
	private static string m_lowerString; // 0x10
	private static string m_upperString; // 0x18
	public static UILabel.ModifierFunc RTLFix; // 0x20
	[HideInInspector]
	public static int TopMargin; // 0x28
	private bool m_overSize; // 0x328
	private float mAutoScrollPanelHeightRatio; // 0x32C
	private List<UILabel.LabelSpriteInfo> s_tempInfos; // 0x330
	private bool isEastern; // 0x338
	private Action<int> m_CallBack; // 0x340
	public Action onFinishScrollCB; // 0x348
	private float mTextLength; // 0x350
	private float mTextHeight; // 0x354
	private bool m_CalProcessText; // 0x358
	private Action<int> m_LabelDestoryCallBack; // 0x360
	private Action<int> m_LabelChangeCallBack; // 0x368
	public UILabel.ModifierFunc customModifier; // 0x370
	private static BetterList<UILabel> mList; // 0x30
	private static Dictionary<Font, int> mFontUsage; // 0x38
	private int mAsyncGlyphInitializationDepth; // 0x378
	public static bool FontChangedFlag; // 0x40
	public static bool FontChangedFlagToPreCull; // 0x41
	public static List<Font> LastFrameChangedFontList; // 0x48
	private static bool mTexRebuildAdded; // 0x50
	private static BetterList<Vector3> mTempVerts; // 0x58
	private static BetterList<int> mTempIndices; // 0x60

	// Properties
	public bool enableCheckSymbols { set; }
	public UIPanel ScrollPanel { get; }
	public UIPanel MaskPanel { get; }
	public UIWidget Mask { get; }
	public float scrollSpeed { get; set; }
	public float scrollPauseTime { get; set; }
	public bool IsArabic { get; set; }
	public bool IsSpeicalEllipse { get; set; }
	public bool FixArabicNoRegion { get; set; }
	public bool NeedShape { get; set; }
	public HarfBuzz.Lang ShapeLang { get; set; }
	public int originWidth { get; }
	public int finalFontSize { get; }
	public int MaxLineWidth { get; set; }
	private bool shouldBeProcessed { get; set; }
	public override bool isAnchoredHorizontally { get; }
	public override bool isAnchoredVertically { get; }
	public override Material material { get; set; }
	[Obsolete("Use UILabel.bitmapFont instead")]
	public UIFont font { get; set; }
	public UIFont bitmapFont { get; set; }
	public Font trueTypeFont { get; set; }
	public Object ambigiousFont { get; set; }
	public string text { get; set; }
	public int defaultFontSize { get; }
	public int fontSize { get; set; }
	public FontStyle fontStyle { get; set; }
	public NGUIText.Alignment alignment { get; set; }
	public NGUIText.AlignmentVertical alignmentVertical { get; set; }
	public bool isUnderLine { get; set; }
	public bool applyGradient { get; set; }
	public NGUIText.GradientType GradientType { get; set; }
	public Color gradientTop { get; set; }
	public Color GradientMiddle { get; set; }
	public Color gradientBottom { get; set; }
	public float gradientMidPos { get; set; }
	public int spacingX { get; set; }
	public int spacingY { get; set; }
	public bool useFloatSpacing { get; set; }
	public float floatSpacingX { get; set; }
	public float floatSpacingY { get; set; }
	public float effectiveSpacingY { get; }
	public float effectiveSpacingX { get; }
	public bool overflowEllipsis { get; set; }
	public bool changeToAutoScroll { get; set; }
	public bool keepAutoScrollOriginClip { get; }
	public float AutoScrollPanelHeightRatio { get; set; }
	public int overflowWidth { get; set; }
	private bool keepCrisp { get; }
	public bool supportEncoding { get; set; }
	public NGUIText.SymbolStyle symbolStyle { get; set; }
	public UILabel.Overflow overflowMethod { get; set; }
	public bool lineWrap { get; set; }
	[Obsolete("Use 'width' instead")]
	public int lineWidth { get; set; }
	[Obsolete("Use 'height' instead")]
	public int lineHeight { get; set; }
	public bool multiLine { get; set; }
	public override Vector4 drawingDimensions { get; }
	public int maxLineCount { get; set; }
	public UILabel.Effect effectStyle { get; set; }
	public UILabel.Effect effectStyle2 { get; set; }
	public Color effectColor { get; set; }
	public Color effectColor2 { get; set; }
	public Vector2 effectDistance { get; set; }
	public Vector2 effectDistance2 { get; set; }
	[Obsolete("Use 'overflowMethod == UILabel.Overflow.ShrinkContent' instead")]
	public bool shrinkToFit { get; set; }
	public string processedText { get; }
	public Vector2 printedSize { get; }
	public override Vector2 localSize { get; }
	private bool isValid { get; }
	public UILabel.Modifier modifier { get; set; }
	public string printedText { get; }
	public bool useCustomFontSizeInText { get; set; }
	public NGUIText.SpriteTexAlignment spriteInTextAlignment { get; set; }
	public NGUIText.SpriteTexAlignment customFontSizeTextInTextAlignment { get; set; }
	public bool useSpriteInText { get; set; }
	public bool spriteResize { get; set; }
	public bool symbolFollowGradient { get; set; }
	public bool hasSpriteInText { get; set; }
	public UIAtlas atlas { get; set; }
	public Texture2D texture { get; }
	public UITexture SpriteTexture { get; }
	public List<BMSymbol> symbols { get; }

	// Methods

	// RVA: 0x1529A44 Offset: 0x1529A44 VA: 0x1529A44
	public void set_enableCheckSymbols(bool value) { }

	// RVA: 0x1529B28 Offset: 0x1529B28 VA: 0x1529B28
	public UIPanel get_ScrollPanel() { }

	// RVA: 0x1529B30 Offset: 0x1529B30 VA: 0x1529B30
	public UIPanel get_MaskPanel() { }

	// RVA: 0x1529B38 Offset: 0x1529B38 VA: 0x1529B38
	public UIWidget get_Mask() { }

	// RVA: 0x1529B40 Offset: 0x1529B40 VA: 0x1529B40
	public float get_scrollSpeed() { }

	// RVA: 0x1529B48 Offset: 0x1529B48 VA: 0x1529B48
	public void set_scrollSpeed(float value) { }

	// RVA: 0x1529B50 Offset: 0x1529B50 VA: 0x1529B50
	public float get_scrollPauseTime() { }

	// RVA: 0x1529B58 Offset: 0x1529B58 VA: 0x1529B58
	public void set_scrollPauseTime(float value) { }

	// RVA: 0x1529B60 Offset: 0x1529B60 VA: 0x1529B60
	public bool get_IsArabic() { }

	// RVA: 0x1529B68 Offset: 0x1529B68 VA: 0x1529B68
	public void set_IsArabic(bool value) { }

	// RVA: 0x1529B70 Offset: 0x1529B70 VA: 0x1529B70
	public bool get_IsSpeicalEllipse() { }

	// RVA: 0x1529B78 Offset: 0x1529B78 VA: 0x1529B78
	public void set_IsSpeicalEllipse(bool value) { }

	// RVA: 0x1529B80 Offset: 0x1529B80 VA: 0x1529B80
	public bool get_FixArabicNoRegion() { }

	// RVA: 0x1529B88 Offset: 0x1529B88 VA: 0x1529B88
	public void set_FixArabicNoRegion(bool value) { }

	// RVA: 0x1529B90 Offset: 0x1529B90 VA: 0x1529B90
	public bool get_NeedShape() { }

	// RVA: 0x1529B98 Offset: 0x1529B98 VA: 0x1529B98
	public void set_NeedShape(bool value) { }

	// RVA: 0x1529BA0 Offset: 0x1529BA0 VA: 0x1529BA0
	public HarfBuzz.Lang get_ShapeLang() { }

	// RVA: 0x1529BA8 Offset: 0x1529BA8 VA: 0x1529BA8
	public void set_ShapeLang(HarfBuzz.Lang value) { }

	// RVA: 0x1529BB0 Offset: 0x1529BB0 VA: 0x1529BB0
	public int get_originWidth() { }

	// RVA: 0x1529BB8 Offset: 0x1529BB8 VA: 0x1529BB8
	public int get_finalFontSize() { }

	// RVA: 0x1529EF8 Offset: 0x1529EF8 VA: 0x1529EF8
	public int get_MaxLineWidth() { }

	// RVA: 0x1529F00 Offset: 0x1529F00 VA: 0x1529F00
	public void set_MaxLineWidth(int value) { }

	// RVA: 0x1529F08 Offset: 0x1529F08 VA: 0x1529F08
	private bool get_shouldBeProcessed() { }

	// RVA: 0x1529FCC Offset: 0x1529FCC VA: 0x1529FCC
	private void set_shouldBeProcessed(bool value) { }

	// RVA: 0x1529FE8 Offset: 0x1529FE8 VA: 0x1529FE8 Slot: 8
	public override bool get_isAnchoredHorizontally() { }

	// RVA: 0x152A030 Offset: 0x152A030 VA: 0x152A030
	private void CheckNeedClearLabelAtlasInfo(UIAtlas oldAtlas) { }

	// RVA: 0x152A15C Offset: 0x152A15C VA: 0x152A15C
	public void SetLabelDestoryCallBack(Action<int> callBack) { }

	// RVA: 0x152A168 Offset: 0x152A168 VA: 0x152A168
	public void SetLabelChangeCallBack(Action<int> callBack) { }

	// RVA: 0x152A174 Offset: 0x152A174 VA: 0x152A174
	private void OnDestroy() { }

	// RVA: 0x152A27C Offset: 0x152A27C VA: 0x152A27C
	public void RegisterCallback(Action<int> callback) { }

	// RVA: 0x152A288 Offset: 0x152A288 VA: 0x152A288
	public void ClearCallback() { }

	// RVA: 0x152A298 Offset: 0x152A298 VA: 0x152A298 Slot: 9
	public override bool get_isAnchoredVertically() { }

	// RVA: 0x152A2EC Offset: 0x152A2EC VA: 0x152A2EC Slot: 37
	public override Material get_material() { }

	// RVA: 0x152A42C Offset: 0x152A42C VA: 0x152A42C Slot: 38
	public override void set_material(Material value) { }

	// RVA: 0x152A50C Offset: 0x152A50C VA: 0x152A50C
	public UIFont get_font() { }

	// RVA: 0x152A514 Offset: 0x152A514 VA: 0x152A514
	public void set_font(UIFont value) { }

	// RVA: 0x152A518 Offset: 0x152A518 VA: 0x152A518
	public UIFont get_bitmapFont() { }

	// RVA: 0x151F998 Offset: 0x151F998 VA: 0x151F998
	public void set_bitmapFont(UIFont value) { }

	// RVA: 0x1529D94 Offset: 0x1529D94 VA: 0x1529D94
	public Font get_trueTypeFont() { }

	// RVA: 0x152A520 Offset: 0x152A520 VA: 0x152A520
	public void set_trueTypeFont(Font value) { }

	// RVA: 0x152AA44 Offset: 0x152AA44 VA: 0x152AA44
	public Object get_ambigiousFont() { }

	// RVA: 0x152AA5C Offset: 0x152AA5C VA: 0x152AA5C
	public void set_ambigiousFont(Object value) { }

	// RVA: 0x152AB94 Offset: 0x152AB94 VA: 0x152AB94
	public void UpdateOriginalWidthAndPos() { }

	// RVA: 0x152ABD4 Offset: 0x152ABD4 VA: 0x152ABD4
	public void SetShrinkToAutoScroll(float minimumScale) { }

	// RVA: 0x152AD04 Offset: 0x152AD04 VA: 0x152AD04
	public void UpdateOriginalPos() { }

	// RVA: 0x152AD48 Offset: 0x152AD48 VA: 0x152AD48
	public void LocComponentCheck(bool check) { }

	// RVA: 0x152AD4C Offset: 0x152AD4C VA: 0x152AD4C
	public string get_text() { }

	// RVA: 0x152520C Offset: 0x152520C VA: 0x152520C
	public void set_text(string value) { }

	// RVA: 0x152AEE4 Offset: 0x152AEE4 VA: 0x152AEE4
	public void SetTextAndForceUpdate(string text) { }

	// RVA: 0x152B080 Offset: 0x152B080 VA: 0x152B080
	public int get_defaultFontSize() { }

	// RVA: 0x152B24C Offset: 0x152B24C VA: 0x152B24C
	public int get_fontSize() { }

	// RVA: 0x152B254 Offset: 0x152B254 VA: 0x152B254
	public void set_fontSize(int value) { }

	// RVA: 0x152B34C Offset: 0x152B34C VA: 0x152B34C
	public FontStyle get_fontStyle() { }

	// RVA: 0x152B354 Offset: 0x152B354 VA: 0x152B354
	public void set_fontStyle(FontStyle value) { }

	// RVA: 0x152B438 Offset: 0x152B438 VA: 0x152B438
	public NGUIText.Alignment get_alignment() { }

	// RVA: 0x1524A68 Offset: 0x1524A68 VA: 0x1524A68
	public void set_alignment(NGUIText.Alignment value) { }

	// RVA: 0x152B440 Offset: 0x152B440 VA: 0x152B440
	public NGUIText.AlignmentVertical get_alignmentVertical() { }

	// RVA: 0x152B448 Offset: 0x152B448 VA: 0x152B448
	public void set_alignmentVertical(NGUIText.AlignmentVertical value) { }

	// RVA: 0x152B52C Offset: 0x152B52C VA: 0x152B52C
	public bool get_isUnderLine() { }

	// RVA: 0x152B534 Offset: 0x152B534 VA: 0x152B534
	public void set_isUnderLine(bool value) { }

	// RVA: 0x152B618 Offset: 0x152B618 VA: 0x152B618
	public bool get_applyGradient() { }

	// RVA: 0x152B620 Offset: 0x152B620 VA: 0x152B620
	public void set_applyGradient(bool value) { }

	// RVA: 0x152B66C Offset: 0x152B66C VA: 0x152B66C
	public NGUIText.GradientType get_GradientType() { }

	// RVA: 0x152B674 Offset: 0x152B674 VA: 0x152B674
	public void set_GradientType(NGUIText.GradientType value) { }

	// RVA: 0x152B67C Offset: 0x152B67C VA: 0x152B67C
	public Color get_gradientTop() { }

	// RVA: 0x152B690 Offset: 0x152B690 VA: 0x152B690
	public void set_gradientTop(Color value) { }

	// RVA: 0x152B738 Offset: 0x152B738 VA: 0x152B738
	public Color get_GradientMiddle() { }

	// RVA: 0x152B74C Offset: 0x152B74C VA: 0x152B74C
	public void set_GradientMiddle(Color value) { }

	// RVA: 0x152B760 Offset: 0x152B760 VA: 0x152B760
	public Color get_gradientBottom() { }

	// RVA: 0x152B774 Offset: 0x152B774 VA: 0x152B774
	public void set_gradientBottom(Color value) { }

	// RVA: 0x152B81C Offset: 0x152B81C VA: 0x152B81C
	public float get_gradientMidPos() { }

	// RVA: 0x152B824 Offset: 0x152B824 VA: 0x152B824
	public void set_gradientMidPos(float value) { }

	// RVA: 0x152B864 Offset: 0x152B864 VA: 0x152B864
	public int get_spacingX() { }

	// RVA: 0x152B86C Offset: 0x152B86C VA: 0x152B86C
	public void set_spacingX(int value) { }

	// RVA: 0x152B8B8 Offset: 0x152B8B8 VA: 0x152B8B8
	public int get_spacingY() { }

	// RVA: 0x152B8C0 Offset: 0x152B8C0 VA: 0x152B8C0
	public void set_spacingY(int value) { }

	// RVA: 0x152B90C Offset: 0x152B90C VA: 0x152B90C
	public bool get_useFloatSpacing() { }

	// RVA: 0x152B914 Offset: 0x152B914 VA: 0x152B914
	public void set_useFloatSpacing(bool value) { }

	// RVA: 0x152B934 Offset: 0x152B934 VA: 0x152B934
	public float get_floatSpacingX() { }

	// RVA: 0x152B93C Offset: 0x152B93C VA: 0x152B93C
	public void set_floatSpacingX(float value) { }

	// RVA: 0x152BA10 Offset: 0x152BA10 VA: 0x152BA10
	public float get_floatSpacingY() { }

	// RVA: 0x152BA18 Offset: 0x152BA18 VA: 0x152BA18
	public void set_floatSpacingY(float value) { }

	// RVA: 0x152BAEC Offset: 0x152BAEC VA: 0x152BAEC
	public float get_effectiveSpacingY() { }

	// RVA: 0x152BB08 Offset: 0x152BB08 VA: 0x152BB08
	public float get_effectiveSpacingX() { }

	// RVA: 0x152BB24 Offset: 0x152BB24 VA: 0x152BB24
	public bool get_overflowEllipsis() { }

	// RVA: 0x15251C0 Offset: 0x15251C0 VA: 0x15251C0
	public void set_overflowEllipsis(bool value) { }

	// RVA: 0x152BB2C Offset: 0x152BB2C VA: 0x152BB2C
	public bool get_changeToAutoScroll() { }

	// RVA: 0x152ACB8 Offset: 0x152ACB8 VA: 0x152ACB8
	public void set_changeToAutoScroll(bool value) { }

	// RVA: 0x152BB34 Offset: 0x152BB34 VA: 0x152BB34
	public bool get_keepAutoScrollOriginClip() { }

	// RVA: 0x152BB3C Offset: 0x152BB3C VA: 0x152BB3C
	public void SetKeepAutoScrollOriginClip(bool keep) { }

	// RVA: 0x152BB44 Offset: 0x152BB44 VA: 0x152BB44
	public float get_AutoScrollPanelHeightRatio() { }

	// RVA: 0x152BB48 Offset: 0x152BB48 VA: 0x152BB48
	public void set_AutoScrollPanelHeightRatio(float value) { }

	// RVA: 0x152BB58 Offset: 0x152BB58 VA: 0x152BB58
	public int get_overflowWidth() { }

	// RVA: 0x152BB60 Offset: 0x152BB60 VA: 0x152BB60
	public void set_overflowWidth(int value) { }

	// RVA: 0x152BBAC Offset: 0x152BBAC VA: 0x152BBAC
	private bool get_keepCrisp() { }

	// RVA: 0x152BC6C Offset: 0x152BC6C VA: 0x152BC6C
	public bool get_supportEncoding() { }

	// RVA: 0x1524A48 Offset: 0x1524A48 VA: 0x1524A48
	public void set_supportEncoding(bool value) { }

	// RVA: 0x152BC74 Offset: 0x152BC74 VA: 0x152BC74
	public NGUIText.SymbolStyle get_symbolStyle() { }

	// RVA: 0x152BC7C Offset: 0x152BC7C VA: 0x152BC7C
	public void set_symbolStyle(NGUIText.SymbolStyle value) { }

	// RVA: 0x152BC9C Offset: 0x152BC9C VA: 0x152BC9C
	public UILabel.Overflow get_overflowMethod() { }

	// RVA: 0x152BCA4 Offset: 0x152BCA4 VA: 0x152BCA4
	public void set_overflowMethod(UILabel.Overflow value) { }

	// RVA: 0x152BCC4 Offset: 0x152BCC4 VA: 0x152BCC4
	public bool get_lineWrap() { }

	// RVA: 0x152BCCC Offset: 0x152BCCC VA: 0x152BCCC
	public void set_lineWrap(bool value) { }

	// RVA: 0x152BCEC Offset: 0x152BCEC VA: 0x152BCEC
	public int get_lineWidth() { }

	// RVA: 0x152BCF4 Offset: 0x152BCF4 VA: 0x152BCF4
	public void set_lineWidth(int value) { }

	// RVA: 0x152BCFC Offset: 0x152BCFC VA: 0x152BCFC
	public int get_lineHeight() { }

	// RVA: 0x152BD04 Offset: 0x152BD04 VA: 0x152BD04
	public void set_lineHeight(int value) { }

	// RVA: 0x15227FC Offset: 0x15227FC VA: 0x15227FC
	public bool get_multiLine() { }

	// RVA: 0x152BD0C Offset: 0x152BD0C VA: 0x152BD0C
	public void set_multiLine(bool value) { }

	// RVA: 0x152BD38 Offset: 0x152BD38 VA: 0x152BD38 Slot: 33
	public override void GetLocalCorners(Vector3[] dst) { }

	// RVA: 0x152BE14 Offset: 0x152BE14 VA: 0x152BE14 Slot: 35
	public override void GetWorldCorners(Vector3[] dst) { }

	// RVA: 0x152C038 Offset: 0x152C038 VA: 0x152C038 Slot: 36
	public override Vector4 get_drawingDimensions() { }

	// RVA: 0x152C114 Offset: 0x152C114 VA: 0x152C114
	public int get_maxLineCount() { }

	// RVA: 0x152C11C Offset: 0x152C11C VA: 0x152C11C
	public void set_maxLineCount(int value) { }

	// RVA: 0x152C180 Offset: 0x152C180 VA: 0x152C180
	public UILabel.Effect get_effectStyle() { }

	// RVA: 0x152C188 Offset: 0x152C188 VA: 0x152C188
	public void set_effectStyle(UILabel.Effect value) { }

	// RVA: 0x152C1A8 Offset: 0x152C1A8 VA: 0x152C1A8
	public UILabel.Effect get_effectStyle2() { }

	// RVA: 0x152C1B0 Offset: 0x152C1B0 VA: 0x152C1B0
	public void set_effectStyle2(UILabel.Effect value) { }

	// RVA: 0x152C1D0 Offset: 0x152C1D0 VA: 0x152C1D0
	public Color get_effectColor() { }

	// RVA: 0x152C1E4 Offset: 0x152C1E4 VA: 0x152C1E4
	public void set_effectColor(Color value) { }

	// RVA: 0x152C25C Offset: 0x152C25C VA: 0x152C25C
	public Color get_effectColor2() { }

	// RVA: 0x152C270 Offset: 0x152C270 VA: 0x152C270
	public void set_effectColor2(Color value) { }

	// RVA: 0x152C2E8 Offset: 0x152C2E8 VA: 0x152C2E8
	public Vector2 get_effectDistance() { }

	// RVA: 0x152C2F4 Offset: 0x152C2F4 VA: 0x152C2F4
	public void set_effectDistance(Vector2 value) { }

	// RVA: 0x152C33C Offset: 0x152C33C VA: 0x152C33C
	public Vector2 get_effectDistance2() { }

	// RVA: 0x152C348 Offset: 0x152C348 VA: 0x152C348
	public void set_effectDistance2(Vector2 value) { }

	// RVA: 0x152C390 Offset: 0x152C390 VA: 0x152C390
	public bool get_shrinkToFit() { }

	// RVA: 0x152C3A0 Offset: 0x152C3A0 VA: 0x152C3A0
	public void set_shrinkToFit(bool value) { }

	// RVA: 0x152C3C0 Offset: 0x152C3C0 VA: 0x152C3C0
	public string get_processedText() { }

	// RVA: 0x152C4DC Offset: 0x152C4DC VA: 0x152C4DC
	public Vector2 get_printedSize() { }

	// RVA: 0x152C5B8 Offset: 0x152C5B8 VA: 0x152C5B8 Slot: 34
	public override Vector2 get_localSize() { }

	// RVA: 0x152C694 Offset: 0x152C694 VA: 0x152C694
	private bool get_isValid() { }

	// RVA: 0x152C760 Offset: 0x152C760 VA: 0x152C760
	public UILabel.Modifier get_modifier() { }

	// RVA: 0x152C768 Offset: 0x152C768 VA: 0x152C768
	public void set_modifier(UILabel.Modifier value) { }

	// RVA: 0x152C854 Offset: 0x152C854 VA: 0x152C854 Slot: 21
	protected override void OnInit() { }

	// RVA: 0x152C924 Offset: 0x152C924 VA: 0x152C924 Slot: 22
	protected override void OnDisable() { }

	// RVA: 0x152A6F0 Offset: 0x152A6F0 VA: 0x152A6F0
	protected void SetActiveFont(Font fnt) { }

	// RVA: 0x152CAE8 Offset: 0x152CAE8 VA: 0x152CAE8
	public string get_printedText() { }

	// RVA: 0x152CD74 Offset: 0x152CD74 VA: 0x152CD74
	public void InitializeForAsyncGlyphPreparation(Action initialize) { }

	// RVA: 0x152CAF0 Offset: 0x152CAF0 VA: 0x152CAF0
	private string GetPrintedText(string value) { }

	// RVA: 0x152D0F0 Offset: 0x152D0F0 VA: 0x152D0F0
	private static void OnFontChanged(Font font) { }

	// RVA: 0x152D618 Offset: 0x152D618 VA: 0x152D618
	public static bool LastFrameFontChangedUpdate() { }

	// RVA: 0x152D988 Offset: 0x152D988 VA: 0x152D988 Slot: 18
	public override Vector3[] GetSides(Transform relativeTo) { }

	// RVA: 0x152DA58 Offset: 0x152DA58 VA: 0x152DA58 Slot: 19
	public override void GetSides(Vector3[] dst, Transform relativeTo) { }

	// RVA: 0x152DB38 Offset: 0x152DB38 VA: 0x152DB38 Slot: 44
	protected override void UpgradeFrom265() { }

	// RVA: 0x1530450 Offset: 0x1530450 VA: 0x1530450 Slot: 25
	protected override void OnAnchor() { }

	// RVA: 0x152A984 Offset: 0x152A984 VA: 0x152A984
	private void ProcessAndRequest() { }

	// RVA: 0x15307DC Offset: 0x15307DC VA: 0x15307DC Slot: 20
	protected override void OnEnable() { }

	// RVA: 0x1530B28 Offset: 0x1530B28 VA: 0x1530B28 Slot: 23
	protected override void Awake() { }

	// RVA: 0x1530CB4 Offset: 0x1530CB4 VA: 0x1530CB4 Slot: 28
	protected override void OnStart() { }

	// RVA: 0x1530FD8 Offset: 0x1530FD8 VA: 0x1530FD8 Slot: 43
	public override void MarkAsChanged() { }

	// RVA: 0x152BE08 Offset: 0x152BE08 VA: 0x152BE08
	public void ProcessText() { }

	// RVA: 0x15310AC Offset: 0x15310AC VA: 0x15310AC
	public bool GetOverSize() { }

	// RVA: 0x1530764 Offset: 0x1530764 VA: 0x1530764
	private void RestoreAutoScrollBounds() { }

	// RVA: 0x15310B4 Offset: 0x15310B4 VA: 0x15310B4
	private void ProcessShrinkToAutoScroll(bool legacyMode, bool full) { }

	// RVA: 0x15314B0 Offset: 0x15314B0 VA: 0x15314B0
	private void RemoveAutoScrollPanel() { }

	// RVA: 0x152DE44 Offset: 0x152DE44 VA: 0x152DE44
	private void ProcessText(bool legacyMode, bool full) { }

	// RVA: 0x1532F1C Offset: 0x1532F1C VA: 0x1532F1C
	public void SetCalProcess(bool flag) { }

	// RVA: 0x1532F24 Offset: 0x1532F24 VA: 0x1532F24
	public float GetTextLength() { }

	// RVA: 0x1532F2C Offset: 0x1532F2C VA: 0x1532F2C
	public float GetTextHeight() { }

	// RVA: 0x1532518 Offset: 0x1532518 VA: 0x1532518
	private void ApplyAutoScrollClipRegion() { }

	[IteratorStateMachine]
	// RVA: 0x1532F34 Offset: 0x1532F34 VA: 0x1532F34
	private IEnumerator AutoScrollLabel() { }

	// RVA: 0x1532FB4 Offset: 0x1532FB4 VA: 0x1532FB4 Slot: 46
	public override void MakePixelPerfect() { }

	// RVA: 0x1533670 Offset: 0x1533670 VA: 0x1533670
	public void AssumeNaturalSize() { }

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	// RVA: 0x1533974 Offset: 0x1533974 VA: 0x1533974
	public int GetCharacterIndex(Vector3 worldPos) { }

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	// RVA: 0x15339D8 Offset: 0x15339D8 VA: 0x15339D8
	public int GetCharacterIndex(Vector2 localPos) { }

	// RVA: 0x1527E78 Offset: 0x1527E78 VA: 0x1527E78
	public int GetCharacterIndexAtPosition(Vector3 worldPos, bool precise) { }

	// RVA: 0x15339E0 Offset: 0x15339E0 VA: 0x15339E0
	public int GetCharacterIndexAtPosition(Vector2 localPos, bool precise) { }

	// RVA: 0x1534108 Offset: 0x1534108 VA: 0x1534108
	public string GetWordAtPosition(Vector3 worldPos) { }

	// RVA: 0x153431C Offset: 0x153431C VA: 0x153431C
	public string GetWordAtPosition(Vector2 localPos) { }

	// RVA: 0x1534178 Offset: 0x1534178 VA: 0x1534178
	public string GetWordAtCharacterIndex(int characterIndex) { }

	// RVA: 0x1534348 Offset: 0x1534348 VA: 0x1534348
	public string GetUrlAtPosition(Vector3 worldPos) { }

	// RVA: 0x1534564 Offset: 0x1534564 VA: 0x1534564
	public string GetUrlAtPosition(Vector2 localPos) { }

	// RVA: 0x15343B8 Offset: 0x15343B8 VA: 0x15343B8
	public string GetUrlAtCharacterIndex(int characterIndex) { }

	// RVA: 0x1534590 Offset: 0x1534590 VA: 0x1534590
	public int GetCharacterIndex(int currentIndex, KeyCode key) { }

	// RVA: 0x152846C Offset: 0x152846C VA: 0x152846C
	public void PrintOverlay(int start, int end, UIGeometry caret, UIGeometry highlight, Color caretColor, Color highlightColor) { }

	// RVA: 0x1534B68 Offset: 0x1534B68 VA: 0x1534B68 Slot: 51
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x1535378 Offset: 0x1535378 VA: 0x1535378
	public void SinBend(BetterList<Vector3> verts, int start, float curveAmount = 20, float curvefreq = 0.01) { }

	// RVA: 0x1535540 Offset: 0x1535540 VA: 0x1535540
	public void CylinderBend(BetterList<Vector3> verts, int start, float radius = 160) { }

	// RVA: 0x1533ECC Offset: 0x1533ECC VA: 0x1533ECC
	public Vector2 ApplyOffset(BetterList<Vector3> verts, int start) { }

	// RVA: 0x15358EC Offset: 0x15358EC VA: 0x15358EC
	public void ApplyShadow(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, int start, int end, float x, float y, Color effectColor) { }

	// RVA: 0x15283B4 Offset: 0x15283B4 VA: 0x15283B4
	public int CalculateOffsetToFit(string text) { }

	// RVA: 0x1535D04 Offset: 0x1535D04 VA: 0x1535D04
	public void SetCurrentProgress() { }

	// RVA: 0x1535E2C Offset: 0x1535E2C VA: 0x1535E2C
	public void SetCurrentPercent() { }

	// RVA: 0x1536060 Offset: 0x1536060 VA: 0x1536060
	public void SetCurrentSelection() { }

	// RVA: 0x1536064 Offset: 0x1536064 VA: 0x1536064
	public bool Wrap(string text, out string final) { }

	// RVA: 0x1536070 Offset: 0x1536070 VA: 0x1536070
	public bool Wrap(string text, out string final, int height) { }

	// RVA: 0x1531700 Offset: 0x1531700 VA: 0x1531700
	public void UpdateNGUIText() { }

	// RVA: 0x1536144 Offset: 0x1536144 VA: 0x1536144 Slot: 45
	public override void HandleApplicationResume() { }

	// RVA: 0x152AD54 Offset: 0x152AD54 VA: 0x152AD54
	public static string ToUpper(string text) { }

	// RVA: 0x152CF60 Offset: 0x152CF60 VA: 0x152CF60
	public static string ToLower(string text) { }

	// RVA: 0x1536208 Offset: 0x1536208 VA: 0x1536208
	public Vector2 GetLocalSizeWithText(string str) { }

	// RVA: 0x153626C Offset: 0x153626C VA: 0x153626C
	public bool get_useCustomFontSizeInText() { }

	// RVA: 0x1536274 Offset: 0x1536274 VA: 0x1536274
	public void set_useCustomFontSizeInText(bool value) { }

	// RVA: 0x153627C Offset: 0x153627C VA: 0x153627C
	public NGUIText.SpriteTexAlignment get_spriteInTextAlignment() { }

	// RVA: 0x1536284 Offset: 0x1536284 VA: 0x1536284
	public void set_spriteInTextAlignment(NGUIText.SpriteTexAlignment value) { }

	// RVA: 0x1536368 Offset: 0x1536368 VA: 0x1536368
	public NGUIText.SpriteTexAlignment get_customFontSizeTextInTextAlignment() { }

	// RVA: 0x1536370 Offset: 0x1536370 VA: 0x1536370
	public void set_customFontSizeTextInTextAlignment(NGUIText.SpriteTexAlignment value) { }

	// RVA: 0x1536454 Offset: 0x1536454 VA: 0x1536454
	public bool get_useSpriteInText() { }

	// RVA: 0x153645C Offset: 0x153645C VA: 0x153645C
	public void set_useSpriteInText(bool value) { }

	// RVA: 0x1536494 Offset: 0x1536494 VA: 0x1536494
	public bool get_spriteResize() { }

	// RVA: 0x153649C Offset: 0x153649C VA: 0x153649C
	public void set_spriteResize(bool value) { }

	// RVA: 0x15364D4 Offset: 0x15364D4 VA: 0x15364D4
	public bool get_symbolFollowGradient() { }

	// RVA: 0x15364DC Offset: 0x15364DC VA: 0x15364DC
	public void set_symbolFollowGradient(bool value) { }

	// RVA: 0x15364FC Offset: 0x15364FC VA: 0x15364FC
	public bool get_hasSpriteInText() { }

	// RVA: 0x1536504 Offset: 0x1536504 VA: 0x1536504
	private void set_hasSpriteInText(bool value) { }

	// RVA: 0x152A260 Offset: 0x152A260 VA: 0x152A260
	public UIAtlas get_atlas() { }

	// RVA: 0x153650C Offset: 0x153650C VA: 0x153650C
	public void set_atlas(UIAtlas value) { }

	// RVA: 0x1536800 Offset: 0x1536800 VA: 0x1536800
	public Texture2D get_texture() { }

	// RVA: 0x1532748 Offset: 0x1532748 VA: 0x1532748
	public UITexture get_SpriteTexture() { }

	// RVA: 0x1536964 Offset: 0x1536964 VA: 0x1536964
	public List<BMSymbol> get_symbols() { }

	// RVA: 0x1532984 Offset: 0x1532984 VA: 0x1532984
	private void AddSpriteTexture() { }

	// RVA: 0x1532B58 Offset: 0x1532B58 VA: 0x1532B58
	private void PrintSpriteInText(UIGeometry sym) { }

	// RVA: 0x153696C Offset: 0x153696C VA: 0x153696C
	public void GetLabelSpritesInfos(out List<UILabel.LabelSpriteInfo> infos, out int count) { }

	// RVA: 0x1536F1C Offset: 0x1536F1C VA: 0x1536F1C
	public void RemoveSymBol() { }

	// RVA: 0x1536F8C Offset: 0x1536F8C VA: 0x1536F8C
	public void AddSymbol(string sequence, string spriteName) { }

	// RVA: 0x15371C0 Offset: 0x15371C0 VA: 0x15371C0
	public List<BMSymbol> GetSymbol() { }

	// RVA: 0x15371C8 Offset: 0x15371C8 VA: 0x15371C8
	public void SetSymbolSpriteName(int index, string spriteName) { }

	// RVA: 0x153728C Offset: 0x153728C VA: 0x153728C
	public void SetLabelStyleByLocLanguage(float fontSizeOffSet, float spacingX, float spacingY) { }

	// RVA: 0x1535644 Offset: 0x1535644 VA: 0x1535644
	private void AddEffect(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, UILabel.Effect effectStyle, ref int offset, ref int end, Vector2 distance, Color effectColor) { }

	// RVA: 0x15374FC Offset: 0x15374FC VA: 0x15374FC
	public void SetEnableEasternText(bool value) { }

	// RVA: 0x1537504 Offset: 0x1537504 VA: 0x1537504
	public void .ctor() { }

	// RVA: 0x15376E8 Offset: 0x15376E8 VA: 0x15376E8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Effect // TypeDefIndex: 41790
{

	// Fields
	public int value__; // 0x0
	public const UILabel.Effect None = 0;
	public const UILabel.Effect Shadow = 1;
	public const UILabel.Effect Outline = 2;
	public const UILabel.Effect Outline8 = 3;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Overflow // TypeDefIndex: 41791
{

	// Fields
	public int value__; // 0x0
	public const UILabel.Overflow ShrinkContent = 0;
	public const UILabel.Overflow ClampContent = 1;
	public const UILabel.Overflow ResizeFreely = 2;
	public const UILabel.Overflow ResizeHeight = 3;
	public const UILabel.Overflow AutoScroll = 4;
	public const UILabel.Overflow ResizeFreelyOrShrink = 5;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Crispness // TypeDefIndex: 41792
{

	// Fields
	public int value__; // 0x0
	public const UILabel.Crispness Never = 0;
	public const UILabel.Crispness OnDesktop = 1;
	public const UILabel.Crispness Always = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Modifier // TypeDefIndex: 41793
{

	// Fields
	public int value__; // 0x0
	public const UILabel.Modifier None = 0;
	public const UILabel.Modifier ToUppercase = 1;
	public const UILabel.Modifier ToLowercase = 2;
	public const UILabel.Modifier Custom = 255;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum DeformationType // TypeDefIndex: 41794
{

	// Fields
	public int value__; // 0x0
	public const UILabel.DeformationType None = 0;
	public const UILabel.DeformationType ToSin = 1;
	public const UILabel.DeformationType ToCylinder = 2;
	public const UILabel.DeformationType Custom = 255;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class ModifierFunc : MulticastDelegate // TypeDefIndex: 41795
{

	// Methods

	// RVA: 0x13ECA78 Offset: 0x13ECA78 VA: 0x13ECA78
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x13ECB2C Offset: 0x13ECB2C VA: 0x13ECB2C Slot: 13
	public virtual string Invoke(string s);

	// RVA: 0x13ECB40 Offset: 0x13ECB40 VA: 0x13ECB40 Slot: 14
	public virtual IAsyncResult BeginInvoke(string s, AsyncCallback callback, object object);

	// RVA: 0x13ECB90 Offset: 0x13ECB90 VA: 0x13ECB90 Slot: 15
	public virtual string EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class LabelSpriteInfo // TypeDefIndex: 41796
{

	// Fields
	public string spriteString; // 0x10
	public Vector3[] corners; // 0x18

	// Properties
	public Vector3 center { get; }

	// Methods

	// RVA: 0x13ECB9C Offset: 0x13ECB9C VA: 0x13ECB9C
	public Vector3 get_center() { }

	// RVA: 0x13ECC28 Offset: 0x13ECC28 VA: 0x13ECC28
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoScrollLabel>d__346 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 41797
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILabel <>4__this; // 0x20
	private bool <rtlScroll>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x13ECC98 Offset: 0x13ECC98 VA: 0x13ECC98
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x13ECCC4 Offset: 0x13ECCC4 VA: 0x13ECCC4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x13ECCC8 Offset: 0x13ECCC8 VA: 0x13ECCC8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x13ED244 Offset: 0x13ED244 VA: 0x13ED244 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x13ED24C Offset: 0x13ED24C VA: 0x13ED24C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x13ED28C Offset: 0x13ED28C VA: 0x13ED28C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
