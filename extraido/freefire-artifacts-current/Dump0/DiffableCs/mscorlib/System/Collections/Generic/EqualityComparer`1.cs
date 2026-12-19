// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[TypeDependency("System.Collections.Generic.ObjectEqualityComparer`1")]
[Serializable]
public abstract class EqualityComparer<T> : IEqualityComparer, IEqualityComparer<T> // TypeDefIndex: 41400
{

	// Fields
	private static EqualityComparer<T> defaultComparer; // 0x0

	// Properties
	public static EqualityComparer<T> Default { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static EqualityComparer<T> get_Default() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7FAC6B4 Offset: 0x7FAC6B4 VA: 0x7FAC6B4
	|-EqualityComparer<ArraySegment<byte>>.get_Default
	|
	|-RVA: 0x7FAD684 Offset: 0x7FAD684 VA: 0x7FAD684
	|-EqualityComparer<IntervalTree.Entry<object>>.get_Default
	|
	|-RVA: 0x7FAE734 Offset: 0x7FAE734 VA: 0x7FAE734
	|-EqualityComparer<KeyValuePair<Bounds, object>>.get_Default
	|
	|-RVA: 0x7FAF76C Offset: 0x7FAF76C VA: 0x7FAF76C
	|-EqualityComparer<KeyValuePair<byte, uint>>.get_Default
	|
	|-RVA: 0x7FB0708 Offset: 0x7FB0708 VA: 0x7FB0708
	|-EqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.get_Default
	|
	|-RVA: 0x7FB1740 Offset: 0x7FB1740 VA: 0x7FB1740
	|-EqualityComparer<KeyValuePair<int, bool>>.get_Default
	|
	|-RVA: 0x7FB26DC Offset: 0x7FB26DC VA: 0x7FB26DC
	|-EqualityComparer<KeyValuePair<int, short>>.get_Default
	|
	|-RVA: 0x7FB3678 Offset: 0x7FB3678 VA: 0x7FB3678
	|-EqualityComparer<KeyValuePair<int, int>>.get_Default
	|
	|-RVA: 0x7FB4614 Offset: 0x7FB4614 VA: 0x7FB4614
	|-EqualityComparer<KeyValuePair<int, object>>.get_Default
	|
	|-RVA: 0x7FB55E4 Offset: 0x7FB55E4 VA: 0x7FB55E4
	|-EqualityComparer<KeyValuePair<int, ResourceID>>.get_Default
	|
	|-RVA: 0x7FB6580 Offset: 0x7FB6580 VA: 0x7FB6580
	|-EqualityComparer<KeyValuePair<int, uint>>.get_Default
	|
	|-RVA: 0x7FB751C Offset: 0x7FB751C VA: 0x7FB751C
	|-EqualityComparer<KeyValuePair<long, object>>.get_Default
	|
	|-RVA: 0x7FB84EC Offset: 0x7FB84EC VA: 0x7FB84EC
	|-EqualityComparer<KeyValuePair<IntPtr, int>>.get_Default
	|
	|-RVA: 0x7FB94BC Offset: 0x7FB94BC VA: 0x7FB94BC
	|-EqualityComparer<KeyValuePair<object, bool>>.get_Default
	|
	|-RVA: 0x7FBA48C Offset: 0x7FBA48C VA: 0x7FBA48C
	|-EqualityComparer<KeyValuePair<object, int>>.get_Default
	|
	|-RVA: 0x7FBB45C Offset: 0x7FBB45C VA: 0x7FBB45C
	|-EqualityComparer<KeyValuePair<object, long>>.get_Default
	|
	|-RVA: 0x7FBC42C Offset: 0x7FBC42C VA: 0x7FBC42C
	|-EqualityComparer<KeyValuePair<object, object>>.get_Default
	|
	|-RVA: 0x7FBD3FC Offset: 0x7FBD3FC VA: 0x7FBD3FC
	|-EqualityComparer<KeyValuePair<object, uint>>.get_Default
	|
	|-RVA: 0x7FBE3CC Offset: 0x7FBE3CC VA: 0x7FBE3CC
	|-EqualityComparer<KeyValuePair<ResourceID, object>>.get_Default
	|
	|-RVA: 0x7FBF39C Offset: 0x7FBF39C VA: 0x7FBF39C
	|-EqualityComparer<KeyValuePair<float, object>>.get_Default
	|
	|-RVA: 0x7FC036C Offset: 0x7FC036C VA: 0x7FC036C
	|-EqualityComparer<KeyValuePair<uint, bool>>.get_Default
	|
	|-RVA: 0x7FC1308 Offset: 0x7FC1308 VA: 0x7FC1308
	|-EqualityComparer<KeyValuePair<uint, int>>.get_Default
	|
	|-RVA: 0x7FC22A4 Offset: 0x7FC22A4 VA: 0x7FC22A4
	|-EqualityComparer<KeyValuePair<uint, object>>.get_Default
	|
	|-RVA: 0x7FC3274 Offset: 0x7FC3274 VA: 0x7FC3274
	|-EqualityComparer<KeyValuePair<uint, uint>>.get_Default
	|
	|-RVA: 0x7FC4210 Offset: 0x7FC4210 VA: 0x7FC4210
	|-EqualityComparer<KeyValuePair<Vector3, float>>.get_Default
	|
	|-RVA: 0x7FC5298 Offset: 0x7FC5298 VA: 0x7FC5298
	|-EqualityComparer<Nullable<bool>>.get_Default
	|
	|-RVA: 0x7FC6258 Offset: 0x7FC6258 VA: 0x7FC6258
	|-EqualityComparer<Nullable<Vector3>>.get_Default
	|
	|-RVA: 0x7FC726C Offset: 0x7FC726C VA: 0x7FC726C
	|-EqualityComparer<Pair<uint, Int32Enum>>.get_Default
	|
	|-RVA: 0x7FC8208 Offset: 0x7FC8208 VA: 0x7FC8208
	|-EqualityComparer<Pair<uint, object>>.get_Default
	|
	|-RVA: 0x7FC91D8 Offset: 0x7FC91D8 VA: 0x7FC91D8
	|-EqualityComparer<Pair<uint, uint>>.get_Default
	|
	|-RVA: 0x7FCA174 Offset: 0x7FCA174 VA: 0x7FCA174
	|-EqualityComparer<ValueTuple<bool>>.get_Default
	|
	|-RVA: 0x7FCB114 Offset: 0x7FCB114 VA: 0x7FCB114
	|-EqualityComparer<ValueTuple<object, object>>.get_Default
	|
	|-RVA: 0x7FCC0E4 Offset: 0x7FCC0E4 VA: 0x7FCC0E4
	|-EqualityComparer<ValueTuple<object, object, float>>.get_Default
	|
	|-RVA: 0x7FCD194 Offset: 0x7FCD194 VA: 0x7FCD194
	|-EqualityComparer<AnimatorClipInfo>.get_Default
	|
	|-RVA: 0x7FCE130 Offset: 0x7FCE130 VA: 0x7FCE130
	|-EqualityComparer<AnimatorClipInfoEx>.get_Default
	|
	|-RVA: 0x7FCF11C Offset: 0x7FCF11C VA: 0x7FCF11C
	|-EqualityComparer<ArrayMetadata>.get_Default
	|
	|-RVA: 0x7FD00EC Offset: 0x7FD00EC VA: 0x7FD00EC
	|-EqualityComparer<ArrayMetadata>.get_Default
	|
	|-RVA: 0x7FD10BC Offset: 0x7FD10BC VA: 0x7FD10BC
	|-EqualityComparer<BoneWeight>.get_Default
	|
	|-RVA: 0x7FD20F4 Offset: 0x7FD20F4 VA: 0x7FD20F4
	|-EqualityComparer<bool>.get_Default
	|
	|-RVA: 0x7FD3094 Offset: 0x7FD3094 VA: 0x7FD3094
	|-EqualityComparer<Bounds>.get_Default
	|
	|-RVA: 0x7FD4144 Offset: 0x7FD4144 VA: 0x7FD4144
	|-EqualityComparer<byte>.get_Default
	|
	|-RVA: 0x7FD50E4 Offset: 0x7FD50E4 VA: 0x7FD50E4
	|-EqualityComparer<char>.get_Default
	|
	|-RVA: 0x7FD6080 Offset: 0x7FD6080 VA: 0x7FD6080
	|-EqualityComparer<Color>.get_Default
	|
	|-RVA: 0x7FD7108 Offset: 0x7FD7108 VA: 0x7FD7108
	|-EqualityComparer<Color32>.get_Default
	|
	|-RVA: 0x7FD80A4 Offset: 0x7FD80A4 VA: 0x7FD80A4
	|-EqualityComparer<CombineInstance>.get_Default
	|
	|-RVA: 0x7FD9248 Offset: 0x7FD9248 VA: 0x7FD9248
	|-EqualityComparer<ConstraintSource>.get_Default
	|
	|-RVA: 0x7FDA218 Offset: 0x7FDA218 VA: 0x7FDA218
	|-EqualityComparer<double>.get_Default
	|
	|-RVA: 0x7FDB1D0 Offset: 0x7FDB1D0 VA: 0x7FDB1D0
	|-EqualityComparer<EntityInfo>.get_Default
	|
	|-RVA: 0x7FDC280 Offset: 0x7FDC280 VA: 0x7FDC280
	|-EqualityComparer<FCoroutine>.get_Default
	|
	|-RVA: 0x7FDD250 Offset: 0x7FDD250 VA: 0x7FDD250
	|-EqualityComparer<Frame>.get_Default
	|
	|-RVA: 0x7FDE288 Offset: 0x7FDE288 VA: 0x7FDE288
	|-EqualityComparer<GCHandle>.get_Default
	|
	|-RVA: 0x7FDF224 Offset: 0x7FDF224 VA: 0x7FDF224
	|-EqualityComparer<HMGPJFPFGNN>.get_Default
	|
	|-RVA: 0x7FE02D4 Offset: 0x7FE02D4 VA: 0x7FE02D4
	|-EqualityComparer<short>.get_Default
	|
	|-RVA: 0x7FE1270 Offset: 0x7FE1270 VA: 0x7FE1270
	|-EqualityComparer<int>.get_Default
	|
	|-RVA: 0x7FE220C Offset: 0x7FE220C VA: 0x7FE220C
	|-EqualityComparer<Int32Enum>.get_Default
	|
	|-RVA: 0x7FE31A8 Offset: 0x7FE31A8 VA: 0x7FE31A8
	|-EqualityComparer<long>.get_Default
	|
	|-RVA: 0x7FE4144 Offset: 0x7FE4144 VA: 0x7FE4144
	|-EqualityComparer<IntPtr>.get_Default
	|
	|-RVA: 0x7FE50E0 Offset: 0x7FE50E0 VA: 0x7FE50E0
	|-EqualityComparer<IntervalNode>.get_Default
	|
	|-RVA: 0x8024BC4 Offset: 0x8024BC4 VA: 0x8024BC4
	|-EqualityComparer<IntervalTreeNode>.get_Default
	|
	|-RVA: 0x8025C74 Offset: 0x8025C74 VA: 0x8025C74
	|-EqualityComparer<Matrix4x4>.get_Default
	|
	|-RVA: 0x8026D2C Offset: 0x8026D2C VA: 0x8026D2C
	|-EqualityComparer<object>.get_Default
	|
	|-RVA: 0x8027CA0 Offset: 0x8027CA0 VA: 0x8027CA0
	|-EqualityComparer<ObjectMetadata>.get_Default
	|
	|-RVA: 0x8028D50 Offset: 0x8028D50 VA: 0x8028D50
	|-EqualityComparer<ObjectMetadata>.get_Default
	|
	|-RVA: 0x8029E00 Offset: 0x8029E00 VA: 0x8029E00
	|-EqualityComparer<Playable>.get_Default
	|
	|-RVA: 0x802ADD0 Offset: 0x802ADD0 VA: 0x802ADD0
	|-EqualityComparer<PlayableBinding>.get_Default
	|
	|-RVA: 0x802BE08 Offset: 0x802BE08 VA: 0x802BE08
	|-EqualityComparer<PlayableGraph>.get_Default
	|
	|-RVA: 0x802CDD8 Offset: 0x802CDD8 VA: 0x802CDD8
	|-EqualityComparer<PropertyMetadata>.get_Default
	|
	|-RVA: 0x802DE88 Offset: 0x802DE88 VA: 0x802DE88
	|-EqualityComparer<PropertyMetadata>.get_Default
	|
	|-RVA: 0x802EF38 Offset: 0x802EF38 VA: 0x802EF38
	|-EqualityComparer<Quaternion>.get_Default
	|
	|-RVA: 0x802FFC0 Offset: 0x802FFC0 VA: 0x802FFC0
	|-EqualityComparer<RaycastHit>.get_Default
	|
	|-RVA: 0x8031078 Offset: 0x8031078 VA: 0x8031078
	|-EqualityComparer<RaycastHit2D>.get_Default
	|
	|-RVA: 0x8032130 Offset: 0x8032130 VA: 0x8032130
	|-EqualityComparer<Rect>.get_Default
	|
	|-RVA: 0x80331B8 Offset: 0x80331B8 VA: 0x80331B8
	|-EqualityComparer<RenderInstancedDataLayout>.get_Default
	|
	|-RVA: 0x8034188 Offset: 0x8034188 VA: 0x8034188
	|-EqualityComparer<ResourceID>.get_Default
	|
	|-RVA: 0x8035124 Offset: 0x8035124 VA: 0x8035124
	|-EqualityComparer<ResourceLocator>.get_Default
	|
	|-RVA: 0x80360F4 Offset: 0x80360F4 VA: 0x80360F4
	|-EqualityComparer<sbyte>.get_Default
	|
	|-RVA: 0x8037094 Offset: 0x8037094 VA: 0x8037094
	|-EqualityComparer<Scene>.get_Default
	|
	|-RVA: 0x8038030 Offset: 0x8038030 VA: 0x8038030
	|-EqualityComparer<float>.get_Default
	|
	|-RVA: 0x8038FE8 Offset: 0x8038FE8 VA: 0x8038FE8
	|-EqualityComparer<SphericalHarmonicsL2>.get_Default
	|
	|-RVA: 0x803A1A4 Offset: 0x803A1A4 VA: 0x803A1A4
	|-EqualityComparer<StringSlice>.get_Default
	|
	|-RVA: 0x803B174 Offset: 0x803B174 VA: 0x803B174
	|-EqualityComparer<SubMeshDescriptor>.get_Default
	|
	|-RVA: 0x803C22C Offset: 0x803C22C VA: 0x803C22C
	|-EqualityComparer<SubmeshInstruction>.get_Default
	|
	|-RVA: 0x803D2E4 Offset: 0x803D2E4 VA: 0x803D2E4
	|-EqualityComparer<TerrainTileCoord>.get_Default
	|
	|-RVA: 0x803E280 Offset: 0x803E280 VA: 0x803E280
	|-EqualityComparer<UGCBytecodeInstruction>.get_Default
	|
	|-RVA: 0x803F330 Offset: 0x803F330 VA: 0x803F330
	|-EqualityComparer<UIVertex>.get_Default
	|
	|-RVA: 0x80404EC Offset: 0x80404EC VA: 0x80404EC
	|-EqualityComparer<UInt128>.get_Default
	|
	|-RVA: 0x80414BC Offset: 0x80414BC VA: 0x80414BC
	|-EqualityComparer<ushort>.get_Default
	|
	|-RVA: 0x8042458 Offset: 0x8042458 VA: 0x8042458
	|-EqualityComparer<uint>.get_Default
	|
	|-RVA: 0x80433F4 Offset: 0x80433F4 VA: 0x80433F4
	|-EqualityComparer<UInt32Enum>.get_Default
	|
	|-RVA: 0x8044390 Offset: 0x8044390 VA: 0x8044390
	|-EqualityComparer<ulong>.get_Default
	|
	|-RVA: 0x804532C Offset: 0x804532C VA: 0x804532C
	|-EqualityComparer<Vector2>.get_Default
	|
	|-RVA: 0x8046314 Offset: 0x8046314 VA: 0x8046314
	|-EqualityComparer<Vector2Int>.get_Default
	|
	|-RVA: 0x80472B0 Offset: 0x80472B0 VA: 0x80472B0
	|-EqualityComparer<Vector3>.get_Default
	|
	|-RVA: 0x8048300 Offset: 0x8048300 VA: 0x8048300
	|-EqualityComparer<Vector4>.get_Default
	|
	|-RVA: 0x8049388 Offset: 0x8049388 VA: 0x8049388
	|-EqualityComparer<VertexAttributeDescriptor>.get_Default
	|
	|-RVA: 0x804A358 Offset: 0x804A358 VA: 0x804A358
	|-EqualityComparer<__Il2CppFullySharedGenericType>.get_Default
	|
	|-RVA: 0x804B708 Offset: 0x804B708 VA: 0x804B708
	|-EqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.get_Default
	|
	|-RVA: 0x804C6D8 Offset: 0x804C6D8 VA: 0x804C6D8
	|-EqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.get_Default
	|
	|-RVA: 0x804DA3C Offset: 0x804DA3C VA: 0x804DA3C
	|-EqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.get_Default
	|
	|-RVA: 0x804EB0C Offset: 0x804EB0C VA: 0x804EB0C
	|-EqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.get_Default
	|
	|-RVA: 0x804FADC Offset: 0x804FADC VA: 0x804FADC
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.get_Default
	|
	|-RVA: 0x8050B94 Offset: 0x8050B94 VA: 0x8050B94
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.get_Default
	|
	|-RVA: 0x8051B64 Offset: 0x8051B64 VA: 0x8051B64
	|-EqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.get_Default
	|
	|-RVA: 0x8052B34 Offset: 0x8052B34 VA: 0x8052B34
	|-EqualityComparer<GrassSystem.GrassBufferInfo>.get_Default
	|
	|-RVA: 0x8053AD0 Offset: 0x8053AD0 VA: 0x8053AD0
	|-EqualityComparer<GrassSystem.GrassInstSimInfo>.get_Default
	|
	|-RVA: 0x8054B08 Offset: 0x8054B08 VA: 0x8054B08
	|-EqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.get_Default
	|
	|-RVA: 0x8055AA4 Offset: 0x8055AA4 VA: 0x8055AA4
	|-EqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.get_Default
	|
	|-RVA: 0x8056B54 Offset: 0x8056B54 VA: 0x8056B54
	|-EqualityComparer<LevelAirdrop.IFMCJJLPJIF>.get_Default
	|
	|-RVA: 0x8057B24 Offset: 0x8057B24 VA: 0x8057B24
	|-EqualityComparer<LightmapStorage.RendererInfo>.get_Default
	|
	|-RVA: 0x8058B5C Offset: 0x8058B5C VA: 0x8058B5C
	|-EqualityComparer<MeteorEffectController.MeteorShowerTime>.get_Default
	|
	|-RVA: 0x8059C0C Offset: 0x8059C0C VA: 0x8059C0C
	|-EqualityComparer<ParticleSystem.MinMaxCurve>.get_Default
	|
	|-RVA: 0x805AC44 Offset: 0x805AC44 VA: 0x805AC44
	|-EqualityComparer<ParticleSystem.Particle>.get_Default
	|
	|-RVA: 0x805BE58 Offset: 0x805BE58 VA: 0x805BE58
	|-EqualityComparer<Player.MHCOMBHKKMK>.get_Default
	|
	|-RVA: 0x805CF10 Offset: 0x805CF10 VA: 0x805CF10
	|-EqualityComparer<PlayerAudioComponent.LACMABJNPLK>.get_Default
	|
	|-RVA: 0x805DEAC Offset: 0x805DEAC VA: 0x805DEAC
	|-EqualityComparer<Regex.CachedCodeEntryKey>.get_Default
	|
	|-RVA: 0x805EF5C Offset: 0x805EF5C VA: 0x805EF5C
	|-EqualityComparer<RegexCharClass.SingleRange>.get_Default
	|
	|-RVA: 0x805FEF8 Offset: 0x805FEF8 VA: 0x805FEF8
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.get_Default
	|
	|-RVA: 0x8060FA8 Offset: 0x8060FA8 VA: 0x8060FA8
	|-EqualityComparer<TypewriterEffect.FadeEntry>.get_Default
	|
	|-RVA: 0x8062058 Offset: 0x8062058 VA: 0x8062058
	|-EqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.get_Default
	|
	|-RVA: 0x8063108 Offset: 0x8063108 VA: 0x8063108
	|-EqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.get_Default
	|
	|-RVA: 0x80640D8 Offset: 0x80640D8 VA: 0x80640D8
	|-EqualityComparer<UGCEditorManager.ExportPendingCallback>.get_Default
	|
	|-RVA: 0x80650A8 Offset: 0x80650A8 VA: 0x80650A8
	|-EqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.get_Default
	|
	|-RVA: 0x8066078 Offset: 0x8066078 VA: 0x8066078
	|-EqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.get_Default
	|
	|-RVA: 0x8067060 Offset: 0x8067060 VA: 0x8067060
	|-EqualityComparer<UICamera.DepthEntry>.get_Default
	|
	|-RVA: 0x8068188 Offset: 0x8068188 VA: 0x8068188
	|-EqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.get_Default
	|
	|-RVA: 0x80692B0 Offset: 0x80692B0 VA: 0x80692B0
	|-EqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.get_Default
	|
	|-RVA: 0x806A454 Offset: 0x806A454 VA: 0x806A454
	|-EqualityComparer<UIHudOBCountController.LikeDisplayData>.get_Default
	|
	|-RVA: 0x806B424 Offset: 0x806B424 VA: 0x806B424
	|-EqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.get_Default
	|
	|-RVA: 0x806C45C Offset: 0x806C45C VA: 0x806C45C
	|-EqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.get_Default
	|
	|-RVA: 0x806D494 Offset: 0x806D494 VA: 0x806D494
	|-EqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.get_Default
	|
	|-RVA: 0x806E430 Offset: 0x806E430 VA: 0x806E430
	|-EqualityComparer<UINIP26SYSStarBoardController.BoardSound>.get_Default
	|
	|-RVA: 0x806F3E8 Offset: 0x806F3E8 VA: 0x806F3E8
	|-EqualityComparer<UIPanel.NativeDrawCallRange>.get_Default
	|
	|-RVA: 0x8070420 Offset: 0x8070420 VA: 0x8070420
	|-EqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.get_Default
	|
	|-RVA: 0x8071548 Offset: 0x8071548 VA: 0x8071548
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.get_Default
	|
	|-RVA: 0x80725F8 Offset: 0x80725F8 VA: 0x80725F8
	|-EqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.get_Default
	*/

	// RVA: -1 Offset: -1
	private static EqualityComparer<T> CreateComparer() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7FAC880 Offset: 0x7FAC880 VA: 0x7FAC880
	|-EqualityComparer<ArraySegment<byte>>.CreateComparer
	|
	|-RVA: 0x7FAD850 Offset: 0x7FAD850 VA: 0x7FAD850
	|-EqualityComparer<IntervalTree.Entry<object>>.CreateComparer
	|
	|-RVA: 0x7FAE900 Offset: 0x7FAE900 VA: 0x7FAE900
	|-EqualityComparer<KeyValuePair<Bounds, object>>.CreateComparer
	|
	|-RVA: 0x7FAF938 Offset: 0x7FAF938 VA: 0x7FAF938
	|-EqualityComparer<KeyValuePair<byte, uint>>.CreateComparer
	|
	|-RVA: 0x7FB08D4 Offset: 0x7FB08D4 VA: 0x7FB08D4
	|-EqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.CreateComparer
	|
	|-RVA: 0x7FB190C Offset: 0x7FB190C VA: 0x7FB190C
	|-EqualityComparer<KeyValuePair<int, bool>>.CreateComparer
	|
	|-RVA: 0x7FB28A8 Offset: 0x7FB28A8 VA: 0x7FB28A8
	|-EqualityComparer<KeyValuePair<int, short>>.CreateComparer
	|
	|-RVA: 0x7FB3844 Offset: 0x7FB3844 VA: 0x7FB3844
	|-EqualityComparer<KeyValuePair<int, int>>.CreateComparer
	|
	|-RVA: 0x7FB47E0 Offset: 0x7FB47E0 VA: 0x7FB47E0
	|-EqualityComparer<KeyValuePair<int, object>>.CreateComparer
	|
	|-RVA: 0x7FB57B0 Offset: 0x7FB57B0 VA: 0x7FB57B0
	|-EqualityComparer<KeyValuePair<int, ResourceID>>.CreateComparer
	|
	|-RVA: 0x7FB674C Offset: 0x7FB674C VA: 0x7FB674C
	|-EqualityComparer<KeyValuePair<int, uint>>.CreateComparer
	|
	|-RVA: 0x7FB76E8 Offset: 0x7FB76E8 VA: 0x7FB76E8
	|-EqualityComparer<KeyValuePair<long, object>>.CreateComparer
	|
	|-RVA: 0x7FB86B8 Offset: 0x7FB86B8 VA: 0x7FB86B8
	|-EqualityComparer<KeyValuePair<IntPtr, int>>.CreateComparer
	|
	|-RVA: 0x7FB9688 Offset: 0x7FB9688 VA: 0x7FB9688
	|-EqualityComparer<KeyValuePair<object, bool>>.CreateComparer
	|
	|-RVA: 0x7FBA658 Offset: 0x7FBA658 VA: 0x7FBA658
	|-EqualityComparer<KeyValuePair<object, int>>.CreateComparer
	|
	|-RVA: 0x7FBB628 Offset: 0x7FBB628 VA: 0x7FBB628
	|-EqualityComparer<KeyValuePair<object, long>>.CreateComparer
	|
	|-RVA: 0x7FBC5F8 Offset: 0x7FBC5F8 VA: 0x7FBC5F8
	|-EqualityComparer<KeyValuePair<object, object>>.CreateComparer
	|
	|-RVA: 0x7FBD5C8 Offset: 0x7FBD5C8 VA: 0x7FBD5C8
	|-EqualityComparer<KeyValuePair<object, uint>>.CreateComparer
	|
	|-RVA: 0x7FBE598 Offset: 0x7FBE598 VA: 0x7FBE598
	|-EqualityComparer<KeyValuePair<ResourceID, object>>.CreateComparer
	|
	|-RVA: 0x7FBF568 Offset: 0x7FBF568 VA: 0x7FBF568
	|-EqualityComparer<KeyValuePair<float, object>>.CreateComparer
	|
	|-RVA: 0x7FC0538 Offset: 0x7FC0538 VA: 0x7FC0538
	|-EqualityComparer<KeyValuePair<uint, bool>>.CreateComparer
	|
	|-RVA: 0x7FC14D4 Offset: 0x7FC14D4 VA: 0x7FC14D4
	|-EqualityComparer<KeyValuePair<uint, int>>.CreateComparer
	|
	|-RVA: 0x7FC2470 Offset: 0x7FC2470 VA: 0x7FC2470
	|-EqualityComparer<KeyValuePair<uint, object>>.CreateComparer
	|
	|-RVA: 0x7FC3440 Offset: 0x7FC3440 VA: 0x7FC3440
	|-EqualityComparer<KeyValuePair<uint, uint>>.CreateComparer
	|
	|-RVA: 0x7FC43DC Offset: 0x7FC43DC VA: 0x7FC43DC
	|-EqualityComparer<KeyValuePair<Vector3, float>>.CreateComparer
	|
	|-RVA: 0x7FC5464 Offset: 0x7FC5464 VA: 0x7FC5464
	|-EqualityComparer<Nullable<bool>>.CreateComparer
	|
	|-RVA: 0x7FC6424 Offset: 0x7FC6424 VA: 0x7FC6424
	|-EqualityComparer<Nullable<Vector3>>.CreateComparer
	|
	|-RVA: 0x7FC7438 Offset: 0x7FC7438 VA: 0x7FC7438
	|-EqualityComparer<Pair<uint, Int32Enum>>.CreateComparer
	|
	|-RVA: 0x7FC83D4 Offset: 0x7FC83D4 VA: 0x7FC83D4
	|-EqualityComparer<Pair<uint, object>>.CreateComparer
	|
	|-RVA: 0x7FC93A4 Offset: 0x7FC93A4 VA: 0x7FC93A4
	|-EqualityComparer<Pair<uint, uint>>.CreateComparer
	|
	|-RVA: 0x7FCA340 Offset: 0x7FCA340 VA: 0x7FCA340
	|-EqualityComparer<ValueTuple<bool>>.CreateComparer
	|
	|-RVA: 0x7FCB2E0 Offset: 0x7FCB2E0 VA: 0x7FCB2E0
	|-EqualityComparer<ValueTuple<object, object>>.CreateComparer
	|
	|-RVA: 0x7FCC2B0 Offset: 0x7FCC2B0 VA: 0x7FCC2B0
	|-EqualityComparer<ValueTuple<object, object, float>>.CreateComparer
	|
	|-RVA: 0x7FCD360 Offset: 0x7FCD360 VA: 0x7FCD360
	|-EqualityComparer<AnimatorClipInfo>.CreateComparer
	|
	|-RVA: 0x7FCE2FC Offset: 0x7FCE2FC VA: 0x7FCE2FC
	|-EqualityComparer<AnimatorClipInfoEx>.CreateComparer
	|
	|-RVA: 0x7FCF2E8 Offset: 0x7FCF2E8 VA: 0x7FCF2E8
	|-EqualityComparer<ArrayMetadata>.CreateComparer
	|
	|-RVA: 0x7FD02B8 Offset: 0x7FD02B8 VA: 0x7FD02B8
	|-EqualityComparer<ArrayMetadata>.CreateComparer
	|
	|-RVA: 0x7FD1288 Offset: 0x7FD1288 VA: 0x7FD1288
	|-EqualityComparer<BoneWeight>.CreateComparer
	|
	|-RVA: 0x7FD22C0 Offset: 0x7FD22C0 VA: 0x7FD22C0
	|-EqualityComparer<bool>.CreateComparer
	|
	|-RVA: 0x7FD3260 Offset: 0x7FD3260 VA: 0x7FD3260
	|-EqualityComparer<Bounds>.CreateComparer
	|
	|-RVA: 0x7FD4310 Offset: 0x7FD4310 VA: 0x7FD4310
	|-EqualityComparer<byte>.CreateComparer
	|
	|-RVA: 0x7FD52B0 Offset: 0x7FD52B0 VA: 0x7FD52B0
	|-EqualityComparer<char>.CreateComparer
	|
	|-RVA: 0x7FD624C Offset: 0x7FD624C VA: 0x7FD624C
	|-EqualityComparer<Color>.CreateComparer
	|
	|-RVA: 0x7FD72D4 Offset: 0x7FD72D4 VA: 0x7FD72D4
	|-EqualityComparer<Color32>.CreateComparer
	|
	|-RVA: 0x7FD8270 Offset: 0x7FD8270 VA: 0x7FD8270
	|-EqualityComparer<CombineInstance>.CreateComparer
	|
	|-RVA: 0x7FD9414 Offset: 0x7FD9414 VA: 0x7FD9414
	|-EqualityComparer<ConstraintSource>.CreateComparer
	|
	|-RVA: 0x7FDA3E4 Offset: 0x7FDA3E4 VA: 0x7FDA3E4
	|-EqualityComparer<double>.CreateComparer
	|
	|-RVA: 0x7FDB39C Offset: 0x7FDB39C VA: 0x7FDB39C
	|-EqualityComparer<EntityInfo>.CreateComparer
	|
	|-RVA: 0x7FDC44C Offset: 0x7FDC44C VA: 0x7FDC44C
	|-EqualityComparer<FCoroutine>.CreateComparer
	|
	|-RVA: 0x7FDD41C Offset: 0x7FDD41C VA: 0x7FDD41C
	|-EqualityComparer<Frame>.CreateComparer
	|
	|-RVA: 0x7FDE454 Offset: 0x7FDE454 VA: 0x7FDE454
	|-EqualityComparer<GCHandle>.CreateComparer
	|
	|-RVA: 0x7FDF3F0 Offset: 0x7FDF3F0 VA: 0x7FDF3F0
	|-EqualityComparer<HMGPJFPFGNN>.CreateComparer
	|
	|-RVA: 0x7FE04A0 Offset: 0x7FE04A0 VA: 0x7FE04A0
	|-EqualityComparer<short>.CreateComparer
	|
	|-RVA: 0x7FE143C Offset: 0x7FE143C VA: 0x7FE143C
	|-EqualityComparer<int>.CreateComparer
	|
	|-RVA: 0x7FE23D8 Offset: 0x7FE23D8 VA: 0x7FE23D8
	|-EqualityComparer<Int32Enum>.CreateComparer
	|
	|-RVA: 0x7FE3374 Offset: 0x7FE3374 VA: 0x7FE3374
	|-EqualityComparer<long>.CreateComparer
	|
	|-RVA: 0x7FE4310 Offset: 0x7FE4310 VA: 0x7FE4310
	|-EqualityComparer<IntPtr>.CreateComparer
	|
	|-RVA: 0x7FE52AC Offset: 0x7FE52AC VA: 0x7FE52AC
	|-EqualityComparer<IntervalNode>.CreateComparer
	|
	|-RVA: 0x8024D90 Offset: 0x8024D90 VA: 0x8024D90
	|-EqualityComparer<IntervalTreeNode>.CreateComparer
	|
	|-RVA: 0x8025E40 Offset: 0x8025E40 VA: 0x8025E40
	|-EqualityComparer<Matrix4x4>.CreateComparer
	|
	|-RVA: 0x8026EF8 Offset: 0x8026EF8 VA: 0x8026EF8
	|-EqualityComparer<object>.CreateComparer
	|
	|-RVA: 0x8027E6C Offset: 0x8027E6C VA: 0x8027E6C
	|-EqualityComparer<ObjectMetadata>.CreateComparer
	|
	|-RVA: 0x8028F1C Offset: 0x8028F1C VA: 0x8028F1C
	|-EqualityComparer<ObjectMetadata>.CreateComparer
	|
	|-RVA: 0x8029FCC Offset: 0x8029FCC VA: 0x8029FCC
	|-EqualityComparer<Playable>.CreateComparer
	|
	|-RVA: 0x802AF9C Offset: 0x802AF9C VA: 0x802AF9C
	|-EqualityComparer<PlayableBinding>.CreateComparer
	|
	|-RVA: 0x802BFD4 Offset: 0x802BFD4 VA: 0x802BFD4
	|-EqualityComparer<PlayableGraph>.CreateComparer
	|
	|-RVA: 0x802CFA4 Offset: 0x802CFA4 VA: 0x802CFA4
	|-EqualityComparer<PropertyMetadata>.CreateComparer
	|
	|-RVA: 0x802E054 Offset: 0x802E054 VA: 0x802E054
	|-EqualityComparer<PropertyMetadata>.CreateComparer
	|
	|-RVA: 0x802F104 Offset: 0x802F104 VA: 0x802F104
	|-EqualityComparer<Quaternion>.CreateComparer
	|
	|-RVA: 0x803018C Offset: 0x803018C VA: 0x803018C
	|-EqualityComparer<RaycastHit>.CreateComparer
	|
	|-RVA: 0x8031244 Offset: 0x8031244 VA: 0x8031244
	|-EqualityComparer<RaycastHit2D>.CreateComparer
	|
	|-RVA: 0x80322FC Offset: 0x80322FC VA: 0x80322FC
	|-EqualityComparer<Rect>.CreateComparer
	|
	|-RVA: 0x8033384 Offset: 0x8033384 VA: 0x8033384
	|-EqualityComparer<RenderInstancedDataLayout>.CreateComparer
	|
	|-RVA: 0x8034354 Offset: 0x8034354 VA: 0x8034354
	|-EqualityComparer<ResourceID>.CreateComparer
	|
	|-RVA: 0x80352F0 Offset: 0x80352F0 VA: 0x80352F0
	|-EqualityComparer<ResourceLocator>.CreateComparer
	|
	|-RVA: 0x80362C0 Offset: 0x80362C0 VA: 0x80362C0
	|-EqualityComparer<sbyte>.CreateComparer
	|
	|-RVA: 0x8037260 Offset: 0x8037260 VA: 0x8037260
	|-EqualityComparer<Scene>.CreateComparer
	|
	|-RVA: 0x80381FC Offset: 0x80381FC VA: 0x80381FC
	|-EqualityComparer<float>.CreateComparer
	|
	|-RVA: 0x80391B4 Offset: 0x80391B4 VA: 0x80391B4
	|-EqualityComparer<SphericalHarmonicsL2>.CreateComparer
	|
	|-RVA: 0x803A370 Offset: 0x803A370 VA: 0x803A370
	|-EqualityComparer<StringSlice>.CreateComparer
	|
	|-RVA: 0x803B340 Offset: 0x803B340 VA: 0x803B340
	|-EqualityComparer<SubMeshDescriptor>.CreateComparer
	|
	|-RVA: 0x803C3F8 Offset: 0x803C3F8 VA: 0x803C3F8
	|-EqualityComparer<SubmeshInstruction>.CreateComparer
	|
	|-RVA: 0x803D4B0 Offset: 0x803D4B0 VA: 0x803D4B0
	|-EqualityComparer<TerrainTileCoord>.CreateComparer
	|
	|-RVA: 0x803E44C Offset: 0x803E44C VA: 0x803E44C
	|-EqualityComparer<UGCBytecodeInstruction>.CreateComparer
	|
	|-RVA: 0x803F4FC Offset: 0x803F4FC VA: 0x803F4FC
	|-EqualityComparer<UIVertex>.CreateComparer
	|
	|-RVA: 0x80406B8 Offset: 0x80406B8 VA: 0x80406B8
	|-EqualityComparer<UInt128>.CreateComparer
	|
	|-RVA: 0x8041688 Offset: 0x8041688 VA: 0x8041688
	|-EqualityComparer<ushort>.CreateComparer
	|
	|-RVA: 0x8042624 Offset: 0x8042624 VA: 0x8042624
	|-EqualityComparer<uint>.CreateComparer
	|
	|-RVA: 0x80435C0 Offset: 0x80435C0 VA: 0x80435C0
	|-EqualityComparer<UInt32Enum>.CreateComparer
	|
	|-RVA: 0x804455C Offset: 0x804455C VA: 0x804455C
	|-EqualityComparer<ulong>.CreateComparer
	|
	|-RVA: 0x80454F8 Offset: 0x80454F8 VA: 0x80454F8
	|-EqualityComparer<Vector2>.CreateComparer
	|
	|-RVA: 0x80464E0 Offset: 0x80464E0 VA: 0x80464E0
	|-EqualityComparer<Vector2Int>.CreateComparer
	|
	|-RVA: 0x804747C Offset: 0x804747C VA: 0x804747C
	|-EqualityComparer<Vector3>.CreateComparer
	|
	|-RVA: 0x80484CC Offset: 0x80484CC VA: 0x80484CC
	|-EqualityComparer<Vector4>.CreateComparer
	|
	|-RVA: 0x8049554 Offset: 0x8049554 VA: 0x8049554
	|-EqualityComparer<VertexAttributeDescriptor>.CreateComparer
	|
	|-RVA: 0x804A584 Offset: 0x804A584 VA: 0x804A584
	|-EqualityComparer<__Il2CppFullySharedGenericType>.CreateComparer
	|
	|-RVA: 0x804B8D4 Offset: 0x804B8D4 VA: 0x804B8D4
	|-EqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.CreateComparer
	|
	|-RVA: 0x804C8A4 Offset: 0x804C8A4 VA: 0x804C8A4
	|-EqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.CreateComparer
	|
	|-RVA: 0x804DC08 Offset: 0x804DC08 VA: 0x804DC08
	|-EqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.CreateComparer
	|
	|-RVA: 0x804ECD8 Offset: 0x804ECD8 VA: 0x804ECD8
	|-EqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.CreateComparer
	|
	|-RVA: 0x804FCA8 Offset: 0x804FCA8 VA: 0x804FCA8
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.CreateComparer
	|
	|-RVA: 0x8050D60 Offset: 0x8050D60 VA: 0x8050D60
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.CreateComparer
	|
	|-RVA: 0x8051D30 Offset: 0x8051D30 VA: 0x8051D30
	|-EqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.CreateComparer
	|
	|-RVA: 0x8052D00 Offset: 0x8052D00 VA: 0x8052D00
	|-EqualityComparer<GrassSystem.GrassBufferInfo>.CreateComparer
	|
	|-RVA: 0x8053C9C Offset: 0x8053C9C VA: 0x8053C9C
	|-EqualityComparer<GrassSystem.GrassInstSimInfo>.CreateComparer
	|
	|-RVA: 0x8054CD4 Offset: 0x8054CD4 VA: 0x8054CD4
	|-EqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.CreateComparer
	|
	|-RVA: 0x8055C70 Offset: 0x8055C70 VA: 0x8055C70
	|-EqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.CreateComparer
	|
	|-RVA: 0x8056D20 Offset: 0x8056D20 VA: 0x8056D20
	|-EqualityComparer<LevelAirdrop.IFMCJJLPJIF>.CreateComparer
	|
	|-RVA: 0x8057CF0 Offset: 0x8057CF0 VA: 0x8057CF0
	|-EqualityComparer<LightmapStorage.RendererInfo>.CreateComparer
	|
	|-RVA: 0x8058D28 Offset: 0x8058D28 VA: 0x8058D28
	|-EqualityComparer<MeteorEffectController.MeteorShowerTime>.CreateComparer
	|
	|-RVA: 0x8059DD8 Offset: 0x8059DD8 VA: 0x8059DD8
	|-EqualityComparer<ParticleSystem.MinMaxCurve>.CreateComparer
	|
	|-RVA: 0x805AE10 Offset: 0x805AE10 VA: 0x805AE10
	|-EqualityComparer<ParticleSystem.Particle>.CreateComparer
	|
	|-RVA: 0x805C024 Offset: 0x805C024 VA: 0x805C024
	|-EqualityComparer<Player.MHCOMBHKKMK>.CreateComparer
	|
	|-RVA: 0x805D0DC Offset: 0x805D0DC VA: 0x805D0DC
	|-EqualityComparer<PlayerAudioComponent.LACMABJNPLK>.CreateComparer
	|
	|-RVA: 0x805E078 Offset: 0x805E078 VA: 0x805E078
	|-EqualityComparer<Regex.CachedCodeEntryKey>.CreateComparer
	|
	|-RVA: 0x805F128 Offset: 0x805F128 VA: 0x805F128
	|-EqualityComparer<RegexCharClass.SingleRange>.CreateComparer
	|
	|-RVA: 0x80600C4 Offset: 0x80600C4 VA: 0x80600C4
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.CreateComparer
	|
	|-RVA: 0x8061174 Offset: 0x8061174 VA: 0x8061174
	|-EqualityComparer<TypewriterEffect.FadeEntry>.CreateComparer
	|
	|-RVA: 0x8062224 Offset: 0x8062224 VA: 0x8062224
	|-EqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.CreateComparer
	|
	|-RVA: 0x80632D4 Offset: 0x80632D4 VA: 0x80632D4
	|-EqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.CreateComparer
	|
	|-RVA: 0x80642A4 Offset: 0x80642A4 VA: 0x80642A4
	|-EqualityComparer<UGCEditorManager.ExportPendingCallback>.CreateComparer
	|
	|-RVA: 0x8065274 Offset: 0x8065274 VA: 0x8065274
	|-EqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.CreateComparer
	|
	|-RVA: 0x8066244 Offset: 0x8066244 VA: 0x8066244
	|-EqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.CreateComparer
	|
	|-RVA: 0x806722C Offset: 0x806722C VA: 0x806722C
	|-EqualityComparer<UICamera.DepthEntry>.CreateComparer
	|
	|-RVA: 0x8068354 Offset: 0x8068354 VA: 0x8068354
	|-EqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.CreateComparer
	|
	|-RVA: 0x806947C Offset: 0x806947C VA: 0x806947C
	|-EqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.CreateComparer
	|
	|-RVA: 0x806A620 Offset: 0x806A620 VA: 0x806A620
	|-EqualityComparer<UIHudOBCountController.LikeDisplayData>.CreateComparer
	|
	|-RVA: 0x806B5F0 Offset: 0x806B5F0 VA: 0x806B5F0
	|-EqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.CreateComparer
	|
	|-RVA: 0x806C628 Offset: 0x806C628 VA: 0x806C628
	|-EqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.CreateComparer
	|
	|-RVA: 0x806D660 Offset: 0x806D660 VA: 0x806D660
	|-EqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.CreateComparer
	|
	|-RVA: 0x806E5FC Offset: 0x806E5FC VA: 0x806E5FC
	|-EqualityComparer<UINIP26SYSStarBoardController.BoardSound>.CreateComparer
	|
	|-RVA: 0x806F5B4 Offset: 0x806F5B4 VA: 0x806F5B4
	|-EqualityComparer<UIPanel.NativeDrawCallRange>.CreateComparer
	|
	|-RVA: 0x80705EC Offset: 0x80705EC VA: 0x80705EC
	|-EqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.CreateComparer
	|
	|-RVA: 0x8071714 Offset: 0x8071714 VA: 0x8071714
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.CreateComparer
	|
	|-RVA: 0x80727C4 Offset: 0x80727C4 VA: 0x80727C4
	|-EqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.CreateComparer
	*/

	//  Slot: 8
	public abstract bool Equals(T x, T y);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-EqualityComparer<__Il2CppFullySharedGenericType>.Equals
	*/

	//  Slot: 9
	public abstract int GetHashCode(T obj);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-EqualityComparer<__Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 10
	internal virtual int IndexOf(T[] array, T value, int startIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7FAD144 Offset: 0x7FAD144 VA: 0x7FAD144
	|-EqualityComparer<ArraySegment<byte>>.IndexOf
	|
	|-RVA: 0x7FAE114 Offset: 0x7FAE114 VA: 0x7FAE114
	|-EqualityComparer<IntervalTree.Entry<object>>.IndexOf
	|
	|-RVA: 0x7FAF1C4 Offset: 0x7FAF1C4 VA: 0x7FAF1C4
	|-EqualityComparer<KeyValuePair<Bounds, object>>.IndexOf
	|
	|-RVA: 0x7FB01FC Offset: 0x7FB01FC VA: 0x7FB01FC
	|-EqualityComparer<KeyValuePair<byte, uint>>.IndexOf
	|
	|-RVA: 0x7FB1198 Offset: 0x7FB1198 VA: 0x7FB1198
	|-EqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.IndexOf
	|
	|-RVA: 0x7FB21D0 Offset: 0x7FB21D0 VA: 0x7FB21D0
	|-EqualityComparer<KeyValuePair<int, bool>>.IndexOf
	|
	|-RVA: 0x7FB316C Offset: 0x7FB316C VA: 0x7FB316C
	|-EqualityComparer<KeyValuePair<int, short>>.IndexOf
	|
	|-RVA: 0x7FB4108 Offset: 0x7FB4108 VA: 0x7FB4108
	|-EqualityComparer<KeyValuePair<int, int>>.IndexOf
	|
	|-RVA: 0x7FB50A4 Offset: 0x7FB50A4 VA: 0x7FB50A4
	|-EqualityComparer<KeyValuePair<int, object>>.IndexOf
	|
	|-RVA: 0x7FB6074 Offset: 0x7FB6074 VA: 0x7FB6074
	|-EqualityComparer<KeyValuePair<int, ResourceID>>.IndexOf
	|
	|-RVA: 0x7FB7010 Offset: 0x7FB7010 VA: 0x7FB7010
	|-EqualityComparer<KeyValuePair<int, uint>>.IndexOf
	|
	|-RVA: 0x7FB7FAC Offset: 0x7FB7FAC VA: 0x7FB7FAC
	|-EqualityComparer<KeyValuePair<long, object>>.IndexOf
	|
	|-RVA: 0x7FB8F7C Offset: 0x7FB8F7C VA: 0x7FB8F7C
	|-EqualityComparer<KeyValuePair<IntPtr, int>>.IndexOf
	|
	|-RVA: 0x7FB9F4C Offset: 0x7FB9F4C VA: 0x7FB9F4C
	|-EqualityComparer<KeyValuePair<object, bool>>.IndexOf
	|
	|-RVA: 0x7FBAF1C Offset: 0x7FBAF1C VA: 0x7FBAF1C
	|-EqualityComparer<KeyValuePair<object, int>>.IndexOf
	|
	|-RVA: 0x7FBBEEC Offset: 0x7FBBEEC VA: 0x7FBBEEC
	|-EqualityComparer<KeyValuePair<object, long>>.IndexOf
	|
	|-RVA: 0x7FBCEBC Offset: 0x7FBCEBC VA: 0x7FBCEBC
	|-EqualityComparer<KeyValuePair<object, object>>.IndexOf
	|
	|-RVA: 0x7FBDE8C Offset: 0x7FBDE8C VA: 0x7FBDE8C
	|-EqualityComparer<KeyValuePair<object, uint>>.IndexOf
	|
	|-RVA: 0x7FBEE5C Offset: 0x7FBEE5C VA: 0x7FBEE5C
	|-EqualityComparer<KeyValuePair<ResourceID, object>>.IndexOf
	|
	|-RVA: 0x7FBFE2C Offset: 0x7FBFE2C VA: 0x7FBFE2C
	|-EqualityComparer<KeyValuePair<float, object>>.IndexOf
	|
	|-RVA: 0x7FC0DFC Offset: 0x7FC0DFC VA: 0x7FC0DFC
	|-EqualityComparer<KeyValuePair<uint, bool>>.IndexOf
	|
	|-RVA: 0x7FC1D98 Offset: 0x7FC1D98 VA: 0x7FC1D98
	|-EqualityComparer<KeyValuePair<uint, int>>.IndexOf
	|
	|-RVA: 0x7FC2D34 Offset: 0x7FC2D34 VA: 0x7FC2D34
	|-EqualityComparer<KeyValuePair<uint, object>>.IndexOf
	|
	|-RVA: 0x7FC3D04 Offset: 0x7FC3D04 VA: 0x7FC3D04
	|-EqualityComparer<KeyValuePair<uint, uint>>.IndexOf
	|
	|-RVA: 0x7FC4CA0 Offset: 0x7FC4CA0 VA: 0x7FC4CA0
	|-EqualityComparer<KeyValuePair<Vector3, float>>.IndexOf
	|
	|-RVA: 0x7FC5D28 Offset: 0x7FC5D28 VA: 0x7FC5D28
	|-EqualityComparer<Nullable<bool>>.IndexOf
	|
	|-RVA: 0x7FC6CE8 Offset: 0x7FC6CE8 VA: 0x7FC6CE8
	|-EqualityComparer<Nullable<Vector3>>.IndexOf
	|
	|-RVA: 0x7FC7CFC Offset: 0x7FC7CFC VA: 0x7FC7CFC
	|-EqualityComparer<Pair<uint, Int32Enum>>.IndexOf
	|
	|-RVA: 0x7FC8C98 Offset: 0x7FC8C98 VA: 0x7FC8C98
	|-EqualityComparer<Pair<uint, object>>.IndexOf
	|
	|-RVA: 0x7FC9C68 Offset: 0x7FC9C68 VA: 0x7FC9C68
	|-EqualityComparer<Pair<uint, uint>>.IndexOf
	|
	|-RVA: 0x7FCAC04 Offset: 0x7FCAC04 VA: 0x7FCAC04
	|-EqualityComparer<ValueTuple<bool>>.IndexOf
	|
	|-RVA: 0x7FCBBA4 Offset: 0x7FCBBA4 VA: 0x7FCBBA4
	|-EqualityComparer<ValueTuple<object, object>>.IndexOf
	|
	|-RVA: 0x7FCCB74 Offset: 0x7FCCB74 VA: 0x7FCCB74
	|-EqualityComparer<ValueTuple<object, object, float>>.IndexOf
	|
	|-RVA: 0x7FCDC24 Offset: 0x7FCDC24 VA: 0x7FCDC24
	|-EqualityComparer<AnimatorClipInfo>.IndexOf
	|
	|-RVA: 0x7FCEBC0 Offset: 0x7FCEBC0 VA: 0x7FCEBC0
	|-EqualityComparer<AnimatorClipInfoEx>.IndexOf
	|
	|-RVA: 0x7FCFBAC Offset: 0x7FCFBAC VA: 0x7FCFBAC
	|-EqualityComparer<ArrayMetadata>.IndexOf
	|
	|-RVA: 0x7FD0B7C Offset: 0x7FD0B7C VA: 0x7FD0B7C
	|-EqualityComparer<ArrayMetadata>.IndexOf
	|
	|-RVA: 0x7FD1B4C Offset: 0x7FD1B4C VA: 0x7FD1B4C
	|-EqualityComparer<BoneWeight>.IndexOf
	|
	|-RVA: 0x7FD2B84 Offset: 0x7FD2B84 VA: 0x7FD2B84
	|-EqualityComparer<bool>.IndexOf
	|
	|-RVA: 0x7FD3B24 Offset: 0x7FD3B24 VA: 0x7FD3B24
	|-EqualityComparer<Bounds>.IndexOf
	|
	|-RVA: 0x7FD4BD4 Offset: 0x7FD4BD4 VA: 0x7FD4BD4
	|-EqualityComparer<byte>.IndexOf
	|
	|-RVA: 0x7FD5B74 Offset: 0x7FD5B74 VA: 0x7FD5B74
	|-EqualityComparer<char>.IndexOf
	|
	|-RVA: 0x7FD6B10 Offset: 0x7FD6B10 VA: 0x7FD6B10
	|-EqualityComparer<Color>.IndexOf
	|
	|-RVA: 0x7FD7B98 Offset: 0x7FD7B98 VA: 0x7FD7B98
	|-EqualityComparer<Color32>.IndexOf
	|
	|-RVA: 0x7FD8B34 Offset: 0x7FD8B34 VA: 0x7FD8B34
	|-EqualityComparer<CombineInstance>.IndexOf
	|
	|-RVA: 0x7FD9CD8 Offset: 0x7FD9CD8 VA: 0x7FD9CD8
	|-EqualityComparer<ConstraintSource>.IndexOf
	|
	|-RVA: 0x7FDACA8 Offset: 0x7FDACA8 VA: 0x7FDACA8
	|-EqualityComparer<double>.IndexOf
	|
	|-RVA: 0x7FDBC60 Offset: 0x7FDBC60 VA: 0x7FDBC60
	|-EqualityComparer<EntityInfo>.IndexOf
	|
	|-RVA: 0x7FDCD10 Offset: 0x7FDCD10 VA: 0x7FDCD10
	|-EqualityComparer<FCoroutine>.IndexOf
	|
	|-RVA: 0x7FDDCE0 Offset: 0x7FDDCE0 VA: 0x7FDDCE0
	|-EqualityComparer<Frame>.IndexOf
	|
	|-RVA: 0x7FDED18 Offset: 0x7FDED18 VA: 0x7FDED18
	|-EqualityComparer<GCHandle>.IndexOf
	|
	|-RVA: 0x7FDFCB4 Offset: 0x7FDFCB4 VA: 0x7FDFCB4
	|-EqualityComparer<HMGPJFPFGNN>.IndexOf
	|
	|-RVA: 0x7FE0D64 Offset: 0x7FE0D64 VA: 0x7FE0D64
	|-EqualityComparer<short>.IndexOf
	|
	|-RVA: 0x7FE1D00 Offset: 0x7FE1D00 VA: 0x7FE1D00
	|-EqualityComparer<int>.IndexOf
	|
	|-RVA: 0x7FE2C9C Offset: 0x7FE2C9C VA: 0x7FE2C9C
	|-EqualityComparer<Int32Enum>.IndexOf
	|
	|-RVA: 0x7FE3C38 Offset: 0x7FE3C38 VA: 0x7FE3C38
	|-EqualityComparer<long>.IndexOf
	|
	|-RVA: 0x7FE4BD4 Offset: 0x7FE4BD4 VA: 0x7FE4BD4
	|-EqualityComparer<IntPtr>.IndexOf
	|
	|-RVA: 0x7FE5B70 Offset: 0x7FE5B70 VA: 0x7FE5B70
	|-EqualityComparer<IntervalNode>.IndexOf
	|
	|-RVA: 0x8025654 Offset: 0x8025654 VA: 0x8025654
	|-EqualityComparer<IntervalTreeNode>.IndexOf
	|
	|-RVA: 0x8026704 Offset: 0x8026704 VA: 0x8026704
	|-EqualityComparer<Matrix4x4>.IndexOf
	|
	|-RVA: 0x80277BC Offset: 0x80277BC VA: 0x80277BC
	|-EqualityComparer<object>.IndexOf
	|
	|-RVA: 0x8028730 Offset: 0x8028730 VA: 0x8028730
	|-EqualityComparer<ObjectMetadata>.IndexOf
	|
	|-RVA: 0x80297E0 Offset: 0x80297E0 VA: 0x80297E0
	|-EqualityComparer<ObjectMetadata>.IndexOf
	|
	|-RVA: 0x802A890 Offset: 0x802A890 VA: 0x802A890
	|-EqualityComparer<Playable>.IndexOf
	|
	|-RVA: 0x802B860 Offset: 0x802B860 VA: 0x802B860
	|-EqualityComparer<PlayableBinding>.IndexOf
	|
	|-RVA: 0x802C898 Offset: 0x802C898 VA: 0x802C898
	|-EqualityComparer<PlayableGraph>.IndexOf
	|
	|-RVA: 0x802D868 Offset: 0x802D868 VA: 0x802D868
	|-EqualityComparer<PropertyMetadata>.IndexOf
	|
	|-RVA: 0x802E918 Offset: 0x802E918 VA: 0x802E918
	|-EqualityComparer<PropertyMetadata>.IndexOf
	|
	|-RVA: 0x802F9C8 Offset: 0x802F9C8 VA: 0x802F9C8
	|-EqualityComparer<Quaternion>.IndexOf
	|
	|-RVA: 0x8030A50 Offset: 0x8030A50 VA: 0x8030A50
	|-EqualityComparer<RaycastHit>.IndexOf
	|
	|-RVA: 0x8031B08 Offset: 0x8031B08 VA: 0x8031B08
	|-EqualityComparer<RaycastHit2D>.IndexOf
	|
	|-RVA: 0x8032BC0 Offset: 0x8032BC0 VA: 0x8032BC0
	|-EqualityComparer<Rect>.IndexOf
	|
	|-RVA: 0x8033C48 Offset: 0x8033C48 VA: 0x8033C48
	|-EqualityComparer<RenderInstancedDataLayout>.IndexOf
	|
	|-RVA: 0x8034C18 Offset: 0x8034C18 VA: 0x8034C18
	|-EqualityComparer<ResourceID>.IndexOf
	|
	|-RVA: 0x8035BB4 Offset: 0x8035BB4 VA: 0x8035BB4
	|-EqualityComparer<ResourceLocator>.IndexOf
	|
	|-RVA: 0x8036B84 Offset: 0x8036B84 VA: 0x8036B84
	|-EqualityComparer<sbyte>.IndexOf
	|
	|-RVA: 0x8037B24 Offset: 0x8037B24 VA: 0x8037B24
	|-EqualityComparer<Scene>.IndexOf
	|
	|-RVA: 0x8038AC0 Offset: 0x8038AC0 VA: 0x8038AC0
	|-EqualityComparer<float>.IndexOf
	|
	|-RVA: 0x8039A78 Offset: 0x8039A78 VA: 0x8039A78
	|-EqualityComparer<SphericalHarmonicsL2>.IndexOf
	|
	|-RVA: 0x803AC34 Offset: 0x803AC34 VA: 0x803AC34
	|-EqualityComparer<StringSlice>.IndexOf
	|
	|-RVA: 0x803BC04 Offset: 0x803BC04 VA: 0x803BC04
	|-EqualityComparer<SubMeshDescriptor>.IndexOf
	|
	|-RVA: 0x803CCBC Offset: 0x803CCBC VA: 0x803CCBC
	|-EqualityComparer<SubmeshInstruction>.IndexOf
	|
	|-RVA: 0x803DD74 Offset: 0x803DD74 VA: 0x803DD74
	|-EqualityComparer<TerrainTileCoord>.IndexOf
	|
	|-RVA: 0x803ED10 Offset: 0x803ED10 VA: 0x803ED10
	|-EqualityComparer<UGCBytecodeInstruction>.IndexOf
	|
	|-RVA: 0x803FDC0 Offset: 0x803FDC0 VA: 0x803FDC0
	|-EqualityComparer<UIVertex>.IndexOf
	|
	|-RVA: 0x8040F7C Offset: 0x8040F7C VA: 0x8040F7C
	|-EqualityComparer<UInt128>.IndexOf
	|
	|-RVA: 0x8041F4C Offset: 0x8041F4C VA: 0x8041F4C
	|-EqualityComparer<ushort>.IndexOf
	|
	|-RVA: 0x8042EE8 Offset: 0x8042EE8 VA: 0x8042EE8
	|-EqualityComparer<uint>.IndexOf
	|
	|-RVA: 0x8043E84 Offset: 0x8043E84 VA: 0x8043E84
	|-EqualityComparer<UInt32Enum>.IndexOf
	|
	|-RVA: 0x8044E20 Offset: 0x8044E20 VA: 0x8044E20
	|-EqualityComparer<ulong>.IndexOf
	|
	|-RVA: 0x8045DBC Offset: 0x8045DBC VA: 0x8045DBC
	|-EqualityComparer<Vector2>.IndexOf
	|
	|-RVA: 0x8046DA4 Offset: 0x8046DA4 VA: 0x8046DA4
	|-EqualityComparer<Vector2Int>.IndexOf
	|
	|-RVA: 0x8047D40 Offset: 0x8047D40 VA: 0x8047D40
	|-EqualityComparer<Vector3>.IndexOf
	|
	|-RVA: 0x8048D90 Offset: 0x8048D90 VA: 0x8048D90
	|-EqualityComparer<Vector4>.IndexOf
	|
	|-RVA: 0x8049E18 Offset: 0x8049E18 VA: 0x8049E18
	|-EqualityComparer<VertexAttributeDescriptor>.IndexOf
	|
	|-RVA: 0x804AE98 Offset: 0x804AE98 VA: 0x804AE98
	|-EqualityComparer<__Il2CppFullySharedGenericType>.IndexOf
	|
	|-RVA: 0x804C198 Offset: 0x804C198 VA: 0x804C198
	|-EqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.IndexOf
	|
	|-RVA: 0x804D168 Offset: 0x804D168 VA: 0x804D168
	|-EqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.IndexOf
	|
	|-RVA: 0x804E4CC Offset: 0x804E4CC VA: 0x804E4CC
	|-EqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.IndexOf
	|
	|-RVA: 0x804F59C Offset: 0x804F59C VA: 0x804F59C
	|-EqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.IndexOf
	|
	|-RVA: 0x805056C Offset: 0x805056C VA: 0x805056C
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.IndexOf
	|
	|-RVA: 0x8051624 Offset: 0x8051624 VA: 0x8051624
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.IndexOf
	|
	|-RVA: 0x80525F4 Offset: 0x80525F4 VA: 0x80525F4
	|-EqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.IndexOf
	|
	|-RVA: 0x80535C4 Offset: 0x80535C4 VA: 0x80535C4
	|-EqualityComparer<GrassSystem.GrassBufferInfo>.IndexOf
	|
	|-RVA: 0x8054560 Offset: 0x8054560 VA: 0x8054560
	|-EqualityComparer<GrassSystem.GrassInstSimInfo>.IndexOf
	|
	|-RVA: 0x8055598 Offset: 0x8055598 VA: 0x8055598
	|-EqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.IndexOf
	|
	|-RVA: 0x8056534 Offset: 0x8056534 VA: 0x8056534
	|-EqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.IndexOf
	|
	|-RVA: 0x80575E4 Offset: 0x80575E4 VA: 0x80575E4
	|-EqualityComparer<LevelAirdrop.IFMCJJLPJIF>.IndexOf
	|
	|-RVA: 0x80585B4 Offset: 0x80585B4 VA: 0x80585B4
	|-EqualityComparer<LightmapStorage.RendererInfo>.IndexOf
	|
	|-RVA: 0x80595EC Offset: 0x80595EC VA: 0x80595EC
	|-EqualityComparer<MeteorEffectController.MeteorShowerTime>.IndexOf
	|
	|-RVA: 0x805A69C Offset: 0x805A69C VA: 0x805A69C
	|-EqualityComparer<ParticleSystem.MinMaxCurve>.IndexOf
	|
	|-RVA: 0x805B6D4 Offset: 0x805B6D4 VA: 0x805B6D4
	|-EqualityComparer<ParticleSystem.Particle>.IndexOf
	|
	|-RVA: 0x805C8E8 Offset: 0x805C8E8 VA: 0x805C8E8
	|-EqualityComparer<Player.MHCOMBHKKMK>.IndexOf
	|
	|-RVA: 0x805D9A0 Offset: 0x805D9A0 VA: 0x805D9A0
	|-EqualityComparer<PlayerAudioComponent.LACMABJNPLK>.IndexOf
	|
	|-RVA: 0x805E93C Offset: 0x805E93C VA: 0x805E93C
	|-EqualityComparer<Regex.CachedCodeEntryKey>.IndexOf
	|
	|-RVA: 0x805F9EC Offset: 0x805F9EC VA: 0x805F9EC
	|-EqualityComparer<RegexCharClass.SingleRange>.IndexOf
	|
	|-RVA: 0x8060988 Offset: 0x8060988 VA: 0x8060988
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.IndexOf
	|
	|-RVA: 0x8061A38 Offset: 0x8061A38 VA: 0x8061A38
	|-EqualityComparer<TypewriterEffect.FadeEntry>.IndexOf
	|
	|-RVA: 0x8062AE8 Offset: 0x8062AE8 VA: 0x8062AE8
	|-EqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.IndexOf
	|
	|-RVA: 0x8063B98 Offset: 0x8063B98 VA: 0x8063B98
	|-EqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.IndexOf
	|
	|-RVA: 0x8064B68 Offset: 0x8064B68 VA: 0x8064B68
	|-EqualityComparer<UGCEditorManager.ExportPendingCallback>.IndexOf
	|
	|-RVA: 0x8065B38 Offset: 0x8065B38 VA: 0x8065B38
	|-EqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.IndexOf
	|
	|-RVA: 0x8066B08 Offset: 0x8066B08 VA: 0x8066B08
	|-EqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.IndexOf
	|
	|-RVA: 0x8067AF0 Offset: 0x8067AF0 VA: 0x8067AF0
	|-EqualityComparer<UICamera.DepthEntry>.IndexOf
	|
	|-RVA: 0x8068C18 Offset: 0x8068C18 VA: 0x8068C18
	|-EqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.IndexOf
	|
	|-RVA: 0x8069D40 Offset: 0x8069D40 VA: 0x8069D40
	|-EqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.IndexOf
	|
	|-RVA: 0x806AEE4 Offset: 0x806AEE4 VA: 0x806AEE4
	|-EqualityComparer<UIHudOBCountController.LikeDisplayData>.IndexOf
	|
	|-RVA: 0x806BEB4 Offset: 0x806BEB4 VA: 0x806BEB4
	|-EqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.IndexOf
	|
	|-RVA: 0x806CEEC Offset: 0x806CEEC VA: 0x806CEEC
	|-EqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.IndexOf
	|
	|-RVA: 0x806DF24 Offset: 0x806DF24 VA: 0x806DF24
	|-EqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.IndexOf
	|
	|-RVA: 0x806EEC0 Offset: 0x806EEC0 VA: 0x806EEC0
	|-EqualityComparer<UINIP26SYSStarBoardController.BoardSound>.IndexOf
	|
	|-RVA: 0x806FE78 Offset: 0x806FE78 VA: 0x806FE78
	|-EqualityComparer<UIPanel.NativeDrawCallRange>.IndexOf
	|
	|-RVA: 0x8070EB0 Offset: 0x8070EB0 VA: 0x8070EB0
	|-EqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.IndexOf
	|
	|-RVA: 0x8071FD8 Offset: 0x8071FD8 VA: 0x8071FD8
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.IndexOf
	|
	|-RVA: 0x8073088 Offset: 0x8073088 VA: 0x8073088
	|-EqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 11
	internal virtual int LastIndexOf(T[] array, T value, int startIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7FAD20C Offset: 0x7FAD20C VA: 0x7FAD20C
	|-EqualityComparer<ArraySegment<byte>>.LastIndexOf
	|
	|-RVA: 0x7FAE20C Offset: 0x7FAE20C VA: 0x7FAE20C
	|-EqualityComparer<IntervalTree.Entry<object>>.LastIndexOf
	|
	|-RVA: 0x7FAF29C Offset: 0x7FAF29C VA: 0x7FAF29C
	|-EqualityComparer<KeyValuePair<Bounds, object>>.LastIndexOf
	|
	|-RVA: 0x7FB02B0 Offset: 0x7FB02B0 VA: 0x7FB02B0
	|-EqualityComparer<KeyValuePair<byte, uint>>.LastIndexOf
	|
	|-RVA: 0x7FB1270 Offset: 0x7FB1270 VA: 0x7FB1270
	|-EqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.LastIndexOf
	|
	|-RVA: 0x7FB2284 Offset: 0x7FB2284 VA: 0x7FB2284
	|-EqualityComparer<KeyValuePair<int, bool>>.LastIndexOf
	|
	|-RVA: 0x7FB3220 Offset: 0x7FB3220 VA: 0x7FB3220
	|-EqualityComparer<KeyValuePair<int, short>>.LastIndexOf
	|
	|-RVA: 0x7FB41BC Offset: 0x7FB41BC VA: 0x7FB41BC
	|-EqualityComparer<KeyValuePair<int, int>>.LastIndexOf
	|
	|-RVA: 0x7FB516C Offset: 0x7FB516C VA: 0x7FB516C
	|-EqualityComparer<KeyValuePair<int, object>>.LastIndexOf
	|
	|-RVA: 0x7FB6128 Offset: 0x7FB6128 VA: 0x7FB6128
	|-EqualityComparer<KeyValuePair<int, ResourceID>>.LastIndexOf
	|
	|-RVA: 0x7FB70C4 Offset: 0x7FB70C4 VA: 0x7FB70C4
	|-EqualityComparer<KeyValuePair<int, uint>>.LastIndexOf
	|
	|-RVA: 0x7FB8074 Offset: 0x7FB8074 VA: 0x7FB8074
	|-EqualityComparer<KeyValuePair<long, object>>.LastIndexOf
	|
	|-RVA: 0x7FB9044 Offset: 0x7FB9044 VA: 0x7FB9044
	|-EqualityComparer<KeyValuePair<IntPtr, int>>.LastIndexOf
	|
	|-RVA: 0x7FBA014 Offset: 0x7FBA014 VA: 0x7FBA014
	|-EqualityComparer<KeyValuePair<object, bool>>.LastIndexOf
	|
	|-RVA: 0x7FBAFE4 Offset: 0x7FBAFE4 VA: 0x7FBAFE4
	|-EqualityComparer<KeyValuePair<object, int>>.LastIndexOf
	|
	|-RVA: 0x7FBBFB4 Offset: 0x7FBBFB4 VA: 0x7FBBFB4
	|-EqualityComparer<KeyValuePair<object, long>>.LastIndexOf
	|
	|-RVA: 0x7FBCF84 Offset: 0x7FBCF84 VA: 0x7FBCF84
	|-EqualityComparer<KeyValuePair<object, object>>.LastIndexOf
	|
	|-RVA: 0x7FBDF54 Offset: 0x7FBDF54 VA: 0x7FBDF54
	|-EqualityComparer<KeyValuePair<object, uint>>.LastIndexOf
	|
	|-RVA: 0x7FBEF24 Offset: 0x7FBEF24 VA: 0x7FBEF24
	|-EqualityComparer<KeyValuePair<ResourceID, object>>.LastIndexOf
	|
	|-RVA: 0x7FBFEF4 Offset: 0x7FBFEF4 VA: 0x7FBFEF4
	|-EqualityComparer<KeyValuePair<float, object>>.LastIndexOf
	|
	|-RVA: 0x7FC0EB0 Offset: 0x7FC0EB0 VA: 0x7FC0EB0
	|-EqualityComparer<KeyValuePair<uint, bool>>.LastIndexOf
	|
	|-RVA: 0x7FC1E4C Offset: 0x7FC1E4C VA: 0x7FC1E4C
	|-EqualityComparer<KeyValuePair<uint, int>>.LastIndexOf
	|
	|-RVA: 0x7FC2DFC Offset: 0x7FC2DFC VA: 0x7FC2DFC
	|-EqualityComparer<KeyValuePair<uint, object>>.LastIndexOf
	|
	|-RVA: 0x7FC3DB8 Offset: 0x7FC3DB8 VA: 0x7FC3DB8
	|-EqualityComparer<KeyValuePair<uint, uint>>.LastIndexOf
	|
	|-RVA: 0x7FC4D94 Offset: 0x7FC4D94 VA: 0x7FC4D94
	|-EqualityComparer<KeyValuePair<Vector3, float>>.LastIndexOf
	|
	|-RVA: 0x7FC5DDC Offset: 0x7FC5DDC VA: 0x7FC5DDC
	|-EqualityComparer<Nullable<bool>>.LastIndexOf
	|
	|-RVA: 0x7FC6DB0 Offset: 0x7FC6DB0 VA: 0x7FC6DB0
	|-EqualityComparer<Nullable<Vector3>>.LastIndexOf
	|
	|-RVA: 0x7FC7DB0 Offset: 0x7FC7DB0 VA: 0x7FC7DB0
	|-EqualityComparer<Pair<uint, Int32Enum>>.LastIndexOf
	|
	|-RVA: 0x7FC8D60 Offset: 0x7FC8D60 VA: 0x7FC8D60
	|-EqualityComparer<Pair<uint, object>>.LastIndexOf
	|
	|-RVA: 0x7FC9D1C Offset: 0x7FC9D1C VA: 0x7FC9D1C
	|-EqualityComparer<Pair<uint, uint>>.LastIndexOf
	|
	|-RVA: 0x7FCACBC Offset: 0x7FCACBC VA: 0x7FCACBC
	|-EqualityComparer<ValueTuple<bool>>.LastIndexOf
	|
	|-RVA: 0x7FCBC6C Offset: 0x7FCBC6C VA: 0x7FCBC6C
	|-EqualityComparer<ValueTuple<object, object>>.LastIndexOf
	|
	|-RVA: 0x7FCCC6C Offset: 0x7FCCC6C VA: 0x7FCCC6C
	|-EqualityComparer<ValueTuple<object, object, float>>.LastIndexOf
	|
	|-RVA: 0x7FCDCD8 Offset: 0x7FCDCD8 VA: 0x7FCDCD8
	|-EqualityComparer<AnimatorClipInfo>.LastIndexOf
	|
	|-RVA: 0x7FCEC90 Offset: 0x7FCEC90 VA: 0x7FCEC90
	|-EqualityComparer<AnimatorClipInfoEx>.LastIndexOf
	|
	|-RVA: 0x7FCFC74 Offset: 0x7FCFC74 VA: 0x7FCFC74
	|-EqualityComparer<ArrayMetadata>.LastIndexOf
	|
	|-RVA: 0x7FD0C44 Offset: 0x7FD0C44 VA: 0x7FD0C44
	|-EqualityComparer<ArrayMetadata>.LastIndexOf
	|
	|-RVA: 0x7FD1C24 Offset: 0x7FD1C24 VA: 0x7FD1C24
	|-EqualityComparer<BoneWeight>.LastIndexOf
	|
	|-RVA: 0x7FD2C3C Offset: 0x7FD2C3C VA: 0x7FD2C3C
	|-EqualityComparer<bool>.LastIndexOf
	|
	|-RVA: 0x7FD3C1C Offset: 0x7FD3C1C VA: 0x7FD3C1C
	|-EqualityComparer<Bounds>.LastIndexOf
	|
	|-RVA: 0x7FD4C8C Offset: 0x7FD4C8C VA: 0x7FD4C8C
	|-EqualityComparer<byte>.LastIndexOf
	|
	|-RVA: 0x7FD5C28 Offset: 0x7FD5C28 VA: 0x7FD5C28
	|-EqualityComparer<char>.LastIndexOf
	|
	|-RVA: 0x7FD6C04 Offset: 0x7FD6C04 VA: 0x7FD6C04
	|-EqualityComparer<Color>.LastIndexOf
	|
	|-RVA: 0x7FD7C4C Offset: 0x7FD7C4C VA: 0x7FD7C4C
	|-EqualityComparer<Color32>.LastIndexOf
	|
	|-RVA: 0x7FD8C74 Offset: 0x7FD8C74 VA: 0x7FD8C74
	|-EqualityComparer<CombineInstance>.LastIndexOf
	|
	|-RVA: 0x7FD9DA0 Offset: 0x7FD9DA0 VA: 0x7FD9DA0
	|-EqualityComparer<ConstraintSource>.LastIndexOf
	|
	|-RVA: 0x7FDAD5C Offset: 0x7FDAD5C VA: 0x7FDAD5C
	|-EqualityComparer<double>.LastIndexOf
	|
	|-RVA: 0x7FDBD58 Offset: 0x7FDBD58 VA: 0x7FDBD58
	|-EqualityComparer<EntityInfo>.LastIndexOf
	|
	|-RVA: 0x7FDCDD8 Offset: 0x7FDCDD8 VA: 0x7FDCDD8
	|-EqualityComparer<FCoroutine>.LastIndexOf
	|
	|-RVA: 0x7FDDDB8 Offset: 0x7FDDDB8 VA: 0x7FDDDB8
	|-EqualityComparer<Frame>.LastIndexOf
	|
	|-RVA: 0x7FDEDCC Offset: 0x7FDEDCC VA: 0x7FDEDCC
	|-EqualityComparer<GCHandle>.LastIndexOf
	|
	|-RVA: 0x7FDFDAC Offset: 0x7FDFDAC VA: 0x7FDFDAC
	|-EqualityComparer<HMGPJFPFGNN>.LastIndexOf
	|
	|-RVA: 0x7FE0E18 Offset: 0x7FE0E18 VA: 0x7FE0E18
	|-EqualityComparer<short>.LastIndexOf
	|
	|-RVA: 0x7FE1DB4 Offset: 0x7FE1DB4 VA: 0x7FE1DB4
	|-EqualityComparer<int>.LastIndexOf
	|
	|-RVA: 0x7FE2D50 Offset: 0x7FE2D50 VA: 0x7FE2D50
	|-EqualityComparer<Int32Enum>.LastIndexOf
	|
	|-RVA: 0x7FE3CEC Offset: 0x7FE3CEC VA: 0x7FE3CEC
	|-EqualityComparer<long>.LastIndexOf
	|
	|-RVA: 0x7FE4C88 Offset: 0x7FE4C88 VA: 0x7FE4C88
	|-EqualityComparer<IntPtr>.LastIndexOf
	|
	|-RVA: 0x7FE5C38 Offset: 0x7FE5C38 VA: 0x7FE5C38
	|-EqualityComparer<IntervalNode>.LastIndexOf
	|
	|-RVA: 0x802574C Offset: 0x802574C VA: 0x802574C
	|-EqualityComparer<IntervalTreeNode>.LastIndexOf
	|
	|-RVA: 0x8026804 Offset: 0x8026804 VA: 0x8026804
	|-EqualityComparer<Matrix4x4>.LastIndexOf
	|
	|-RVA: 0x8027870 Offset: 0x8027870 VA: 0x8027870
	|-EqualityComparer<object>.LastIndexOf
	|
	|-RVA: 0x8028828 Offset: 0x8028828 VA: 0x8028828
	|-EqualityComparer<ObjectMetadata>.LastIndexOf
	|
	|-RVA: 0x80298D8 Offset: 0x80298D8 VA: 0x80298D8
	|-EqualityComparer<ObjectMetadata>.LastIndexOf
	|
	|-RVA: 0x802A958 Offset: 0x802A958 VA: 0x802A958
	|-EqualityComparer<Playable>.LastIndexOf
	|
	|-RVA: 0x802B938 Offset: 0x802B938 VA: 0x802B938
	|-EqualityComparer<PlayableBinding>.LastIndexOf
	|
	|-RVA: 0x802C960 Offset: 0x802C960 VA: 0x802C960
	|-EqualityComparer<PlayableGraph>.LastIndexOf
	|
	|-RVA: 0x802D960 Offset: 0x802D960 VA: 0x802D960
	|-EqualityComparer<PropertyMetadata>.LastIndexOf
	|
	|-RVA: 0x802EA10 Offset: 0x802EA10 VA: 0x802EA10
	|-EqualityComparer<PropertyMetadata>.LastIndexOf
	|
	|-RVA: 0x802FABC Offset: 0x802FABC VA: 0x802FABC
	|-EqualityComparer<Quaternion>.LastIndexOf
	|
	|-RVA: 0x8030B50 Offset: 0x8030B50 VA: 0x8030B50
	|-EqualityComparer<RaycastHit>.LastIndexOf
	|
	|-RVA: 0x8031C08 Offset: 0x8031C08 VA: 0x8031C08
	|-EqualityComparer<RaycastHit2D>.LastIndexOf
	|
	|-RVA: 0x8032CB4 Offset: 0x8032CB4 VA: 0x8032CB4
	|-EqualityComparer<Rect>.LastIndexOf
	|
	|-RVA: 0x8033D10 Offset: 0x8033D10 VA: 0x8033D10
	|-EqualityComparer<RenderInstancedDataLayout>.LastIndexOf
	|
	|-RVA: 0x8034CCC Offset: 0x8034CCC VA: 0x8034CCC
	|-EqualityComparer<ResourceID>.LastIndexOf
	|
	|-RVA: 0x8035C7C Offset: 0x8035C7C VA: 0x8035C7C
	|-EqualityComparer<ResourceLocator>.LastIndexOf
	|
	|-RVA: 0x8036C3C Offset: 0x8036C3C VA: 0x8036C3C
	|-EqualityComparer<sbyte>.LastIndexOf
	|
	|-RVA: 0x8037BD8 Offset: 0x8037BD8 VA: 0x8037BD8
	|-EqualityComparer<Scene>.LastIndexOf
	|
	|-RVA: 0x8038B74 Offset: 0x8038B74 VA: 0x8038B74
	|-EqualityComparer<float>.LastIndexOf
	|
	|-RVA: 0x8039BBC Offset: 0x8039BBC VA: 0x8039BBC
	|-EqualityComparer<SphericalHarmonicsL2>.LastIndexOf
	|
	|-RVA: 0x803ACFC Offset: 0x803ACFC VA: 0x803ACFC
	|-EqualityComparer<StringSlice>.LastIndexOf
	|
	|-RVA: 0x803BD04 Offset: 0x803BD04 VA: 0x803BD04
	|-EqualityComparer<SubMeshDescriptor>.LastIndexOf
	|
	|-RVA: 0x803CDBC Offset: 0x803CDBC VA: 0x803CDBC
	|-EqualityComparer<SubmeshInstruction>.LastIndexOf
	|
	|-RVA: 0x803DE28 Offset: 0x803DE28 VA: 0x803DE28
	|-EqualityComparer<TerrainTileCoord>.LastIndexOf
	|
	|-RVA: 0x803EE08 Offset: 0x803EE08 VA: 0x803EE08
	|-EqualityComparer<UGCBytecodeInstruction>.LastIndexOf
	|
	|-RVA: 0x803FF04 Offset: 0x803FF04 VA: 0x803FF04
	|-EqualityComparer<UIVertex>.LastIndexOf
	|
	|-RVA: 0x8041044 Offset: 0x8041044 VA: 0x8041044
	|-EqualityComparer<UInt128>.LastIndexOf
	|
	|-RVA: 0x8042000 Offset: 0x8042000 VA: 0x8042000
	|-EqualityComparer<ushort>.LastIndexOf
	|
	|-RVA: 0x8042F9C Offset: 0x8042F9C VA: 0x8042F9C
	|-EqualityComparer<uint>.LastIndexOf
	|
	|-RVA: 0x8043F38 Offset: 0x8043F38 VA: 0x8043F38
	|-EqualityComparer<UInt32Enum>.LastIndexOf
	|
	|-RVA: 0x8044ED4 Offset: 0x8044ED4 VA: 0x8044ED4
	|-EqualityComparer<ulong>.LastIndexOf
	|
	|-RVA: 0x8045E84 Offset: 0x8045E84 VA: 0x8045E84
	|-EqualityComparer<Vector2>.LastIndexOf
	|
	|-RVA: 0x8046E58 Offset: 0x8046E58 VA: 0x8046E58
	|-EqualityComparer<Vector2Int>.LastIndexOf
	|
	|-RVA: 0x8047E24 Offset: 0x8047E24 VA: 0x8047E24
	|-EqualityComparer<Vector3>.LastIndexOf
	|
	|-RVA: 0x8048E84 Offset: 0x8048E84 VA: 0x8048E84
	|-EqualityComparer<Vector4>.LastIndexOf
	|
	|-RVA: 0x8049EE0 Offset: 0x8049EE0 VA: 0x8049EE0
	|-EqualityComparer<VertexAttributeDescriptor>.LastIndexOf
	|
	|-RVA: 0x804B094 Offset: 0x804B094 VA: 0x804B094
	|-EqualityComparer<__Il2CppFullySharedGenericType>.LastIndexOf
	|
	|-RVA: 0x804C260 Offset: 0x804C260 VA: 0x804C260
	|-EqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.LastIndexOf
	|
	|-RVA: 0x804D328 Offset: 0x804D328 VA: 0x804D328
	|-EqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.LastIndexOf
	|
	|-RVA: 0x804E5D4 Offset: 0x804E5D4 VA: 0x804E5D4
	|-EqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.LastIndexOf
	|
	|-RVA: 0x804F664 Offset: 0x804F664 VA: 0x804F664
	|-EqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.LastIndexOf
	|
	|-RVA: 0x805066C Offset: 0x805066C VA: 0x805066C
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.LastIndexOf
	|
	|-RVA: 0x80516EC Offset: 0x80516EC VA: 0x80516EC
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.LastIndexOf
	|
	|-RVA: 0x80526BC Offset: 0x80526BC VA: 0x80526BC
	|-EqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.LastIndexOf
	|
	|-RVA: 0x8053678 Offset: 0x8053678 VA: 0x8053678
	|-EqualityComparer<GrassSystem.GrassBufferInfo>.LastIndexOf
	|
	|-RVA: 0x8054638 Offset: 0x8054638 VA: 0x8054638
	|-EqualityComparer<GrassSystem.GrassInstSimInfo>.LastIndexOf
	|
	|-RVA: 0x805564C Offset: 0x805564C VA: 0x805564C
	|-EqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.LastIndexOf
	|
	|-RVA: 0x805662C Offset: 0x805662C VA: 0x805662C
	|-EqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.LastIndexOf
	|
	|-RVA: 0x80576AC Offset: 0x80576AC VA: 0x80576AC
	|-EqualityComparer<LevelAirdrop.IFMCJJLPJIF>.LastIndexOf
	|
	|-RVA: 0x805868C Offset: 0x805868C VA: 0x805868C
	|-EqualityComparer<LightmapStorage.RendererInfo>.LastIndexOf
	|
	|-RVA: 0x80596E4 Offset: 0x80596E4 VA: 0x80596E4
	|-EqualityComparer<MeteorEffectController.MeteorShowerTime>.LastIndexOf
	|
	|-RVA: 0x805A774 Offset: 0x805A774 VA: 0x805A774
	|-EqualityComparer<ParticleSystem.MinMaxCurve>.LastIndexOf
	|
	|-RVA: 0x805B834 Offset: 0x805B834 VA: 0x805B834
	|-EqualityComparer<ParticleSystem.Particle>.LastIndexOf
	|
	|-RVA: 0x805C9E8 Offset: 0x805C9E8 VA: 0x805C9E8
	|-EqualityComparer<Player.MHCOMBHKKMK>.LastIndexOf
	|
	|-RVA: 0x805DA54 Offset: 0x805DA54 VA: 0x805DA54
	|-EqualityComparer<PlayerAudioComponent.LACMABJNPLK>.LastIndexOf
	|
	|-RVA: 0x805EA34 Offset: 0x805EA34 VA: 0x805EA34
	|-EqualityComparer<Regex.CachedCodeEntryKey>.LastIndexOf
	|
	|-RVA: 0x805FAA0 Offset: 0x805FAA0 VA: 0x805FAA0
	|-EqualityComparer<RegexCharClass.SingleRange>.LastIndexOf
	|
	|-RVA: 0x8060A80 Offset: 0x8060A80 VA: 0x8060A80
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.LastIndexOf
	|
	|-RVA: 0x8061B30 Offset: 0x8061B30 VA: 0x8061B30
	|-EqualityComparer<TypewriterEffect.FadeEntry>.LastIndexOf
	|
	|-RVA: 0x8062BE0 Offset: 0x8062BE0 VA: 0x8062BE0
	|-EqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.LastIndexOf
	|
	|-RVA: 0x8063C60 Offset: 0x8063C60 VA: 0x8063C60
	|-EqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.LastIndexOf
	|
	|-RVA: 0x8064C30 Offset: 0x8064C30 VA: 0x8064C30
	|-EqualityComparer<UGCEditorManager.ExportPendingCallback>.LastIndexOf
	|
	|-RVA: 0x8065C00 Offset: 0x8065C00 VA: 0x8065C00
	|-EqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.LastIndexOf
	|
	|-RVA: 0x8066BD0 Offset: 0x8066BD0 VA: 0x8066BD0
	|-EqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.LastIndexOf
	|
	|-RVA: 0x8067C10 Offset: 0x8067C10 VA: 0x8067C10
	|-EqualityComparer<UICamera.DepthEntry>.LastIndexOf
	|
	|-RVA: 0x8068D38 Offset: 0x8068D38 VA: 0x8068D38
	|-EqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.LastIndexOf
	|
	|-RVA: 0x8069E80 Offset: 0x8069E80 VA: 0x8069E80
	|-EqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.LastIndexOf
	|
	|-RVA: 0x806AFAC Offset: 0x806AFAC VA: 0x806AFAC
	|-EqualityComparer<UIHudOBCountController.LikeDisplayData>.LastIndexOf
	|
	|-RVA: 0x806BF8C Offset: 0x806BF8C VA: 0x806BF8C
	|-EqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.LastIndexOf
	|
	|-RVA: 0x806CFC4 Offset: 0x806CFC4 VA: 0x806CFC4
	|-EqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.LastIndexOf
	|
	|-RVA: 0x806DFD8 Offset: 0x806DFD8 VA: 0x806DFD8
	|-EqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.LastIndexOf
	|
	|-RVA: 0x806EF74 Offset: 0x806EF74 VA: 0x806EF74
	|-EqualityComparer<UINIP26SYSStarBoardController.BoardSound>.LastIndexOf
	|
	|-RVA: 0x806FF50 Offset: 0x806FF50 VA: 0x806FF50
	|-EqualityComparer<UIPanel.NativeDrawCallRange>.LastIndexOf
	|
	|-RVA: 0x8070FD0 Offset: 0x8070FD0 VA: 0x8070FD0
	|-EqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.LastIndexOf
	|
	|-RVA: 0x80720D0 Offset: 0x80720D0 VA: 0x80720D0
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.LastIndexOf
	|
	|-RVA: 0x8073150 Offset: 0x8073150 VA: 0x8073150
	|-EqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.LastIndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private int System.Collections.IEqualityComparer.GetHashCode(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7FAD2CC Offset: 0x7FAD2CC VA: 0x7FAD2CC
	|-EqualityComparer<ArraySegment<byte>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FAE304 Offset: 0x7FAE304 VA: 0x7FAE304
	|-EqualityComparer<IntervalTree.Entry<object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FAF36C Offset: 0x7FAF36C VA: 0x7FAF36C
	|-EqualityComparer<KeyValuePair<Bounds, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FB0358 Offset: 0x7FB0358 VA: 0x7FB0358
	|-EqualityComparer<KeyValuePair<byte, uint>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FB1340 Offset: 0x7FB1340 VA: 0x7FB1340
	|-EqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FB232C Offset: 0x7FB232C VA: 0x7FB232C
	|-EqualityComparer<KeyValuePair<int, bool>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FB32C8 Offset: 0x7FB32C8 VA: 0x7FB32C8
	|-EqualityComparer<KeyValuePair<int, short>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FB4264 Offset: 0x7FB4264 VA: 0x7FB4264
	|-EqualityComparer<KeyValuePair<int, int>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FB522C Offset: 0x7FB522C VA: 0x7FB522C
	|-EqualityComparer<KeyValuePair<int, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FB61D0 Offset: 0x7FB61D0 VA: 0x7FB61D0
	|-EqualityComparer<KeyValuePair<int, ResourceID>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FB716C Offset: 0x7FB716C VA: 0x7FB716C
	|-EqualityComparer<KeyValuePair<int, uint>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FB8134 Offset: 0x7FB8134 VA: 0x7FB8134
	|-EqualityComparer<KeyValuePair<long, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FB9104 Offset: 0x7FB9104 VA: 0x7FB9104
	|-EqualityComparer<KeyValuePair<IntPtr, int>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FBA0D4 Offset: 0x7FBA0D4 VA: 0x7FBA0D4
	|-EqualityComparer<KeyValuePair<object, bool>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FBB0A4 Offset: 0x7FBB0A4 VA: 0x7FBB0A4
	|-EqualityComparer<KeyValuePair<object, int>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FBC074 Offset: 0x7FBC074 VA: 0x7FBC074
	|-EqualityComparer<KeyValuePair<object, long>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FBD044 Offset: 0x7FBD044 VA: 0x7FBD044
	|-EqualityComparer<KeyValuePair<object, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FBE014 Offset: 0x7FBE014 VA: 0x7FBE014
	|-EqualityComparer<KeyValuePair<object, uint>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FBEFE4 Offset: 0x7FBEFE4 VA: 0x7FBEFE4
	|-EqualityComparer<KeyValuePair<ResourceID, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FBFFB4 Offset: 0x7FBFFB4 VA: 0x7FBFFB4
	|-EqualityComparer<KeyValuePair<float, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FC0F58 Offset: 0x7FC0F58 VA: 0x7FC0F58
	|-EqualityComparer<KeyValuePair<uint, bool>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FC1EF4 Offset: 0x7FC1EF4 VA: 0x7FC1EF4
	|-EqualityComparer<KeyValuePair<uint, int>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FC2EBC Offset: 0x7FC2EBC VA: 0x7FC2EBC
	|-EqualityComparer<KeyValuePair<uint, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FC3E60 Offset: 0x7FC3E60 VA: 0x7FC3E60
	|-EqualityComparer<KeyValuePair<uint, uint>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FC4E80 Offset: 0x7FC4E80 VA: 0x7FC4E80
	|-EqualityComparer<KeyValuePair<Vector3, float>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FC5E84 Offset: 0x7FC5E84 VA: 0x7FC5E84
	|-EqualityComparer<Nullable<bool>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FC6E70 Offset: 0x7FC6E70 VA: 0x7FC6E70
	|-EqualityComparer<Nullable<Vector3>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FC7E58 Offset: 0x7FC7E58 VA: 0x7FC7E58
	|-EqualityComparer<Pair<uint, Int32Enum>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FC8E20 Offset: 0x7FC8E20 VA: 0x7FC8E20
	|-EqualityComparer<Pair<uint, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FC9DC4 Offset: 0x7FC9DC4 VA: 0x7FC9DC4
	|-EqualityComparer<Pair<uint, uint>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FCAD64 Offset: 0x7FCAD64 VA: 0x7FCAD64
	|-EqualityComparer<ValueTuple<bool>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FCBD2C Offset: 0x7FCBD2C VA: 0x7FCBD2C
	|-EqualityComparer<ValueTuple<object, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FCCD64 Offset: 0x7FCCD64 VA: 0x7FCCD64
	|-EqualityComparer<ValueTuple<object, object, float>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FCDD80 Offset: 0x7FCDD80 VA: 0x7FCDD80
	|-EqualityComparer<AnimatorClipInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FCED58 Offset: 0x7FCED58 VA: 0x7FCED58
	|-EqualityComparer<AnimatorClipInfoEx>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FCFD34 Offset: 0x7FCFD34 VA: 0x7FCFD34
	|-EqualityComparer<ArrayMetadata>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FD0D04 Offset: 0x7FD0D04 VA: 0x7FD0D04
	|-EqualityComparer<ArrayMetadata>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FD1CF4 Offset: 0x7FD1CF4 VA: 0x7FD1CF4
	|-EqualityComparer<BoneWeight>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FD2CE4 Offset: 0x7FD2CE4 VA: 0x7FD2CE4
	|-EqualityComparer<bool>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FD3D14 Offset: 0x7FD3D14 VA: 0x7FD3D14
	|-EqualityComparer<Bounds>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FD4D34 Offset: 0x7FD4D34 VA: 0x7FD4D34
	|-EqualityComparer<byte>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FD5CD0 Offset: 0x7FD5CD0 VA: 0x7FD5CD0
	|-EqualityComparer<char>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FD6CF0 Offset: 0x7FD6CF0 VA: 0x7FD6CF0
	|-EqualityComparer<Color>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FD7CF4 Offset: 0x7FD7CF4 VA: 0x7FD7CF4
	|-EqualityComparer<Color32>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FD8DAC Offset: 0x7FD8DAC VA: 0x7FD8DAC
	|-EqualityComparer<CombineInstance>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FD9E60 Offset: 0x7FD9E60 VA: 0x7FD9E60
	|-EqualityComparer<ConstraintSource>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FDAE04 Offset: 0x7FDAE04 VA: 0x7FDAE04
	|-EqualityComparer<double>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FDBE50 Offset: 0x7FDBE50 VA: 0x7FDBE50
	|-EqualityComparer<EntityInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FDCE98 Offset: 0x7FDCE98 VA: 0x7FDCE98
	|-EqualityComparer<FCoroutine>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FDDE88 Offset: 0x7FDDE88 VA: 0x7FDDE88
	|-EqualityComparer<Frame>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FDEE74 Offset: 0x7FDEE74 VA: 0x7FDEE74
	|-EqualityComparer<GCHandle>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FDFEA4 Offset: 0x7FDFEA4 VA: 0x7FDFEA4
	|-EqualityComparer<HMGPJFPFGNN>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FE0EC0 Offset: 0x7FE0EC0 VA: 0x7FE0EC0
	|-EqualityComparer<short>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FE1E5C Offset: 0x7FE1E5C VA: 0x7FE1E5C
	|-EqualityComparer<int>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FE2DF8 Offset: 0x7FE2DF8 VA: 0x7FE2DF8
	|-EqualityComparer<Int32Enum>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FE3D94 Offset: 0x7FE3D94 VA: 0x7FE3D94
	|-EqualityComparer<long>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FE4D30 Offset: 0x7FE4D30 VA: 0x7FE4D30
	|-EqualityComparer<IntPtr>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x7FE5CF8 Offset: 0x7FE5CF8 VA: 0x7FE5CF8
	|-EqualityComparer<IntervalNode>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8025844 Offset: 0x8025844 VA: 0x8025844
	|-EqualityComparer<IntervalTreeNode>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x80268FC Offset: 0x80268FC VA: 0x80268FC
	|-EqualityComparer<Matrix4x4>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8027918 Offset: 0x8027918 VA: 0x8027918
	|-EqualityComparer<object>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8028920 Offset: 0x8028920 VA: 0x8028920
	|-EqualityComparer<ObjectMetadata>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x80299D0 Offset: 0x80299D0 VA: 0x80299D0
	|-EqualityComparer<ObjectMetadata>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x802AA18 Offset: 0x802AA18 VA: 0x802AA18
	|-EqualityComparer<Playable>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x802BA08 Offset: 0x802BA08 VA: 0x802BA08
	|-EqualityComparer<PlayableBinding>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x802CA20 Offset: 0x802CA20 VA: 0x802CA20
	|-EqualityComparer<PlayableGraph>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x802DA58 Offset: 0x802DA58 VA: 0x802DA58
	|-EqualityComparer<PropertyMetadata>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x802EB08 Offset: 0x802EB08 VA: 0x802EB08
	|-EqualityComparer<PropertyMetadata>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x802FBA8 Offset: 0x802FBA8 VA: 0x802FBA8
	|-EqualityComparer<Quaternion>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8030C48 Offset: 0x8030C48 VA: 0x8030C48
	|-EqualityComparer<RaycastHit>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8031D00 Offset: 0x8031D00 VA: 0x8031D00
	|-EqualityComparer<RaycastHit2D>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8032DA0 Offset: 0x8032DA0 VA: 0x8032DA0
	|-EqualityComparer<Rect>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8033DD0 Offset: 0x8033DD0 VA: 0x8033DD0
	|-EqualityComparer<RenderInstancedDataLayout>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8034D74 Offset: 0x8034D74 VA: 0x8034D74
	|-EqualityComparer<ResourceID>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8035D3C Offset: 0x8035D3C VA: 0x8035D3C
	|-EqualityComparer<ResourceLocator>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8036CE4 Offset: 0x8036CE4 VA: 0x8036CE4
	|-EqualityComparer<sbyte>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8037C80 Offset: 0x8037C80 VA: 0x8037C80
	|-EqualityComparer<Scene>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8038C1C Offset: 0x8038C1C VA: 0x8038C1C
	|-EqualityComparer<float>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8039D00 Offset: 0x8039D00 VA: 0x8039D00
	|-EqualityComparer<SphericalHarmonicsL2>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x803ADBC Offset: 0x803ADBC VA: 0x803ADBC
	|-EqualityComparer<StringSlice>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x803BDFC Offset: 0x803BDFC VA: 0x803BDFC
	|-EqualityComparer<SubMeshDescriptor>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x803CEB4 Offset: 0x803CEB4 VA: 0x803CEB4
	|-EqualityComparer<SubmeshInstruction>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x803DED0 Offset: 0x803DED0 VA: 0x803DED0
	|-EqualityComparer<TerrainTileCoord>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x803EF00 Offset: 0x803EF00 VA: 0x803EF00
	|-EqualityComparer<UGCBytecodeInstruction>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8040048 Offset: 0x8040048 VA: 0x8040048
	|-EqualityComparer<UIVertex>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8041104 Offset: 0x8041104 VA: 0x8041104
	|-EqualityComparer<UInt128>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x80420A8 Offset: 0x80420A8 VA: 0x80420A8
	|-EqualityComparer<ushort>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8043044 Offset: 0x8043044 VA: 0x8043044
	|-EqualityComparer<uint>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8043FE0 Offset: 0x8043FE0 VA: 0x8043FE0
	|-EqualityComparer<UInt32Enum>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8044F7C Offset: 0x8044F7C VA: 0x8044F7C
	|-EqualityComparer<ulong>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8045F44 Offset: 0x8045F44 VA: 0x8045F44
	|-EqualityComparer<Vector2>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8046F00 Offset: 0x8046F00 VA: 0x8046F00
	|-EqualityComparer<Vector2Int>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8047F00 Offset: 0x8047F00 VA: 0x8047F00
	|-EqualityComparer<Vector3>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8048F70 Offset: 0x8048F70 VA: 0x8048F70
	|-EqualityComparer<Vector4>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8049FA0 Offset: 0x8049FA0 VA: 0x8049FA0
	|-EqualityComparer<VertexAttributeDescriptor>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x804B290 Offset: 0x804B290 VA: 0x804B290
	|-EqualityComparer<__Il2CppFullySharedGenericType>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x804C320 Offset: 0x804C320 VA: 0x804C320
	|-EqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x804D4E0 Offset: 0x804D4E0 VA: 0x804D4E0
	|-EqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x804E6D0 Offset: 0x804E6D0 VA: 0x804E6D0
	|-EqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x804F724 Offset: 0x804F724 VA: 0x804F724
	|-EqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8050764 Offset: 0x8050764 VA: 0x8050764
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x80517AC Offset: 0x80517AC VA: 0x80517AC
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x805277C Offset: 0x805277C VA: 0x805277C
	|-EqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8053720 Offset: 0x8053720 VA: 0x8053720
	|-EqualityComparer<GrassSystem.GrassBufferInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8054708 Offset: 0x8054708 VA: 0x8054708
	|-EqualityComparer<GrassSystem.GrassInstSimInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x80556F4 Offset: 0x80556F4 VA: 0x80556F4
	|-EqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8056724 Offset: 0x8056724 VA: 0x8056724
	|-EqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x805776C Offset: 0x805776C VA: 0x805776C
	|-EqualityComparer<LevelAirdrop.IFMCJJLPJIF>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x805875C Offset: 0x805875C VA: 0x805875C
	|-EqualityComparer<LightmapStorage.RendererInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x80597DC Offset: 0x80597DC VA: 0x80597DC
	|-EqualityComparer<MeteorEffectController.MeteorShowerTime>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x805A844 Offset: 0x805A844 VA: 0x805A844
	|-EqualityComparer<ParticleSystem.MinMaxCurve>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x805B98C Offset: 0x805B98C VA: 0x805B98C
	|-EqualityComparer<ParticleSystem.Particle>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x805CAE0 Offset: 0x805CAE0 VA: 0x805CAE0
	|-EqualityComparer<Player.MHCOMBHKKMK>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x805DAFC Offset: 0x805DAFC VA: 0x805DAFC
	|-EqualityComparer<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x805EB2C Offset: 0x805EB2C VA: 0x805EB2C
	|-EqualityComparer<Regex.CachedCodeEntryKey>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x805FB48 Offset: 0x805FB48 VA: 0x805FB48
	|-EqualityComparer<RegexCharClass.SingleRange>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8060B78 Offset: 0x8060B78 VA: 0x8060B78
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8061C28 Offset: 0x8061C28 VA: 0x8061C28
	|-EqualityComparer<TypewriterEffect.FadeEntry>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8062CD8 Offset: 0x8062CD8 VA: 0x8062CD8
	|-EqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8063D20 Offset: 0x8063D20 VA: 0x8063D20
	|-EqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8064CF0 Offset: 0x8064CF0 VA: 0x8064CF0
	|-EqualityComparer<UGCEditorManager.ExportPendingCallback>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8065CC0 Offset: 0x8065CC0 VA: 0x8065CC0
	|-EqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8066C90 Offset: 0x8066C90 VA: 0x8066C90
	|-EqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8067D28 Offset: 0x8067D28 VA: 0x8067D28
	|-EqualityComparer<UICamera.DepthEntry>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8068E50 Offset: 0x8068E50 VA: 0x8068E50
	|-EqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8069FB8 Offset: 0x8069FB8 VA: 0x8069FB8
	|-EqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x806B06C Offset: 0x806B06C VA: 0x806B06C
	|-EqualityComparer<UIHudOBCountController.LikeDisplayData>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x806C05C Offset: 0x806C05C VA: 0x806C05C
	|-EqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x806D094 Offset: 0x806D094 VA: 0x806D094
	|-EqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x806E080 Offset: 0x806E080 VA: 0x806E080
	|-EqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x806F01C Offset: 0x806F01C VA: 0x806F01C
	|-EqualityComparer<UINIP26SYSStarBoardController.BoardSound>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8070020 Offset: 0x8070020 VA: 0x8070020
	|-EqualityComparer<UIPanel.NativeDrawCallRange>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x80710E8 Offset: 0x80710E8 VA: 0x80710E8
	|-EqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x80721C8 Offset: 0x80721C8 VA: 0x80721C8
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x8073210 Offset: 0x8073210 VA: 0x8073210
	|-EqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.System.Collections.IEqualityComparer.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private bool System.Collections.IEqualityComparer.Equals(object x, object y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7FAD414 Offset: 0x7FAD414 VA: 0x7FAD414
	|-EqualityComparer<ArraySegment<byte>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FAE478 Offset: 0x7FAE478 VA: 0x7FAE478
	|-EqualityComparer<IntervalTree.Entry<object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FAF4D0 Offset: 0x7FAF4D0 VA: 0x7FAF4D0
	|-EqualityComparer<KeyValuePair<Bounds, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FB049C Offset: 0x7FB049C VA: 0x7FB049C
	|-EqualityComparer<KeyValuePair<byte, uint>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FB14A4 Offset: 0x7FB14A4 VA: 0x7FB14A4
	|-EqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FB2470 Offset: 0x7FB2470 VA: 0x7FB2470
	|-EqualityComparer<KeyValuePair<int, bool>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FB340C Offset: 0x7FB340C VA: 0x7FB340C
	|-EqualityComparer<KeyValuePair<int, short>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FB43A8 Offset: 0x7FB43A8 VA: 0x7FB43A8
	|-EqualityComparer<KeyValuePair<int, int>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FB5374 Offset: 0x7FB5374 VA: 0x7FB5374
	|-EqualityComparer<KeyValuePair<int, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FB6314 Offset: 0x7FB6314 VA: 0x7FB6314
	|-EqualityComparer<KeyValuePair<int, ResourceID>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FB72B0 Offset: 0x7FB72B0 VA: 0x7FB72B0
	|-EqualityComparer<KeyValuePair<int, uint>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FB827C Offset: 0x7FB827C VA: 0x7FB827C
	|-EqualityComparer<KeyValuePair<long, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FB924C Offset: 0x7FB924C VA: 0x7FB924C
	|-EqualityComparer<KeyValuePair<IntPtr, int>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FBA21C Offset: 0x7FBA21C VA: 0x7FBA21C
	|-EqualityComparer<KeyValuePair<object, bool>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FBB1EC Offset: 0x7FBB1EC VA: 0x7FBB1EC
	|-EqualityComparer<KeyValuePair<object, int>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FBC1BC Offset: 0x7FBC1BC VA: 0x7FBC1BC
	|-EqualityComparer<KeyValuePair<object, long>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FBD18C Offset: 0x7FBD18C VA: 0x7FBD18C
	|-EqualityComparer<KeyValuePair<object, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FBE15C Offset: 0x7FBE15C VA: 0x7FBE15C
	|-EqualityComparer<KeyValuePair<object, uint>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FBF12C Offset: 0x7FBF12C VA: 0x7FBF12C
	|-EqualityComparer<KeyValuePair<ResourceID, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FC00FC Offset: 0x7FC00FC VA: 0x7FC00FC
	|-EqualityComparer<KeyValuePair<float, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FC109C Offset: 0x7FC109C VA: 0x7FC109C
	|-EqualityComparer<KeyValuePair<uint, bool>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FC2038 Offset: 0x7FC2038 VA: 0x7FC2038
	|-EqualityComparer<KeyValuePair<uint, int>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FC3004 Offset: 0x7FC3004 VA: 0x7FC3004
	|-EqualityComparer<KeyValuePair<uint, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FC3FA4 Offset: 0x7FC3FA4 VA: 0x7FC3FA4
	|-EqualityComparer<KeyValuePair<uint, uint>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FC4FEC Offset: 0x7FC4FEC VA: 0x7FC4FEC
	|-EqualityComparer<KeyValuePair<Vector3, float>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FC5FD8 Offset: 0x7FC5FD8 VA: 0x7FC5FD8
	|-EqualityComparer<Nullable<bool>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FC6FE4 Offset: 0x7FC6FE4 VA: 0x7FC6FE4
	|-EqualityComparer<Nullable<Vector3>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FC7F9C Offset: 0x7FC7F9C VA: 0x7FC7F9C
	|-EqualityComparer<Pair<uint, Int32Enum>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FC8F68 Offset: 0x7FC8F68 VA: 0x7FC8F68
	|-EqualityComparer<Pair<uint, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FC9F08 Offset: 0x7FC9F08 VA: 0x7FC9F08
	|-EqualityComparer<Pair<uint, uint>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FCAEA8 Offset: 0x7FCAEA8 VA: 0x7FCAEA8
	|-EqualityComparer<ValueTuple<bool>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FCBE74 Offset: 0x7FCBE74 VA: 0x7FCBE74
	|-EqualityComparer<ValueTuple<object, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FCCED8 Offset: 0x7FCCED8 VA: 0x7FCCED8
	|-EqualityComparer<ValueTuple<object, object, float>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FCDEC4 Offset: 0x7FCDEC4 VA: 0x7FCDEC4
	|-EqualityComparer<AnimatorClipInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FCEEA4 Offset: 0x7FCEEA4 VA: 0x7FCEEA4
	|-EqualityComparer<AnimatorClipInfoEx>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FCFE7C Offset: 0x7FCFE7C VA: 0x7FCFE7C
	|-EqualityComparer<ArrayMetadata>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FD0E4C Offset: 0x7FD0E4C VA: 0x7FD0E4C
	|-EqualityComparer<ArrayMetadata>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FD1E58 Offset: 0x7FD1E58 VA: 0x7FD1E58
	|-EqualityComparer<BoneWeight>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FD2E28 Offset: 0x7FD2E28 VA: 0x7FD2E28
	|-EqualityComparer<bool>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FD3E88 Offset: 0x7FD3E88 VA: 0x7FD3E88
	|-EqualityComparer<Bounds>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FD4E78 Offset: 0x7FD4E78 VA: 0x7FD4E78
	|-EqualityComparer<byte>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FD5E14 Offset: 0x7FD5E14 VA: 0x7FD5E14
	|-EqualityComparer<char>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FD6E5C Offset: 0x7FD6E5C VA: 0x7FD6E5C
	|-EqualityComparer<Color>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FD7E38 Offset: 0x7FD7E38 VA: 0x7FD7E38
	|-EqualityComparer<Color32>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FD8F4C Offset: 0x7FD8F4C VA: 0x7FD8F4C
	|-EqualityComparer<CombineInstance>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FD9FA8 Offset: 0x7FD9FA8 VA: 0x7FD9FA8
	|-EqualityComparer<ConstraintSource>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FDAF54 Offset: 0x7FDAF54 VA: 0x7FDAF54
	|-EqualityComparer<double>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FDBFC4 Offset: 0x7FDBFC4 VA: 0x7FDBFC4
	|-EqualityComparer<EntityInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FDCFE0 Offset: 0x7FDCFE0 VA: 0x7FDCFE0
	|-EqualityComparer<FCoroutine>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FDDFEC Offset: 0x7FDDFEC VA: 0x7FDDFEC
	|-EqualityComparer<Frame>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FDEFB8 Offset: 0x7FDEFB8 VA: 0x7FDEFB8
	|-EqualityComparer<GCHandle>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FE0018 Offset: 0x7FE0018 VA: 0x7FE0018
	|-EqualityComparer<HMGPJFPFGNN>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FE1004 Offset: 0x7FE1004 VA: 0x7FE1004
	|-EqualityComparer<short>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FE1FA0 Offset: 0x7FE1FA0 VA: 0x7FE1FA0
	|-EqualityComparer<int>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FE2F3C Offset: 0x7FE2F3C VA: 0x7FE2F3C
	|-EqualityComparer<Int32Enum>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FE3ED8 Offset: 0x7FE3ED8 VA: 0x7FE3ED8
	|-EqualityComparer<long>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FE4E74 Offset: 0x7FE4E74 VA: 0x7FE4E74
	|-EqualityComparer<IntPtr>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x7FE5E40 Offset: 0x7FE5E40 VA: 0x7FE5E40
	|-EqualityComparer<IntervalNode>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x80259B8 Offset: 0x80259B8 VA: 0x80259B8
	|-EqualityComparer<IntervalTreeNode>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8026A70 Offset: 0x8026A70 VA: 0x8026A70
	|-EqualityComparer<Matrix4x4>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8027A50 Offset: 0x8027A50 VA: 0x8027A50
	|-EqualityComparer<object>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8028A94 Offset: 0x8028A94 VA: 0x8028A94
	|-EqualityComparer<ObjectMetadata>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8029B44 Offset: 0x8029B44 VA: 0x8029B44
	|-EqualityComparer<ObjectMetadata>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x802AB60 Offset: 0x802AB60 VA: 0x802AB60
	|-EqualityComparer<Playable>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x802BB6C Offset: 0x802BB6C VA: 0x802BB6C
	|-EqualityComparer<PlayableBinding>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x802CB68 Offset: 0x802CB68 VA: 0x802CB68
	|-EqualityComparer<PlayableGraph>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x802DBCC Offset: 0x802DBCC VA: 0x802DBCC
	|-EqualityComparer<PropertyMetadata>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x802EC7C Offset: 0x802EC7C VA: 0x802EC7C
	|-EqualityComparer<PropertyMetadata>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x802FD14 Offset: 0x802FD14 VA: 0x802FD14
	|-EqualityComparer<Quaternion>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8030DBC Offset: 0x8030DBC VA: 0x8030DBC
	|-EqualityComparer<RaycastHit>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8031E74 Offset: 0x8031E74 VA: 0x8031E74
	|-EqualityComparer<RaycastHit2D>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8032F0C Offset: 0x8032F0C VA: 0x8032F0C
	|-EqualityComparer<Rect>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8033F18 Offset: 0x8033F18 VA: 0x8033F18
	|-EqualityComparer<RenderInstancedDataLayout>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8034EB8 Offset: 0x8034EB8 VA: 0x8034EB8
	|-EqualityComparer<ResourceID>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8035E84 Offset: 0x8035E84 VA: 0x8035E84
	|-EqualityComparer<ResourceLocator>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8036E28 Offset: 0x8036E28 VA: 0x8036E28
	|-EqualityComparer<sbyte>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8037DC4 Offset: 0x8037DC4 VA: 0x8037DC4
	|-EqualityComparer<Scene>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8038D6C Offset: 0x8038D6C VA: 0x8038D6C
	|-EqualityComparer<float>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8039EA0 Offset: 0x8039EA0 VA: 0x8039EA0
	|-EqualityComparer<SphericalHarmonicsL2>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x803AF04 Offset: 0x803AF04 VA: 0x803AF04
	|-EqualityComparer<StringSlice>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x803BF70 Offset: 0x803BF70 VA: 0x803BF70
	|-EqualityComparer<SubMeshDescriptor>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x803D028 Offset: 0x803D028 VA: 0x803D028
	|-EqualityComparer<SubmeshInstruction>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x803E014 Offset: 0x803E014 VA: 0x803E014
	|-EqualityComparer<TerrainTileCoord>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x803F074 Offset: 0x803F074 VA: 0x803F074
	|-EqualityComparer<UGCBytecodeInstruction>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x80401E8 Offset: 0x80401E8 VA: 0x80401E8
	|-EqualityComparer<UIVertex>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x804124C Offset: 0x804124C VA: 0x804124C
	|-EqualityComparer<UInt128>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x80421EC Offset: 0x80421EC VA: 0x80421EC
	|-EqualityComparer<ushort>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8043188 Offset: 0x8043188 VA: 0x8043188
	|-EqualityComparer<uint>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8044124 Offset: 0x8044124 VA: 0x8044124
	|-EqualityComparer<UInt32Enum>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x80450C0 Offset: 0x80450C0 VA: 0x80450C0
	|-EqualityComparer<ulong>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8046098 Offset: 0x8046098 VA: 0x8046098
	|-EqualityComparer<Vector2>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8047044 Offset: 0x8047044 VA: 0x8047044
	|-EqualityComparer<Vector2Int>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8048068 Offset: 0x8048068 VA: 0x8048068
	|-EqualityComparer<Vector3>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x80490DC Offset: 0x80490DC VA: 0x80490DC
	|-EqualityComparer<Vector4>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x804A0E8 Offset: 0x804A0E8 VA: 0x804A0E8
	|-EqualityComparer<VertexAttributeDescriptor>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x804B444 Offset: 0x804B444 VA: 0x804B444
	|-EqualityComparer<__Il2CppFullySharedGenericType>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x804C468 Offset: 0x804C468 VA: 0x804C468
	|-EqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x804D6C0 Offset: 0x804D6C0 VA: 0x804D6C0
	|-EqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x804E850 Offset: 0x804E850 VA: 0x804E850
	|-EqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x804F86C Offset: 0x804F86C VA: 0x804F86C
	|-EqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x80508D8 Offset: 0x80508D8 VA: 0x80508D8
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x80518F4 Offset: 0x80518F4 VA: 0x80518F4
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x80528C4 Offset: 0x80528C4 VA: 0x80528C4
	|-EqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8053864 Offset: 0x8053864 VA: 0x8053864
	|-EqualityComparer<GrassSystem.GrassBufferInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x805486C Offset: 0x805486C VA: 0x805486C
	|-EqualityComparer<GrassSystem.GrassInstSimInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8055838 Offset: 0x8055838 VA: 0x8055838
	|-EqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8056898 Offset: 0x8056898 VA: 0x8056898
	|-EqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x80578B4 Offset: 0x80578B4 VA: 0x80578B4
	|-EqualityComparer<LevelAirdrop.IFMCJJLPJIF>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x80588C0 Offset: 0x80588C0 VA: 0x80588C0
	|-EqualityComparer<LightmapStorage.RendererInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8059950 Offset: 0x8059950 VA: 0x8059950
	|-EqualityComparer<MeteorEffectController.MeteorShowerTime>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x805A9A8 Offset: 0x805A9A8 VA: 0x805A9A8
	|-EqualityComparer<ParticleSystem.MinMaxCurve>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x805BB3C Offset: 0x805BB3C VA: 0x805BB3C
	|-EqualityComparer<ParticleSystem.Particle>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x805CC54 Offset: 0x805CC54 VA: 0x805CC54
	|-EqualityComparer<Player.MHCOMBHKKMK>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x805DC40 Offset: 0x805DC40 VA: 0x805DC40
	|-EqualityComparer<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x805ECA0 Offset: 0x805ECA0 VA: 0x805ECA0
	|-EqualityComparer<Regex.CachedCodeEntryKey>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x805FC8C Offset: 0x805FC8C VA: 0x805FC8C
	|-EqualityComparer<RegexCharClass.SingleRange>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8060CEC Offset: 0x8060CEC VA: 0x8060CEC
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8061D9C Offset: 0x8061D9C VA: 0x8061D9C
	|-EqualityComparer<TypewriterEffect.FadeEntry>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8062E4C Offset: 0x8062E4C VA: 0x8062E4C
	|-EqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8063E68 Offset: 0x8063E68 VA: 0x8063E68
	|-EqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8064E38 Offset: 0x8064E38 VA: 0x8064E38
	|-EqualityComparer<UGCEditorManager.ExportPendingCallback>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8065E08 Offset: 0x8065E08 VA: 0x8065E08
	|-EqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8066DE4 Offset: 0x8066DE4 VA: 0x8066DE4
	|-EqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8067EAC Offset: 0x8067EAC VA: 0x8067EAC
	|-EqualityComparer<UICamera.DepthEntry>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8068FD4 Offset: 0x8068FD4 VA: 0x8068FD4
	|-EqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x806A158 Offset: 0x806A158 VA: 0x806A158
	|-EqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x806B1B4 Offset: 0x806B1B4 VA: 0x806B1B4
	|-EqualityComparer<UIHudOBCountController.LikeDisplayData>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x806C1C0 Offset: 0x806C1C0 VA: 0x806C1C0
	|-EqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x806D1F8 Offset: 0x806D1F8 VA: 0x806D1F8
	|-EqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x806E1C4 Offset: 0x806E1C4 VA: 0x806E1C4
	|-EqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x806F16C Offset: 0x806F16C VA: 0x806F16C
	|-EqualityComparer<UINIP26SYSStarBoardController.BoardSound>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8070184 Offset: 0x8070184 VA: 0x8070184
	|-EqualityComparer<UIPanel.NativeDrawCallRange>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x807126C Offset: 0x807126C VA: 0x807126C
	|-EqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x807233C Offset: 0x807233C VA: 0x807233C
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x8073364 Offset: 0x8073364 VA: 0x8073364
	|-EqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.System.Collections.IEqualityComparer.Equals
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7FAD67C Offset: 0x7FAD67C VA: 0x7FAD67C
	|-EqualityComparer<ArraySegment<byte>>..ctor
	|
	|-RVA: 0x7FAE72C Offset: 0x7FAE72C VA: 0x7FAE72C
	|-EqualityComparer<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x7FAF764 Offset: 0x7FAF764 VA: 0x7FAF764
	|-EqualityComparer<KeyValuePair<Bounds, object>>..ctor
	|
	|-RVA: 0x7FB0700 Offset: 0x7FB0700 VA: 0x7FB0700
	|-EqualityComparer<KeyValuePair<byte, uint>>..ctor
	|
	|-RVA: 0x7FB1738 Offset: 0x7FB1738 VA: 0x7FB1738
	|-EqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x7FB26D4 Offset: 0x7FB26D4 VA: 0x7FB26D4
	|-EqualityComparer<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0x7FB3670 Offset: 0x7FB3670 VA: 0x7FB3670
	|-EqualityComparer<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x7FB460C Offset: 0x7FB460C VA: 0x7FB460C
	|-EqualityComparer<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x7FB55DC Offset: 0x7FB55DC VA: 0x7FB55DC
	|-EqualityComparer<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x7FB6578 Offset: 0x7FB6578 VA: 0x7FB6578
	|-EqualityComparer<KeyValuePair<int, ResourceID>>..ctor
	|
	|-RVA: 0x7FB7514 Offset: 0x7FB7514 VA: 0x7FB7514
	|-EqualityComparer<KeyValuePair<int, uint>>..ctor
	|
	|-RVA: 0x7FB84E4 Offset: 0x7FB84E4 VA: 0x7FB84E4
	|-EqualityComparer<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x7FB94B4 Offset: 0x7FB94B4 VA: 0x7FB94B4
	|-EqualityComparer<KeyValuePair<IntPtr, int>>..ctor
	|
	|-RVA: 0x7FBA484 Offset: 0x7FBA484 VA: 0x7FBA484
	|-EqualityComparer<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x7FBB454 Offset: 0x7FBB454 VA: 0x7FBB454
	|-EqualityComparer<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0x7FBC424 Offset: 0x7FBC424 VA: 0x7FBC424
	|-EqualityComparer<KeyValuePair<object, long>>..ctor
	|
	|-RVA: 0x7FBD3F4 Offset: 0x7FBD3F4 VA: 0x7FBD3F4
	|-EqualityComparer<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7FBE3C4 Offset: 0x7FBE3C4 VA: 0x7FBE3C4
	|-EqualityComparer<KeyValuePair<object, uint>>..ctor
	|
	|-RVA: 0x7FBF394 Offset: 0x7FBF394 VA: 0x7FBF394
	|-EqualityComparer<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x7FC0364 Offset: 0x7FC0364 VA: 0x7FC0364
	|-EqualityComparer<KeyValuePair<float, object>>..ctor
	|
	|-RVA: 0x7FC1300 Offset: 0x7FC1300 VA: 0x7FC1300
	|-EqualityComparer<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x7FC229C Offset: 0x7FC229C VA: 0x7FC229C
	|-EqualityComparer<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0x7FC326C Offset: 0x7FC326C VA: 0x7FC326C
	|-EqualityComparer<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x7FC4208 Offset: 0x7FC4208 VA: 0x7FC4208
	|-EqualityComparer<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x7FC5290 Offset: 0x7FC5290 VA: 0x7FC5290
	|-EqualityComparer<KeyValuePair<Vector3, float>>..ctor
	|
	|-RVA: 0x7FC6250 Offset: 0x7FC6250 VA: 0x7FC6250
	|-EqualityComparer<Nullable<bool>>..ctor
	|
	|-RVA: 0x7FC7264 Offset: 0x7FC7264 VA: 0x7FC7264
	|-EqualityComparer<Nullable<Vector3>>..ctor
	|
	|-RVA: 0x7FC8200 Offset: 0x7FC8200 VA: 0x7FC8200
	|-EqualityComparer<Pair<uint, Int32Enum>>..ctor
	|
	|-RVA: 0x7FC91D0 Offset: 0x7FC91D0 VA: 0x7FC91D0
	|-EqualityComparer<Pair<uint, object>>..ctor
	|
	|-RVA: 0x7FCA16C Offset: 0x7FCA16C VA: 0x7FCA16C
	|-EqualityComparer<Pair<uint, uint>>..ctor
	|
	|-RVA: 0x7FCB10C Offset: 0x7FCB10C VA: 0x7FCB10C
	|-EqualityComparer<ValueTuple<bool>>..ctor
	|
	|-RVA: 0x7FCC0DC Offset: 0x7FCC0DC VA: 0x7FCC0DC
	|-EqualityComparer<ValueTuple<object, object>>..ctor
	|
	|-RVA: 0x7FCD18C Offset: 0x7FCD18C VA: 0x7FCD18C
	|-EqualityComparer<ValueTuple<object, object, float>>..ctor
	|
	|-RVA: 0x7FCE128 Offset: 0x7FCE128 VA: 0x7FCE128
	|-EqualityComparer<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x7FCF114 Offset: 0x7FCF114 VA: 0x7FCF114
	|-EqualityComparer<AnimatorClipInfoEx>..ctor
	|
	|-RVA: 0x7FD00E4 Offset: 0x7FD00E4 VA: 0x7FD00E4
	|-EqualityComparer<ArrayMetadata>..ctor
	|
	|-RVA: 0x7FD10B4 Offset: 0x7FD10B4 VA: 0x7FD10B4
	|-EqualityComparer<ArrayMetadata>..ctor
	|
	|-RVA: 0x7FD20EC Offset: 0x7FD20EC VA: 0x7FD20EC
	|-EqualityComparer<BoneWeight>..ctor
	|
	|-RVA: 0x7FD308C Offset: 0x7FD308C VA: 0x7FD308C
	|-EqualityComparer<bool>..ctor
	|
	|-RVA: 0x7FD413C Offset: 0x7FD413C VA: 0x7FD413C
	|-EqualityComparer<Bounds>..ctor
	|
	|-RVA: 0x7FD50DC Offset: 0x7FD50DC VA: 0x7FD50DC
	|-EqualityComparer<byte>..ctor
	|
	|-RVA: 0x7FD6078 Offset: 0x7FD6078 VA: 0x7FD6078
	|-EqualityComparer<char>..ctor
	|
	|-RVA: 0x7FD7100 Offset: 0x7FD7100 VA: 0x7FD7100
	|-EqualityComparer<Color>..ctor
	|
	|-RVA: 0x7FD809C Offset: 0x7FD809C VA: 0x7FD809C
	|-EqualityComparer<Color32>..ctor
	|
	|-RVA: 0x7FD9240 Offset: 0x7FD9240 VA: 0x7FD9240
	|-EqualityComparer<CombineInstance>..ctor
	|
	|-RVA: 0x7FDA210 Offset: 0x7FDA210 VA: 0x7FDA210
	|-EqualityComparer<ConstraintSource>..ctor
	|
	|-RVA: 0x7FDB1C8 Offset: 0x7FDB1C8 VA: 0x7FDB1C8
	|-EqualityComparer<double>..ctor
	|
	|-RVA: 0x7FDC278 Offset: 0x7FDC278 VA: 0x7FDC278
	|-EqualityComparer<EntityInfo>..ctor
	|
	|-RVA: 0x7FDD248 Offset: 0x7FDD248 VA: 0x7FDD248
	|-EqualityComparer<FCoroutine>..ctor
	|
	|-RVA: 0x7FDE280 Offset: 0x7FDE280 VA: 0x7FDE280
	|-EqualityComparer<Frame>..ctor
	|
	|-RVA: 0x7FDF21C Offset: 0x7FDF21C VA: 0x7FDF21C
	|-EqualityComparer<GCHandle>..ctor
	|
	|-RVA: 0x7FE02CC Offset: 0x7FE02CC VA: 0x7FE02CC
	|-EqualityComparer<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x7FE1268 Offset: 0x7FE1268 VA: 0x7FE1268
	|-EqualityComparer<short>..ctor
	|
	|-RVA: 0x7FE2204 Offset: 0x7FE2204 VA: 0x7FE2204
	|-EqualityComparer<int>..ctor
	|
	|-RVA: 0x7FE31A0 Offset: 0x7FE31A0 VA: 0x7FE31A0
	|-EqualityComparer<Int32Enum>..ctor
	|
	|-RVA: 0x7FE413C Offset: 0x7FE413C VA: 0x7FE413C
	|-EqualityComparer<long>..ctor
	|
	|-RVA: 0x7FE50D8 Offset: 0x7FE50D8 VA: 0x7FE50D8
	|-EqualityComparer<IntPtr>..ctor
	|
	|-RVA: 0x7FE60A8 Offset: 0x7FE60A8 VA: 0x7FE60A8
	|-EqualityComparer<IntervalNode>..ctor
	|
	|-RVA: 0x8025C6C Offset: 0x8025C6C VA: 0x8025C6C
	|-EqualityComparer<IntervalTreeNode>..ctor
	|
	|-RVA: 0x8026D24 Offset: 0x8026D24 VA: 0x8026D24
	|-EqualityComparer<Matrix4x4>..ctor
	|
	|-RVA: 0x8027C98 Offset: 0x8027C98 VA: 0x8027C98
	|-EqualityComparer<object>..ctor
	|
	|-RVA: 0x8028D48 Offset: 0x8028D48 VA: 0x8028D48
	|-EqualityComparer<ObjectMetadata>..ctor
	|
	|-RVA: 0x8029DF8 Offset: 0x8029DF8 VA: 0x8029DF8
	|-EqualityComparer<ObjectMetadata>..ctor
	|
	|-RVA: 0x802ADC8 Offset: 0x802ADC8 VA: 0x802ADC8
	|-EqualityComparer<Playable>..ctor
	|
	|-RVA: 0x802BE00 Offset: 0x802BE00 VA: 0x802BE00
	|-EqualityComparer<PlayableBinding>..ctor
	|
	|-RVA: 0x802CDD0 Offset: 0x802CDD0 VA: 0x802CDD0
	|-EqualityComparer<PlayableGraph>..ctor
	|
	|-RVA: 0x802DE80 Offset: 0x802DE80 VA: 0x802DE80
	|-EqualityComparer<PropertyMetadata>..ctor
	|
	|-RVA: 0x802EF30 Offset: 0x802EF30 VA: 0x802EF30
	|-EqualityComparer<PropertyMetadata>..ctor
	|
	|-RVA: 0x802FFB8 Offset: 0x802FFB8 VA: 0x802FFB8
	|-EqualityComparer<Quaternion>..ctor
	|
	|-RVA: 0x8031070 Offset: 0x8031070 VA: 0x8031070
	|-EqualityComparer<RaycastHit>..ctor
	|
	|-RVA: 0x8032128 Offset: 0x8032128 VA: 0x8032128
	|-EqualityComparer<RaycastHit2D>..ctor
	|
	|-RVA: 0x80331B0 Offset: 0x80331B0 VA: 0x80331B0
	|-EqualityComparer<Rect>..ctor
	|
	|-RVA: 0x8034180 Offset: 0x8034180 VA: 0x8034180
	|-EqualityComparer<RenderInstancedDataLayout>..ctor
	|
	|-RVA: 0x803511C Offset: 0x803511C VA: 0x803511C
	|-EqualityComparer<ResourceID>..ctor
	|
	|-RVA: 0x80360EC Offset: 0x80360EC VA: 0x80360EC
	|-EqualityComparer<ResourceLocator>..ctor
	|
	|-RVA: 0x803708C Offset: 0x803708C VA: 0x803708C
	|-EqualityComparer<sbyte>..ctor
	|
	|-RVA: 0x8038028 Offset: 0x8038028 VA: 0x8038028
	|-EqualityComparer<Scene>..ctor
	|
	|-RVA: 0x8038FE0 Offset: 0x8038FE0 VA: 0x8038FE0
	|-EqualityComparer<float>..ctor
	|
	|-RVA: 0x803A19C Offset: 0x803A19C VA: 0x803A19C
	|-EqualityComparer<SphericalHarmonicsL2>..ctor
	|
	|-RVA: 0x803B16C Offset: 0x803B16C VA: 0x803B16C
	|-EqualityComparer<StringSlice>..ctor
	|
	|-RVA: 0x803C224 Offset: 0x803C224 VA: 0x803C224
	|-EqualityComparer<SubMeshDescriptor>..ctor
	|
	|-RVA: 0x803D2DC Offset: 0x803D2DC VA: 0x803D2DC
	|-EqualityComparer<SubmeshInstruction>..ctor
	|
	|-RVA: 0x803E278 Offset: 0x803E278 VA: 0x803E278
	|-EqualityComparer<TerrainTileCoord>..ctor
	|
	|-RVA: 0x803F328 Offset: 0x803F328 VA: 0x803F328
	|-EqualityComparer<UGCBytecodeInstruction>..ctor
	|
	|-RVA: 0x80404E4 Offset: 0x80404E4 VA: 0x80404E4
	|-EqualityComparer<UIVertex>..ctor
	|
	|-RVA: 0x80414B4 Offset: 0x80414B4 VA: 0x80414B4
	|-EqualityComparer<UInt128>..ctor
	|
	|-RVA: 0x8042450 Offset: 0x8042450 VA: 0x8042450
	|-EqualityComparer<ushort>..ctor
	|
	|-RVA: 0x80433EC Offset: 0x80433EC VA: 0x80433EC
	|-EqualityComparer<uint>..ctor
	|
	|-RVA: 0x8044388 Offset: 0x8044388 VA: 0x8044388
	|-EqualityComparer<UInt32Enum>..ctor
	|
	|-RVA: 0x8045324 Offset: 0x8045324 VA: 0x8045324
	|-EqualityComparer<ulong>..ctor
	|
	|-RVA: 0x804630C Offset: 0x804630C VA: 0x804630C
	|-EqualityComparer<Vector2>..ctor
	|
	|-RVA: 0x80472A8 Offset: 0x80472A8 VA: 0x80472A8
	|-EqualityComparer<Vector2Int>..ctor
	|
	|-RVA: 0x80482F8 Offset: 0x80482F8 VA: 0x80482F8
	|-EqualityComparer<Vector3>..ctor
	|
	|-RVA: 0x8049380 Offset: 0x8049380 VA: 0x8049380
	|-EqualityComparer<Vector4>..ctor
	|
	|-RVA: 0x804A350 Offset: 0x804A350 VA: 0x804A350
	|-EqualityComparer<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x804B700 Offset: 0x804B700 VA: 0x804B700
	|-EqualityComparer<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x804C6D0 Offset: 0x804C6D0 VA: 0x804C6D0
	|-EqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>..ctor
	|
	|-RVA: 0x804DA34 Offset: 0x804DA34 VA: 0x804DA34
	|-EqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>..ctor
	|
	|-RVA: 0x804EB04 Offset: 0x804EB04 VA: 0x804EB04
	|-EqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>..ctor
	|
	|-RVA: 0x804FAD4 Offset: 0x804FAD4 VA: 0x804FAD4
	|-EqualityComparer<AdminAbuseChatHistoryFeed.StableKey>..ctor
	|
	|-RVA: 0x8050B8C Offset: 0x8050B8C VA: 0x8050B8C
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x8051B5C Offset: 0x8051B5C VA: 0x8051B5C
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x8052B2C Offset: 0x8052B2C VA: 0x8052B2C
	|-EqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>..ctor
	|
	|-RVA: 0x8053AC8 Offset: 0x8053AC8 VA: 0x8053AC8
	|-EqualityComparer<GrassSystem.GrassBufferInfo>..ctor
	|
	|-RVA: 0x8054B00 Offset: 0x8054B00 VA: 0x8054B00
	|-EqualityComparer<GrassSystem.GrassInstSimInfo>..ctor
	|
	|-RVA: 0x8055A9C Offset: 0x8055A9C VA: 0x8055A9C
	|-EqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>..ctor
	|
	|-RVA: 0x8056B4C Offset: 0x8056B4C VA: 0x8056B4C
	|-EqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>..ctor
	|
	|-RVA: 0x8057B1C Offset: 0x8057B1C VA: 0x8057B1C
	|-EqualityComparer<LevelAirdrop.IFMCJJLPJIF>..ctor
	|
	|-RVA: 0x8058B54 Offset: 0x8058B54 VA: 0x8058B54
	|-EqualityComparer<LightmapStorage.RendererInfo>..ctor
	|
	|-RVA: 0x8059C04 Offset: 0x8059C04 VA: 0x8059C04
	|-EqualityComparer<MeteorEffectController.MeteorShowerTime>..ctor
	|
	|-RVA: 0x805AC3C Offset: 0x805AC3C VA: 0x805AC3C
	|-EqualityComparer<ParticleSystem.MinMaxCurve>..ctor
	|
	|-RVA: 0x805BE50 Offset: 0x805BE50 VA: 0x805BE50
	|-EqualityComparer<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x805CF08 Offset: 0x805CF08 VA: 0x805CF08
	|-EqualityComparer<Player.MHCOMBHKKMK>..ctor
	|
	|-RVA: 0x805DEA4 Offset: 0x805DEA4 VA: 0x805DEA4
	|-EqualityComparer<PlayerAudioComponent.LACMABJNPLK>..ctor
	|
	|-RVA: 0x805EF54 Offset: 0x805EF54 VA: 0x805EF54
	|-EqualityComparer<Regex.CachedCodeEntryKey>..ctor
	|
	|-RVA: 0x805FEF0 Offset: 0x805FEF0 VA: 0x805FEF0
	|-EqualityComparer<RegexCharClass.SingleRange>..ctor
	|
	|-RVA: 0x8060FA0 Offset: 0x8060FA0 VA: 0x8060FA0
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x8062050 Offset: 0x8062050 VA: 0x8062050
	|-EqualityComparer<TypewriterEffect.FadeEntry>..ctor
	|
	|-RVA: 0x8063100 Offset: 0x8063100 VA: 0x8063100
	|-EqualityComparer<UGCAssetProviderStore.IndexFileCandidate>..ctor
	|
	|-RVA: 0x80640D0 Offset: 0x80640D0 VA: 0x80640D0
	|-EqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>..ctor
	|
	|-RVA: 0x80650A0 Offset: 0x80650A0 VA: 0x80650A0
	|-EqualityComparer<UGCEditorManager.ExportPendingCallback>..ctor
	|
	|-RVA: 0x8066070 Offset: 0x8066070 VA: 0x8066070
	|-EqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>..ctor
	|
	|-RVA: 0x8067058 Offset: 0x8067058 VA: 0x8067058
	|-EqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..ctor
	|
	|-RVA: 0x8068180 Offset: 0x8068180 VA: 0x8068180
	|-EqualityComparer<UICamera.DepthEntry>..ctor
	|
	|-RVA: 0x80692A8 Offset: 0x80692A8 VA: 0x80692A8
	|-EqualityComparer<UIFlashStoreNavigation.UICommonGuideData>..ctor
	|
	|-RVA: 0x806A44C Offset: 0x806A44C VA: 0x806A44C
	|-EqualityComparer<UIHudNameEnemyController.DamageLabelRequest>..ctor
	|
	|-RVA: 0x806B41C Offset: 0x806B41C VA: 0x806B41C
	|-EqualityComparer<UIHudOBCountController.LikeDisplayData>..ctor
	|
	|-RVA: 0x806C454 Offset: 0x806C454 VA: 0x806C454
	|-EqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>..ctor
	|
	|-RVA: 0x806D48C Offset: 0x806D48C VA: 0x806D48C
	|-EqualityComparer<UIInGameScene.ItemMarkOverlapEntry>..ctor
	|
	|-RVA: 0x806E428 Offset: 0x806E428 VA: 0x806E428
	|-EqualityComparer<UIModelAdminAbuse.PlayerStateBuff>..ctor
	|
	|-RVA: 0x806F3E0 Offset: 0x806F3E0 VA: 0x806F3E0
	|-EqualityComparer<UINIP26SYSStarBoardController.BoardSound>..ctor
	|
	|-RVA: 0x8070418 Offset: 0x8070418 VA: 0x8070418
	|-EqualityComparer<UIPanel.NativeDrawCallRange>..ctor
	|
	|-RVA: 0x8071540 Offset: 0x8071540 VA: 0x8071540
	|-EqualityComparer<UIUnBlockOtherHudScript.DepthEntry>..ctor
	|
	|-RVA: 0x80725F0 Offset: 0x80725F0 VA: 0x80725F0
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>..ctor
	|
	|-RVA: 0x80735D8 Offset: 0x80735D8 VA: 0x80735D8
	|-EqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>..ctor
	*/
}
