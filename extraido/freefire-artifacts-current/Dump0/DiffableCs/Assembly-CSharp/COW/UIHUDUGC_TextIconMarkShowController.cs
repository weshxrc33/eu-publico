// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_TextIconMarkShowController : UIHudNameBaseController // TypeDefIndex: 19675
{

	// Fields
	private FollowCamera m_FollowCamera; // 0x108
	private UIHUDUGC_TextIconMarkShowView m_View; // 0x110
	private Vector3 m_BindWorldPosition; // 0x118
	private UGCTextEntityRepItem m_TextData; // 0x128
	private UGCIconEntityRepItem m_IconData; // 0x130
	private UGCTransformRepItem m_TransformData; // 0x138
	private int m_EntityType; // 0x140
	private string m_EntityId; // 0x148
	private bool m_Visible; // 0x150
	private BaseLevelObject m_BindObject; // 0x158

	// Methods

	// RVA: 0x2CB9EF0 Offset: 0x2CB9EF0 VA: 0x2CB9EF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CB9F9C Offset: 0x2CB9F9C VA: 0x2CB9F9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CBA144 Offset: 0x2CBA144 VA: 0x2CBA144 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2CBA230 Offset: 0x2CBA230 VA: 0x2CBA230 Slot: 39
	public override void Show() { }

	// RVA: 0x2CBA294 Offset: 0x2CBA294 VA: 0x2CBA294 Slot: 40
	public override void Hide() { }

	// RVA: 0x2CBA344 Offset: 0x2CBA344 VA: 0x2CBA344
	public void SetViewData(string entityId, BaseLevelObject bindObj, int type) { }

	// RVA: 0x2CBBA58 Offset: 0x2CBBA58 VA: 0x2CBBA58
	private Vector3 GetWidgetScale() { }

	// RVA: 0x2CBBBB8 Offset: 0x2CBBBB8 VA: 0x2CBBBB8
	private void ResetTextScale() { }

	// RVA: 0x2CBACC4 Offset: 0x2CBACC4 VA: 0x2CBACC4
	private void OnFontSizeChanged(int value) { }

	// RVA: 0x2CBADE0 Offset: 0x2CBADE0 VA: 0x2CBADE0
	private void OnTextWidthChanged(int value) { }

	// RVA: 0x2CBAF08 Offset: 0x2CBAF08 VA: 0x2CBAF08
	private void OnTextHeightChanged(int value) { }

	// RVA: 0x2CBB030 Offset: 0x2CBB030 VA: 0x2CBB030
	private void OnFondOverFlowModChanged(int value) { }

	// RVA: 0x2CBBD40 Offset: 0x2CBBD40 VA: 0x2CBBD40
	private void OnEntityDepthChanged(int value) { }

	// RVA: 0x2CBB734 Offset: 0x2CBB734 VA: 0x2CBB734
	private void OnHeightChanged(int value) { }

	// RVA: 0x2CBB6CC Offset: 0x2CBB6CC VA: 0x2CBB6CC
	private void OnWidthChanged(int value) { }

	// RVA: 0x2CBB5B4 Offset: 0x2CBB5B4 VA: 0x2CBB5B4
	private void OnRenderTypeChanged(int value) { }

	// RVA: 0x2CBBE44 Offset: 0x2CBBE44 VA: 0x2CBBE44
	private void CalWidthHeight() { }

	// RVA: 0x2CBB79C Offset: 0x2CBB79C VA: 0x2CBB79C
	private void OnLocalPositionChanged(Vector3 vector) { }

	// RVA: 0x2CBB4A4 Offset: 0x2CBB4A4 VA: 0x2CBB4A4
	private void OnIconColorChanged(int value) { }

	// RVA: 0x2CBABB4 Offset: 0x2CBABB4 VA: 0x2CBABB4
	private void OnTextColorChanged(int value) { }

	// RVA: 0x2CBC008 Offset: 0x2CBC008 VA: 0x2CBC008 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x2CBC068 Offset: 0x2CBC068 VA: 0x2CBC068 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x2CBC124 Offset: 0x2CBC124 VA: 0x2CBC124 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x2CBC180 Offset: 0x2CBC180 VA: 0x2CBC180 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x2CBC2D4 Offset: 0x2CBC2D4 VA: 0x2CBC2D4 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x2CBC340 Offset: 0x2CBC340 VA: 0x2CBC340 Slot: 61
	protected override bool NeedOptDistanceUpdate() { }

	// RVA: 0x2CBC3A0 Offset: 0x2CBC3A0 VA: 0x2CBC3A0 Slot: 72
	protected override void OnDistanceLabelChanged() { }

	// RVA: 0x2CBAAB0 Offset: 0x2CBAAB0 VA: 0x2CBAAB0
	private void OnTextChanged(string valueNew) { }

	// RVA: 0x2CBB2D0 Offset: 0x2CBB2D0 VA: 0x2CBB2D0
	private void OnIconTypeChanged(string valueNew) { }

	// RVA: 0x2CBB834 Offset: 0x2CBB834 VA: 0x2CBB834
	protected void SetVisible(bool value) { }

	// RVA: 0x2CBC404 Offset: 0x2CBC404 VA: 0x2CBC404 Slot: 67
	protected override void UpdateNamePosition() { }

	// RVA: 0x2CBCAC4 Offset: 0x2CBCAC4 VA: 0x2CBCAC4
	protected bool GetVisibility() { }

	// RVA: 0x2CBCC2C Offset: 0x2CBCC2C VA: 0x2CBCC2C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2CBCC34 Offset: 0x2CBCC34 VA: 0x2CBCC34
	private void <OnIconTypeChanged>b__38_0(UGCResourceUIAtlas atlasRes, string spriteName) { }

	// RVA: 0x2CBCCF4 Offset: 0x2CBCCF4 VA: 0x2CBCCF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2CBCCFC Offset: 0x2CBCCFC VA: 0x2CBCCFC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2CBCD04 Offset: 0x2CBCD04 VA: 0x2CBCD04
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x2CBCD0C Offset: 0x2CBCD0C VA: 0x2CBCD0C
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x2CBCD14 Offset: 0x2CBCD14 VA: 0x2CBCD14
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x2CBCD1C Offset: 0x2CBCD1C VA: 0x2CBCD1C
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x2CBCD24 Offset: 0x2CBCD24 VA: 0x2CBCD24
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x2CBCD2C Offset: 0x2CBCD2C VA: 0x2CBCD2C
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }

	// RVA: 0x2CBCD34 Offset: 0x2CBCD34 VA: 0x2CBCD34
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x2CBCD3C Offset: 0x2CBCD3C VA: 0x2CBCD3C
	public bool <>iFixBaseProxy_NeedOptDistanceUpdate() { }

	// RVA: 0x2CBCD44 Offset: 0x2CBCD44 VA: 0x2CBCD44
	public void <>iFixBaseProxy_OnDistanceLabelChanged() { }

	// RVA: 0x2CBCD4C Offset: 0x2CBCD4C VA: 0x2CBCD4C
	public void <>iFixBaseProxy_UpdateNamePosition() { }
}
