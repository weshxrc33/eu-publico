// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BountyScannerMapObject // TypeDefIndex: 24462
{

	// Fields
	private Transform m_MarkContainer; // 0x10
	private UISprite m_MarkSprite; // 0x18
	private UISprite m_DirectionSprite; // 0x20
	private TweenAlpha m_MarkerTween; // 0x28
	private TweenAlpha m_DirectionTween; // 0x30
	private UIMapUtil.EMapType m_MapType; // 0x38
	private float m_Scale; // 0x3C
	private MFJGIOPEBJG m_BountyManager; // 0x40
	private UIPanel m_MinimapPanel; // 0x48
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x50
	private const float MINIMAP_DIECTION_RANGE = 90;

	// Methods

	// RVA: 0x43C9D88 Offset: 0x43C9D88 VA: 0x43C9D88
	public void OnUIInit(Transform container, UISprite markSprite, TweenAlpha markTween, float scale, UIMapUtil.EMapType mapType = 1, UISprite directionSprite, TweenAlpha directionTween) { }

	// RVA: 0x43CA218 Offset: 0x43CA218 VA: 0x43CA218
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43CA288 Offset: 0x43CA288 VA: 0x43CA288
	public void SetMinimap(UIPanel panel) { }

	// RVA: 0x43CA370 Offset: 0x43CA370 VA: 0x43CA370
	public void OnUIDestory() { }

	// RVA: 0x43CA50C Offset: 0x43CA50C VA: 0x43CA50C
	private void RefreshUIView(bool isImmediate) { }

	// RVA: 0x43CA894 Offset: 0x43CA894 VA: 0x43CA894
	private void HideBountyView() { }

	// RVA: 0x43CA584 Offset: 0x43CA584 VA: 0x43CA584
	private void ShowMark() { }

	// RVA: 0x43CA964 Offset: 0x43CA964 VA: 0x43CA964
	public void ShowMarkDirection() { }

	// RVA: 0x43CAED0 Offset: 0x43CAED0 VA: 0x43CAED0
	public bool IsMarkDirectionActive() { }

	// RVA: 0x43CA748 Offset: 0x43CA748 VA: 0x43CA748
	private void ShowPlayerTween() { }

	// RVA: 0x43CA0C4 Offset: 0x43CA0C4 VA: 0x43CA0C4
	private void HideMarkerTween() { }

	// RVA: 0x43CAFB4 Offset: 0x43CAFB4 VA: 0x43CAFB4
	public void .ctor() { }
}
