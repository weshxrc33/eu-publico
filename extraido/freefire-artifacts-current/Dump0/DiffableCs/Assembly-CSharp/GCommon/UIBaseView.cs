// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIBaseView // TypeDefIndex: 39339
{

	// Fields
	protected Vector2 m_WindowsSize; // 0x10
	private bool m_FullScreenUI; // 0x18
	private bool[] m_Enable; // 0x20
	private Vector3[] m_LocalPosition; // 0x28
	private Quaternion[] m_LocalRotation; // 0x30
	private Vector3[] m_LocalScale; // 0x38
	private List<UIBaseView.SpriteInfo> m_SpriteInfo; // 0x40
	private Dictionary<UISprite, Color32> m_SpriteColor; // 0x48
	private Dictionary<UISprite, string> m_SpritaName; // 0x50
	private Dictionary<UISprite, UIAtlas> m_Altas; // 0x58
	private Dictionary<UILabel, Color32> m_LableColor; // 0x60
	private UIScrollView[] m_UIScrollViews; // 0x68
	private UIAnchor[] m_UIAnchors; // 0x70
	private Dictionary<UITweener, bool> m_UITweener; // 0x78
	private SetPanelClip[] m_SetPanelClip; // 0x80

	// Properties
	public Vector2 WindowsSize { get; }
	public bool FullScreenUI { set; }

	// Methods

	// RVA: 0x72D9298 Offset: 0x72D9298 VA: 0x72D9298
	public Vector2 get_WindowsSize() { }

	// RVA: 0x72D92A0 Offset: 0x72D92A0 VA: 0x72D92A0
	public void set_FullScreenUI(bool value) { }

	// RVA: 0x72D92A8 Offset: 0x72D92A8 VA: 0x72D92A8
	public void Init(Transform rootTrans, Transform holder, bool needDump = false) { }

	// RVA: 0x72D9F4C Offset: 0x72D9F4C VA: 0x72D9F4C Slot: 4
	protected virtual void OnInit(Transform holder) { }

	// RVA: 0x72D95C4 Offset: 0x72D95C4 VA: 0x72D95C4
	private void Dump(Transform holder) { }

	// RVA: 0x72D9FC4 Offset: 0x72D9FC4 VA: 0x72D9FC4
	public void ReInit(Transform holder) { }

	// RVA: 0x72DAC10 Offset: 0x72DAC10 VA: 0x72DAC10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SpriteInfo // TypeDefIndex: 39338
{

	// Fields
	public UISprite sprite; // 0x10
	public string name; // 0x18
	public Color32 spriteColor; // 0x20
	public UIAtlas altas; // 0x28

	// Methods

	// RVA: 0x72D9F50 Offset: 0x72D9F50 VA: 0x72D9F50
	public void .ctor(UISprite sprite, string name, Color32 color, UIAtlas atlas) { }
}
