// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIPropertySync : MonoBehaviour // TypeDefIndex: 39400
{

	// Fields
	[SerializeField]
	private UIWidget m_Target; // 0x20
	[SerializeField]
	private List<uint> m_RegisterPropertyList; // 0x28

	// Properties
	public UIWidget Target { get; set; }
	public List<uint> RegisterPropertyList { get; }

	// Methods

	// RVA: 0x72F7114 Offset: 0x72F7114 VA: 0x72F7114
	public UIWidget get_Target() { }

	// RVA: 0x72F711C Offset: 0x72F711C VA: 0x72F711C
	public void set_Target(UIWidget value) { }

	// RVA: 0x72F720C Offset: 0x72F720C VA: 0x72F720C
	public List<uint> get_RegisterPropertyList() { }

	// RVA: 0x72F7214 Offset: 0x72F7214 VA: 0x72F7214
	public void SetTargetDirty() { }

	// RVA: 0x72F7344 Offset: 0x72F7344 VA: 0x72F7344
	private void SyncProperty(UIPropertySync.EUIProperty property) { }

	// RVA: 0x72F75F4 Offset: 0x72F75F4 VA: 0x72F75F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUIProperty // TypeDefIndex: 39399
{

	// Fields
	public int value__; // 0x0
	public const UIPropertySync.EUIProperty None = 0;
	public const UIPropertySync.EUIProperty SpriteColor = 1;
	public const UIPropertySync.EUIProperty SpriteName = 2;
}
