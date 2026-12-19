// Dll : Assembly-CSharp.dll
// Namespace: 
public class LobbyWeatherEffectController : MonoBehaviour // TypeDefIndex: 481
{

	// Fields
	[SerializeField]
	public List<GameObject> GameObjects; // 0x20
	[HideInInspector]
	[SerializeField]
	public List<Color> CurrentMainColor; // 0x28
	[HideInInspector]
	[SerializeField]
	public Dictionary<Renderer, Color> m_ColorRecord; // 0x30
	private bool m_RecordedColor; // 0x38
	private MaterialPropertyBlock m_MaterialPropertyBlock; // 0x40
	private LobbyWeatherEffectController.MainColor m_MainColor; // 0x48
	private static readonly int m_EffectMainColor; // 0x0

	// Methods

	// RVA: 0x3F9ABA0 Offset: 0x3F9ABA0 VA: 0x3F9ABA0
	private void Awake() { }

	// RVA: 0x3F9ACE8 Offset: 0x3F9ACE8 VA: 0x3F9ACE8
	public void TrySetMainColor(LobbyWeatherEffectController.MainColor mainColor) { }

	// RVA: 0x3F9B070 Offset: 0x3F9B070 VA: 0x3F9B070
	public LobbyWeatherEffectController.MainColor GetMainColor() { }

	// RVA: 0x3F9B078 Offset: 0x3F9B078 VA: 0x3F9B078
	public void TrySetProprtyColor(MaterialPropertyBlock mpb) { }

	// RVA: 0x3F9B190 Offset: 0x3F9B190 VA: 0x3F9B190
	public void .ctor() { }

	// RVA: 0x3F9B2A8 Offset: 0x3F9B2A8 VA: 0x3F9B2A8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MainColor // TypeDefIndex: 480
{

	// Fields
	public int value__; // 0x0
	public const LobbyWeatherEffectController.MainColor blue = 0;
	public const LobbyWeatherEffectController.MainColor yellow = 1;
	public const LobbyWeatherEffectController.MainColor red = 2;
}
