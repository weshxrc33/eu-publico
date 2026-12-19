// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICreateRoomMapItem : MonoBehaviour // TypeDefIndex: 20300
{

	// Fields
	public UISprite m_MapImg; // 0x20
	public UINetworkTexture m_CDNTexutre; // 0x28
	public UIToggleButton m_MapToggle; // 0x30
	public GameObject m_LockBG; // 0x38
	public UILabel m_MapNameTxt; // 0x40
	public UISprite m_DownloadingIcon; // 0x48
	public UINewDownloadInfoController m_Downloader; // 0x50
	public GameObject HonorChallenge; // 0x58
	public UICheckboxButton CheckBtn; // 0x60
	private bool m_IgnoreHonorChallengeChange; // 0x68
	private uint m_MapID; // 0x6C
	private uint m_GroupMode; // 0x70
	private uint m_GameMode; // 0x74
	private string m_MapName; // 0x78
	public SelectMapItemDelegate fnSelectMapItem; // 0x80

	// Properties
	public uint MapID { get; }
	public uint GameMode { get; }
	public string MapName { get; }

	// Methods

	// RVA: 0x2FFEAD8 Offset: 0x2FFEAD8 VA: 0x2FFEAD8
	public uint get_MapID() { }

	// RVA: 0x2FFEB38 Offset: 0x2FFEB38 VA: 0x2FFEB38
	public uint get_GameMode() { }

	// RVA: 0x2FFEB98 Offset: 0x2FFEB98 VA: 0x2FFEB98
	public string get_MapName() { }

	// RVA: 0x2FFEBF8 Offset: 0x2FFEBF8 VA: 0x2FFEBF8
	public void Start() { }

	// RVA: 0x2FFEE04 Offset: 0x2FFEE04 VA: 0x2FFEE04
	private void OnDestroy() { }

	// RVA: 0x2FFEE7C Offset: 0x2FFEE7C VA: 0x2FFEE7C
	public void SetData(uint mapID, uint gameMode) { }

	// RVA: 0x2FFF490 Offset: 0x2FFF490 VA: 0x2FFF490
	public void SetHonorChallengeGroupMode(uint groupMode) { }

	// RVA: 0x2FFF4FC Offset: 0x2FFF4FC VA: 0x2FFF4FC
	private void Update() { }

	// RVA: 0x2FFEFCC Offset: 0x2FFEFCC VA: 0x2FFEFCC
	public void ClearData() { }

	// RVA: 0x2FFF558 Offset: 0x2FFF558 VA: 0x2FFF558
	public void OnMapToggleSelect() { }

	// RVA: 0x2FFF700 Offset: 0x2FFF700 VA: 0x2FFF700
	public void TryDownLoadMapRes() { }

	// RVA: 0x2FFF164 Offset: 0x2FFF164 VA: 0x2FFF164
	private void RefreshHonorChallengeView() { }

	// RVA: 0x2FFFBD0 Offset: 0x2FFFBD0 VA: 0x2FFFBD0
	private void OnHonorChallengeChanged() { }

	// RVA: 0x2FFF938 Offset: 0x2FFF938 VA: 0x2FFF938
	private void RefreshMapTexture(bool honorChallengeSelected) { }

	// RVA: 0x2FFFDE4 Offset: 0x2FFFDE4 VA: 0x2FFFDE4
	public void .ctor() { }
}
