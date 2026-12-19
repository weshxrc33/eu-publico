// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DiscolorationMono : MonoBehaviour // TypeDefIndex: 24529
{

	// Fields
	public Animation m_anim; // 0x20
	public UITexture m_texture; // 0x28
	public UITexture m_texture2; // 0x30
	private const string Anim1 = "FF_UI_Discoloration_01";
	private const string Anim2 = "FF_UI_Discoloration_02";
	private bool m_TwoTextureCarousel; // 0x38
	private Material m_OwnedMaterial; // 0x40
	private Material m_OwnedMaterial2; // 0x48
	private TextureIconCDNResource m_NowCDNRes; // 0x50
	private TextureIconCDNResource m_NowCDNRes1; // 0x58
	private bool hasSecondTex; // 0x60
	private bool texture1Download; // 0x61
	private bool texture2Download; // 0x62
	private int m_X; // 0x64
	private int m_Y; // 0x68
	private int m_Z; // 0x6C

	// Methods

	// RVA: 0x442D2D8 Offset: 0x442D2D8 VA: 0x442D2D8
	public void SetDiscolorUI(int x, int y, int z, ResourceID id, ResourceID id2) { }

	// RVA: 0x442DB08 Offset: 0x442DB08 VA: 0x442DB08
	private void InitDiscolorationMatState(bool needInitTex2 = false) { }

	// RVA: 0x442E2D0 Offset: 0x442E2D0 VA: 0x442E2D0
	private void OnEnable() { }

	// RVA: 0x442E330 Offset: 0x442E330 VA: 0x442E330
	private void OnDisable() { }

	// RVA: 0x442E408 Offset: 0x442E408 VA: 0x442E408
	private void OnDestroy() { }

	// RVA: 0x442E8C0 Offset: 0x442E8C0 VA: 0x442E8C0
	private void ReleaseOwnedMaterial(UITexture texture, ref Material material) { }

	// RVA: 0x442E494 Offset: 0x442E494 VA: 0x442E494
	private void UnRegisterCDNUrl() { }

	// RVA: 0x442E15C Offset: 0x442E15C VA: 0x442E15C
	private void PlayAnim() { }

	// RVA: 0x442EA84 Offset: 0x442EA84 VA: 0x442EA84
	private bool CheckTextureCanPlay() { }

	// RVA: 0x442EAF0 Offset: 0x442EAF0 VA: 0x442EAF0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x442EAF8 Offset: 0x442EAF8 VA: 0x442EAF8
	private void <SetDiscolorUI>b__16_0(bool result) { }

	[CompilerGenerated]
	// RVA: 0x442EC7C Offset: 0x442EC7C VA: 0x442EC7C
	private void <SetDiscolorUI>b__16_1(bool result) { }
}
