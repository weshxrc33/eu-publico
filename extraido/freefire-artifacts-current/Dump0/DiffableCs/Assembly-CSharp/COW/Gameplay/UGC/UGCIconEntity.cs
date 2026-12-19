// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCIconEntity : MonoBehaviour // TypeDefIndex: 32990
{

	// Fields
	private UISprite m_sprite; // 0x20
	private UGCPrettySprite3DSize m_autoSize; // 0x28
	private UGCEntityRepItem m_entityComm; // 0x30
	private UGCPresentIconRepItem m_presentIconComm; // 0x38
	private string m_entityID; // 0x40
	private UGCResourceUIAtlas m_resAtlas; // 0x48
	private UGCResourceUIAtlas m_heldAtlasRes; // 0x50
	private bool m_isIgnoreDepth; // 0x58
	private Vector3 m_userScale; // 0x5C
	private Vector3 m_sysScale; // 0x68
	private string m_atlasUUID; // 0x78

	// Methods

	// RVA: 0x57E0E00 Offset: 0x57E0E00 VA: 0x57E0E00
	private void OnColorChanged(int valueNew) { }

	// RVA: 0x57E0EAC Offset: 0x57E0EAC VA: 0x57E0EAC
	private void OnScaleChanged(float valueNew) { }

	// RVA: 0x57E0F28 Offset: 0x57E0F28 VA: 0x57E0F28
	private void OnOffsetChanged(Vector3 valueNew) { }

	// RVA: 0x57E0FE4 Offset: 0x57E0FE4 VA: 0x57E0FE4
	private void OnIgnoreDepthChanged(bool valueNew) { }

	// RVA: 0x57E1088 Offset: 0x57E1088 VA: 0x57E1088
	private void OnAlwaysInScreenChanged(bool valueNew) { }

	// RVA: 0x57E10F8 Offset: 0x57E10F8 VA: 0x57E10F8
	private void UpdateSpriteScale() { }

	// RVA: 0x57E1188 Offset: 0x57E1188 VA: 0x57E1188
	private void OnIconTypeChanged(string valueNew) { }

	// RVA: 0x57E12A0 Offset: 0x57E12A0 VA: 0x57E12A0
	private void ReleaseCurrentAtlasRes() { }

	// RVA: 0x57E132C Offset: 0x57E132C VA: 0x57E132C
	private void OnFollowTargetChanged(string valueNew) { }

	// RVA: 0x57E1430 Offset: 0x57E1430 VA: 0x57E1430
	private void OnIsBillboardChanged(bool valueNew) { }

	// RVA: 0x57E1548 Offset: 0x57E1548 VA: 0x57E1548
	private void OnRotatorChanged(Vector3 valueNew) { }

	// RVA: 0x57E1614 Offset: 0x57E1614 VA: 0x57E1614
	private void OnScaleVectorChanged(Vector3 valueNew) { }

	// RVA: 0x57E16AC Offset: 0x57E16AC VA: 0x57E16AC
	private void OnEnableChanged(bool valueNew) { }

	// RVA: 0x57D2E98 Offset: 0x57D2E98 VA: 0x57D2E98
	public static UGCIconEntity Create(UIPanel iconPanel, string entityID) { }

	// RVA: 0x57E1728 Offset: 0x57E1728 VA: 0x57E1728
	private void OnDestroy() { }

	// RVA: 0x57E2008 Offset: 0x57E2008 VA: 0x57E2008
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x57E20D8 Offset: 0x57E20D8 VA: 0x57E20D8
	private void <OnIconTypeChanged>b__17_0(UGCResourceUIAtlas atlasRes, string spriteName) { }
}
