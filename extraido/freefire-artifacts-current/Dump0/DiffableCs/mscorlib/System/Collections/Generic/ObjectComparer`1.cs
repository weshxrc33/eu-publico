// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[Serializable]
internal class ObjectComparer<T> : Comparer<T> // TypeDefIndex: 41399
{

	// Methods

	// RVA: -1 Offset: -1 Slot: 6
	public override int Compare(T x, T y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8466808 Offset: 0x8466808 VA: 0x8466808
	|-ObjectComparer<ArraySegment<byte>>.Compare
	|
	|-RVA: 0x8466A68 Offset: 0x8466A68 VA: 0x8466A68
	|-ObjectComparer<IntervalTree.Entry<object>>.Compare
	|
	|-RVA: 0x8466CD0 Offset: 0x8466CD0 VA: 0x8466CD0
	|-ObjectComparer<KeyValuePair<Bounds, object>>.Compare
	|
	|-RVA: 0x8466F28 Offset: 0x8466F28 VA: 0x8466F28
	|-ObjectComparer<KeyValuePair<byte, uint>>.Compare
	|
	|-RVA: 0x8467178 Offset: 0x8467178 VA: 0x8467178
	|-ObjectComparer<KeyValuePair<HMGPJFPFGNN, object>>.Compare
	|
	|-RVA: 0x84673D0 Offset: 0x84673D0 VA: 0x84673D0
	|-ObjectComparer<KeyValuePair<int, bool>>.Compare
	|
	|-RVA: 0x8467620 Offset: 0x8467620 VA: 0x8467620
	|-ObjectComparer<KeyValuePair<int, short>>.Compare
	|
	|-RVA: 0x8467870 Offset: 0x8467870 VA: 0x8467870
	|-ObjectComparer<KeyValuePair<int, int>>.Compare
	|
	|-RVA: 0x8467AC0 Offset: 0x8467AC0 VA: 0x8467AC0
	|-ObjectComparer<KeyValuePair<int, object>>.Compare
	|
	|-RVA: 0x8467D20 Offset: 0x8467D20 VA: 0x8467D20
	|-ObjectComparer<KeyValuePair<int, uint>>.Compare
	|
	|-RVA: 0x8467F70 Offset: 0x8467F70 VA: 0x8467F70
	|-ObjectComparer<KeyValuePair<long, object>>.Compare
	|
	|-RVA: 0x84681D0 Offset: 0x84681D0 VA: 0x84681D0
	|-ObjectComparer<KeyValuePair<object, bool>>.Compare
	|
	|-RVA: 0x8468430 Offset: 0x8468430 VA: 0x8468430
	|-ObjectComparer<KeyValuePair<object, int>>.Compare
	|
	|-RVA: 0x8468690 Offset: 0x8468690 VA: 0x8468690
	|-ObjectComparer<KeyValuePair<object, long>>.Compare
	|
	|-RVA: 0x84688F0 Offset: 0x84688F0 VA: 0x84688F0
	|-ObjectComparer<KeyValuePair<object, object>>.Compare
	|
	|-RVA: 0x8468B50 Offset: 0x8468B50 VA: 0x8468B50
	|-ObjectComparer<KeyValuePair<ResourceID, object>>.Compare
	|
	|-RVA: 0x8468DB0 Offset: 0x8468DB0 VA: 0x8468DB0
	|-ObjectComparer<KeyValuePair<float, object>>.Compare
	|
	|-RVA: 0x8469010 Offset: 0x8469010 VA: 0x8469010
	|-ObjectComparer<KeyValuePair<uint, bool>>.Compare
	|
	|-RVA: 0x8469260 Offset: 0x8469260 VA: 0x8469260
	|-ObjectComparer<KeyValuePair<uint, int>>.Compare
	|
	|-RVA: 0x84694B0 Offset: 0x84694B0 VA: 0x84694B0
	|-ObjectComparer<KeyValuePair<uint, object>>.Compare
	|
	|-RVA: 0x8469710 Offset: 0x8469710 VA: 0x8469710
	|-ObjectComparer<KeyValuePair<uint, uint>>.Compare
	|
	|-RVA: 0x8469960 Offset: 0x8469960 VA: 0x8469960
	|-ObjectComparer<KeyValuePair<Vector3, float>>.Compare
	|
	|-RVA: 0x8469BE8 Offset: 0x8469BE8 VA: 0x8469BE8
	|-ObjectComparer<ValueTuple<bool>>.Compare
	|
	|-RVA: 0x8469E38 Offset: 0x8469E38 VA: 0x8469E38
	|-ObjectComparer<ValueTuple<object, object, float>>.Compare
	|
	|-RVA: 0x846A0A0 Offset: 0x846A0A0 VA: 0x846A0A0
	|-ObjectComparer<AnimatorClipInfo>.Compare
	|
	|-RVA: 0x846A2F0 Offset: 0x846A2F0 VA: 0x846A2F0
	|-ObjectComparer<AnimatorClipInfoEx>.Compare
	|
	|-RVA: 0x846A558 Offset: 0x846A558 VA: 0x846A558
	|-ObjectComparer<BoneWeight>.Compare
	|
	|-RVA: 0x846A7B0 Offset: 0x846A7B0 VA: 0x846A7B0
	|-ObjectComparer<bool>.Compare
	|
	|-RVA: 0x846AA00 Offset: 0x846AA00 VA: 0x846AA00
	|-ObjectComparer<Bounds>.Compare
	|
	|-RVA: 0x846AC68 Offset: 0x846AC68 VA: 0x846AC68
	|-ObjectComparer<byte>.Compare
	|
	|-RVA: 0x846AEB8 Offset: 0x846AEB8 VA: 0x846AEB8
	|-ObjectComparer<char>.Compare
	|
	|-RVA: 0x846B108 Offset: 0x846B108 VA: 0x846B108
	|-ObjectComparer<Color>.Compare
	|
	|-RVA: 0x846B390 Offset: 0x846B390 VA: 0x846B390
	|-ObjectComparer<Color32>.Compare
	|
	|-RVA: 0x846B5E0 Offset: 0x846B5E0 VA: 0x846B5E0
	|-ObjectComparer<CombineInstance>.Compare
	|
	|-RVA: 0x846B868 Offset: 0x846B868 VA: 0x846B868
	|-ObjectComparer<ConstraintSource>.Compare
	|
	|-RVA: 0x846BAC8 Offset: 0x846BAC8 VA: 0x846BAC8
	|-ObjectComparer<DateTime>.Compare
	|
	|-RVA: 0x846BD18 Offset: 0x846BD18 VA: 0x846BD18
	|-ObjectComparer<double>.Compare
	|
	|-RVA: 0x846BF68 Offset: 0x846BF68 VA: 0x846BF68
	|-ObjectComparer<EntityInfo>.Compare
	|
	|-RVA: 0x846C1D0 Offset: 0x846C1D0 VA: 0x846C1D0
	|-ObjectComparer<FCoroutine>.Compare
	|
	|-RVA: 0x846C430 Offset: 0x846C430 VA: 0x846C430
	|-ObjectComparer<Frame>.Compare
	|
	|-RVA: 0x846C688 Offset: 0x846C688 VA: 0x846C688
	|-ObjectComparer<HMGPJFPFGNN>.Compare
	|
	|-RVA: 0x846C8F0 Offset: 0x846C8F0 VA: 0x846C8F0
	|-ObjectComparer<short>.Compare
	|
	|-RVA: 0x846CB40 Offset: 0x846CB40 VA: 0x846CB40
	|-ObjectComparer<int>.Compare
	|
	|-RVA: 0x846CD90 Offset: 0x846CD90 VA: 0x846CD90
	|-ObjectComparer<Int32Enum>.Compare
	|
	|-RVA: 0x846CFE0 Offset: 0x846CFE0 VA: 0x846CFE0
	|-ObjectComparer<long>.Compare
	|
	|-RVA: 0x846D230 Offset: 0x846D230 VA: 0x846D230
	|-ObjectComparer<IntPtr>.Compare
	|
	|-RVA: 0x846D480 Offset: 0x846D480 VA: 0x846D480
	|-ObjectComparer<IntervalNode>.Compare
	|
	|-RVA: 0x846D6E0 Offset: 0x846D6E0 VA: 0x846D6E0
	|-ObjectComparer<IntervalTreeNode>.Compare
	|
	|-RVA: 0x846D948 Offset: 0x846D948 VA: 0x846D948
	|-ObjectComparer<Matrix4x4>.Compare
	|
	|-RVA: 0x846DBB0 Offset: 0x846DBB0 VA: 0x846DBB0
	|-ObjectComparer<object>.Compare
	|
	|-RVA: 0x846DDA0 Offset: 0x846DDA0 VA: 0x846DDA0
	|-ObjectComparer<Playable>.Compare
	|
	|-RVA: 0x846E000 Offset: 0x846E000 VA: 0x846E000
	|-ObjectComparer<PlayableBinding>.Compare
	|
	|-RVA: 0x846E258 Offset: 0x846E258 VA: 0x846E258
	|-ObjectComparer<PropertyMetadata>.Compare
	|
	|-RVA: 0x846E4C0 Offset: 0x846E4C0 VA: 0x846E4C0
	|-ObjectComparer<PropertyMetadata>.Compare
	|
	|-RVA: 0x846E728 Offset: 0x846E728 VA: 0x846E728
	|-ObjectComparer<Quaternion>.Compare
	|
	|-RVA: 0x846E9B0 Offset: 0x846E9B0 VA: 0x846E9B0
	|-ObjectComparer<RaycastHit>.Compare
	|
	|-RVA: 0x846EC18 Offset: 0x846EC18 VA: 0x846EC18
	|-ObjectComparer<RaycastHit2D>.Compare
	|
	|-RVA: 0x846EE80 Offset: 0x846EE80 VA: 0x846EE80
	|-ObjectComparer<Rect>.Compare
	|
	|-RVA: 0x846F108 Offset: 0x846F108 VA: 0x846F108
	|-ObjectComparer<ResourceID>.Compare
	|
	|-RVA: 0x846F358 Offset: 0x846F358 VA: 0x846F358
	|-ObjectComparer<sbyte>.Compare
	|
	|-RVA: 0x846F5A8 Offset: 0x846F5A8 VA: 0x846F5A8
	|-ObjectComparer<Scene>.Compare
	|
	|-RVA: 0x846F7F8 Offset: 0x846F7F8 VA: 0x846F7F8
	|-ObjectComparer<float>.Compare
	|
	|-RVA: 0x846FA48 Offset: 0x846FA48 VA: 0x846FA48
	|-ObjectComparer<SphericalHarmonicsL2>.Compare
	|
	|-RVA: 0x846FCD0 Offset: 0x846FCD0 VA: 0x846FCD0
	|-ObjectComparer<SubMeshDescriptor>.Compare
	|
	|-RVA: 0x846FF38 Offset: 0x846FF38 VA: 0x846FF38
	|-ObjectComparer<SubmeshInstruction>.Compare
	|
	|-RVA: 0x84701A0 Offset: 0x84701A0 VA: 0x84701A0
	|-ObjectComparer<UGCBytecodeInstruction>.Compare
	|
	|-RVA: 0x8470408 Offset: 0x8470408 VA: 0x8470408
	|-ObjectComparer<UIVertex>.Compare
	|
	|-RVA: 0x8470690 Offset: 0x8470690 VA: 0x8470690
	|-ObjectComparer<UInt128>.Compare
	|
	|-RVA: 0x84708F0 Offset: 0x84708F0 VA: 0x84708F0
	|-ObjectComparer<ushort>.Compare
	|
	|-RVA: 0x8470B40 Offset: 0x8470B40 VA: 0x8470B40
	|-ObjectComparer<uint>.Compare
	|
	|-RVA: 0x8470D90 Offset: 0x8470D90 VA: 0x8470D90
	|-ObjectComparer<UInt32Enum>.Compare
	|
	|-RVA: 0x8470FE0 Offset: 0x8470FE0 VA: 0x8470FE0
	|-ObjectComparer<ulong>.Compare
	|
	|-RVA: 0x8471230 Offset: 0x8471230 VA: 0x8471230
	|-ObjectComparer<Vector2>.Compare
	|
	|-RVA: 0x8471490 Offset: 0x8471490 VA: 0x8471490
	|-ObjectComparer<Vector2Int>.Compare
	|
	|-RVA: 0x84716E0 Offset: 0x84716E0 VA: 0x84716E0
	|-ObjectComparer<Vector3>.Compare
	|
	|-RVA: 0x8471958 Offset: 0x8471958 VA: 0x8471958
	|-ObjectComparer<Vector4>.Compare
	|
	|-RVA: 0x8471BE0 Offset: 0x8471BE0 VA: 0x8471BE0
	|-ObjectComparer<VertexAttributeDescriptor>.Compare
	|
	|-RVA: 0x8471E40 Offset: 0x8471E40 VA: 0x8471E40
	|-ObjectComparer<__Il2CppFullySharedGenericType>.Compare
	|
	|-RVA: 0x8472220 Offset: 0x8472220 VA: 0x8472220
	|-ObjectComparer<AFDNBPBJHOH.GEIKFMLBKKG>.Compare
	|
	|-RVA: 0x8472480 Offset: 0x8472480 VA: 0x8472480
	|-ObjectComparer<AdminAbuseChatHistoryFeed.RenderedRow>.Compare
	|
	|-RVA: 0x84726E8 Offset: 0x84726E8 VA: 0x84726E8
	|-ObjectComparer<AdminAbuseChatHistoryFeed.StableKey>.Compare
	|
	|-RVA: 0x8472948 Offset: 0x8472948 VA: 0x8472948
	|-ObjectComparer<AnimationOutputWeightProcessor.WeightInfo>.Compare
	|
	|-RVA: 0x8472BB0 Offset: 0x8472BB0 VA: 0x8472BB0
	|-ObjectComparer<BeforeRenderHelper.OrderBlock>.Compare
	|
	|-RVA: 0x8472E10 Offset: 0x8472E10 VA: 0x8472E10
	|-ObjectComparer<EIMAALJNGEE.OGFAFDHKNNM>.Compare
	|
	|-RVA: 0x8473070 Offset: 0x8473070 VA: 0x8473070
	|-ObjectComparer<GrassSystem.GrassBufferInfo>.Compare
	|
	|-RVA: 0x84732C0 Offset: 0x84732C0 VA: 0x84732C0
	|-ObjectComparer<LightmapStorage.RendererInfo>.Compare
	|
	|-RVA: 0x8473518 Offset: 0x8473518 VA: 0x8473518
	|-ObjectComparer<ParticleSystem.Particle>.Compare
	|
	|-RVA: 0x84737B0 Offset: 0x84737B0 VA: 0x84737B0
	|-ObjectComparer<Player.MHCOMBHKKMK>.Compare
	|
	|-RVA: 0x8473A18 Offset: 0x8473A18 VA: 0x8473A18
	|-ObjectComparer<PlayerAudioComponent.LACMABJNPLK>.Compare
	|
	|-RVA: 0x8473C68 Offset: 0x8473C68 VA: 0x8473C68
	|-ObjectComparer<RegexCharClass.SingleRange>.Compare
	|
	|-RVA: 0x8473EB8 Offset: 0x8473EB8 VA: 0x8473EB8
	|-ObjectComparer<TimeNotificationBehaviour.NotificationEntry>.Compare
	|
	|-RVA: 0x8474120 Offset: 0x8474120 VA: 0x8474120
	|-ObjectComparer<UGCAssetProviderStore.IndexFileCandidate>.Compare
	|
	|-RVA: 0x8474388 Offset: 0x8474388 VA: 0x8474388
	|-ObjectComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Compare
	|
	|-RVA: 0x84745E8 Offset: 0x84745E8 VA: 0x84745E8
	|-ObjectComparer<UIInGameScene.ItemMarkOverlapEntry>.Compare
	|
	|-RVA: 0x8474840 Offset: 0x8474840 VA: 0x8474840
	|-ObjectComparer<UIModelAdminAbuse.PlayerStateBuff>.Compare
	|
	|-RVA: 0x8474A90 Offset: 0x8474A90 VA: 0x8474A90
	|-ObjectComparer<UIPanel.NativeDrawCallRange>.Compare
	|
	|-RVA: 0x8474CE8 Offset: 0x8474CE8 VA: 0x8474CE8
	|-ObjectComparer<UnitySynchronizationContext.WorkRequest>.Compare
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8466910 Offset: 0x8466910 VA: 0x8466910
	|-ObjectComparer<ArraySegment<byte>>.Equals
	|
	|-RVA: 0x8466B78 Offset: 0x8466B78 VA: 0x8466B78
	|-ObjectComparer<IntervalTree.Entry<object>>.Equals
	|
	|-RVA: 0x8466DD0 Offset: 0x8466DD0 VA: 0x8466DD0
	|-ObjectComparer<KeyValuePair<Bounds, object>>.Equals
	|
	|-RVA: 0x8467020 Offset: 0x8467020 VA: 0x8467020
	|-ObjectComparer<KeyValuePair<byte, uint>>.Equals
	|
	|-RVA: 0x8467278 Offset: 0x8467278 VA: 0x8467278
	|-ObjectComparer<KeyValuePair<HMGPJFPFGNN, object>>.Equals
	|
	|-RVA: 0x84674C8 Offset: 0x84674C8 VA: 0x84674C8
	|-ObjectComparer<KeyValuePair<int, bool>>.Equals
	|
	|-RVA: 0x8467718 Offset: 0x8467718 VA: 0x8467718
	|-ObjectComparer<KeyValuePair<int, short>>.Equals
	|
	|-RVA: 0x8467968 Offset: 0x8467968 VA: 0x8467968
	|-ObjectComparer<KeyValuePair<int, int>>.Equals
	|
	|-RVA: 0x8467BC8 Offset: 0x8467BC8 VA: 0x8467BC8
	|-ObjectComparer<KeyValuePair<int, object>>.Equals
	|
	|-RVA: 0x8467E18 Offset: 0x8467E18 VA: 0x8467E18
	|-ObjectComparer<KeyValuePair<int, uint>>.Equals
	|
	|-RVA: 0x8468078 Offset: 0x8468078 VA: 0x8468078
	|-ObjectComparer<KeyValuePair<long, object>>.Equals
	|
	|-RVA: 0x84682D8 Offset: 0x84682D8 VA: 0x84682D8
	|-ObjectComparer<KeyValuePair<object, bool>>.Equals
	|
	|-RVA: 0x8468538 Offset: 0x8468538 VA: 0x8468538
	|-ObjectComparer<KeyValuePair<object, int>>.Equals
	|
	|-RVA: 0x8468798 Offset: 0x8468798 VA: 0x8468798
	|-ObjectComparer<KeyValuePair<object, long>>.Equals
	|
	|-RVA: 0x84689F8 Offset: 0x84689F8 VA: 0x84689F8
	|-ObjectComparer<KeyValuePair<object, object>>.Equals
	|
	|-RVA: 0x8468C58 Offset: 0x8468C58 VA: 0x8468C58
	|-ObjectComparer<KeyValuePair<ResourceID, object>>.Equals
	|
	|-RVA: 0x8468EB8 Offset: 0x8468EB8 VA: 0x8468EB8
	|-ObjectComparer<KeyValuePair<float, object>>.Equals
	|
	|-RVA: 0x8469108 Offset: 0x8469108 VA: 0x8469108
	|-ObjectComparer<KeyValuePair<uint, bool>>.Equals
	|
	|-RVA: 0x8469358 Offset: 0x8469358 VA: 0x8469358
	|-ObjectComparer<KeyValuePair<uint, int>>.Equals
	|
	|-RVA: 0x84695B8 Offset: 0x84695B8 VA: 0x84695B8
	|-ObjectComparer<KeyValuePair<uint, object>>.Equals
	|
	|-RVA: 0x8469808 Offset: 0x8469808 VA: 0x8469808
	|-ObjectComparer<KeyValuePair<uint, uint>>.Equals
	|
	|-RVA: 0x8469A90 Offset: 0x8469A90 VA: 0x8469A90
	|-ObjectComparer<KeyValuePair<Vector3, float>>.Equals
	|
	|-RVA: 0x8469CE0 Offset: 0x8469CE0 VA: 0x8469CE0
	|-ObjectComparer<ValueTuple<bool>>.Equals
	|
	|-RVA: 0x8469F48 Offset: 0x8469F48 VA: 0x8469F48
	|-ObjectComparer<ValueTuple<object, object, float>>.Equals
	|
	|-RVA: 0x846A198 Offset: 0x846A198 VA: 0x846A198
	|-ObjectComparer<AnimatorClipInfo>.Equals
	|
	|-RVA: 0x846A400 Offset: 0x846A400 VA: 0x846A400
	|-ObjectComparer<AnimatorClipInfoEx>.Equals
	|
	|-RVA: 0x846A658 Offset: 0x846A658 VA: 0x846A658
	|-ObjectComparer<BoneWeight>.Equals
	|
	|-RVA: 0x846A8A8 Offset: 0x846A8A8 VA: 0x846A8A8
	|-ObjectComparer<bool>.Equals
	|
	|-RVA: 0x846AB10 Offset: 0x846AB10 VA: 0x846AB10
	|-ObjectComparer<Bounds>.Equals
	|
	|-RVA: 0x846AD60 Offset: 0x846AD60 VA: 0x846AD60
	|-ObjectComparer<byte>.Equals
	|
	|-RVA: 0x846AFB0 Offset: 0x846AFB0 VA: 0x846AFB0
	|-ObjectComparer<char>.Equals
	|
	|-RVA: 0x846B238 Offset: 0x846B238 VA: 0x846B238
	|-ObjectComparer<Color>.Equals
	|
	|-RVA: 0x846B488 Offset: 0x846B488 VA: 0x846B488
	|-ObjectComparer<Color32>.Equals
	|
	|-RVA: 0x846B710 Offset: 0x846B710 VA: 0x846B710
	|-ObjectComparer<CombineInstance>.Equals
	|
	|-RVA: 0x846B970 Offset: 0x846B970 VA: 0x846B970
	|-ObjectComparer<ConstraintSource>.Equals
	|
	|-RVA: 0x846BBC0 Offset: 0x846BBC0 VA: 0x846BBC0
	|-ObjectComparer<DateTime>.Equals
	|
	|-RVA: 0x846BE10 Offset: 0x846BE10 VA: 0x846BE10
	|-ObjectComparer<double>.Equals
	|
	|-RVA: 0x846C078 Offset: 0x846C078 VA: 0x846C078
	|-ObjectComparer<EntityInfo>.Equals
	|
	|-RVA: 0x846C2D8 Offset: 0x846C2D8 VA: 0x846C2D8
	|-ObjectComparer<FCoroutine>.Equals
	|
	|-RVA: 0x846C530 Offset: 0x846C530 VA: 0x846C530
	|-ObjectComparer<Frame>.Equals
	|
	|-RVA: 0x846C798 Offset: 0x846C798 VA: 0x846C798
	|-ObjectComparer<HMGPJFPFGNN>.Equals
	|
	|-RVA: 0x846C9E8 Offset: 0x846C9E8 VA: 0x846C9E8
	|-ObjectComparer<short>.Equals
	|
	|-RVA: 0x846CC38 Offset: 0x846CC38 VA: 0x846CC38
	|-ObjectComparer<int>.Equals
	|
	|-RVA: 0x846CE88 Offset: 0x846CE88 VA: 0x846CE88
	|-ObjectComparer<Int32Enum>.Equals
	|
	|-RVA: 0x846D0D8 Offset: 0x846D0D8 VA: 0x846D0D8
	|-ObjectComparer<long>.Equals
	|
	|-RVA: 0x846D328 Offset: 0x846D328 VA: 0x846D328
	|-ObjectComparer<IntPtr>.Equals
	|
	|-RVA: 0x846D588 Offset: 0x846D588 VA: 0x846D588
	|-ObjectComparer<IntervalNode>.Equals
	|
	|-RVA: 0x846D7F0 Offset: 0x846D7F0 VA: 0x846D7F0
	|-ObjectComparer<IntervalTreeNode>.Equals
	|
	|-RVA: 0x846DA58 Offset: 0x846DA58 VA: 0x846DA58
	|-ObjectComparer<Matrix4x4>.Equals
	|
	|-RVA: 0x846DC48 Offset: 0x846DC48 VA: 0x846DC48
	|-ObjectComparer<object>.Equals
	|
	|-RVA: 0x846DEA8 Offset: 0x846DEA8 VA: 0x846DEA8
	|-ObjectComparer<Playable>.Equals
	|
	|-RVA: 0x846E100 Offset: 0x846E100 VA: 0x846E100
	|-ObjectComparer<PlayableBinding>.Equals
	|
	|-RVA: 0x846E368 Offset: 0x846E368 VA: 0x846E368
	|-ObjectComparer<PropertyMetadata>.Equals
	|
	|-RVA: 0x846E5D0 Offset: 0x846E5D0 VA: 0x846E5D0
	|-ObjectComparer<PropertyMetadata>.Equals
	|
	|-RVA: 0x846E858 Offset: 0x846E858 VA: 0x846E858
	|-ObjectComparer<Quaternion>.Equals
	|
	|-RVA: 0x846EAC0 Offset: 0x846EAC0 VA: 0x846EAC0
	|-ObjectComparer<RaycastHit>.Equals
	|
	|-RVA: 0x846ED28 Offset: 0x846ED28 VA: 0x846ED28
	|-ObjectComparer<RaycastHit2D>.Equals
	|
	|-RVA: 0x846EFB0 Offset: 0x846EFB0 VA: 0x846EFB0
	|-ObjectComparer<Rect>.Equals
	|
	|-RVA: 0x846F200 Offset: 0x846F200 VA: 0x846F200
	|-ObjectComparer<ResourceID>.Equals
	|
	|-RVA: 0x846F450 Offset: 0x846F450 VA: 0x846F450
	|-ObjectComparer<sbyte>.Equals
	|
	|-RVA: 0x846F6A0 Offset: 0x846F6A0 VA: 0x846F6A0
	|-ObjectComparer<Scene>.Equals
	|
	|-RVA: 0x846F8F0 Offset: 0x846F8F0 VA: 0x846F8F0
	|-ObjectComparer<float>.Equals
	|
	|-RVA: 0x846FB78 Offset: 0x846FB78 VA: 0x846FB78
	|-ObjectComparer<SphericalHarmonicsL2>.Equals
	|
	|-RVA: 0x846FDE0 Offset: 0x846FDE0 VA: 0x846FDE0
	|-ObjectComparer<SubMeshDescriptor>.Equals
	|
	|-RVA: 0x8470048 Offset: 0x8470048 VA: 0x8470048
	|-ObjectComparer<SubmeshInstruction>.Equals
	|
	|-RVA: 0x84702B0 Offset: 0x84702B0 VA: 0x84702B0
	|-ObjectComparer<UGCBytecodeInstruction>.Equals
	|
	|-RVA: 0x8470538 Offset: 0x8470538 VA: 0x8470538
	|-ObjectComparer<UIVertex>.Equals
	|
	|-RVA: 0x8470798 Offset: 0x8470798 VA: 0x8470798
	|-ObjectComparer<UInt128>.Equals
	|
	|-RVA: 0x84709E8 Offset: 0x84709E8 VA: 0x84709E8
	|-ObjectComparer<ushort>.Equals
	|
	|-RVA: 0x8470C38 Offset: 0x8470C38 VA: 0x8470C38
	|-ObjectComparer<uint>.Equals
	|
	|-RVA: 0x8470E88 Offset: 0x8470E88 VA: 0x8470E88
	|-ObjectComparer<UInt32Enum>.Equals
	|
	|-RVA: 0x84710D8 Offset: 0x84710D8 VA: 0x84710D8
	|-ObjectComparer<ulong>.Equals
	|
	|-RVA: 0x8471338 Offset: 0x8471338 VA: 0x8471338
	|-ObjectComparer<Vector2>.Equals
	|
	|-RVA: 0x8471588 Offset: 0x8471588 VA: 0x8471588
	|-ObjectComparer<Vector2Int>.Equals
	|
	|-RVA: 0x8471800 Offset: 0x8471800 VA: 0x8471800
	|-ObjectComparer<Vector3>.Equals
	|
	|-RVA: 0x8471A88 Offset: 0x8471A88 VA: 0x8471A88
	|-ObjectComparer<Vector4>.Equals
	|
	|-RVA: 0x8471CE8 Offset: 0x8471CE8 VA: 0x8471CE8
	|-ObjectComparer<VertexAttributeDescriptor>.Equals
	|
	|-RVA: 0x847208C Offset: 0x847208C VA: 0x847208C
	|-ObjectComparer<__Il2CppFullySharedGenericType>.Equals
	|
	|-RVA: 0x8472328 Offset: 0x8472328 VA: 0x8472328
	|-ObjectComparer<AFDNBPBJHOH.GEIKFMLBKKG>.Equals
	|
	|-RVA: 0x8472590 Offset: 0x8472590 VA: 0x8472590
	|-ObjectComparer<AdminAbuseChatHistoryFeed.RenderedRow>.Equals
	|
	|-RVA: 0x84727F0 Offset: 0x84727F0 VA: 0x84727F0
	|-ObjectComparer<AdminAbuseChatHistoryFeed.StableKey>.Equals
	|
	|-RVA: 0x8472A58 Offset: 0x8472A58 VA: 0x8472A58
	|-ObjectComparer<AnimationOutputWeightProcessor.WeightInfo>.Equals
	|
	|-RVA: 0x8472CB8 Offset: 0x8472CB8 VA: 0x8472CB8
	|-ObjectComparer<BeforeRenderHelper.OrderBlock>.Equals
	|
	|-RVA: 0x8472F18 Offset: 0x8472F18 VA: 0x8472F18
	|-ObjectComparer<EIMAALJNGEE.OGFAFDHKNNM>.Equals
	|
	|-RVA: 0x8473168 Offset: 0x8473168 VA: 0x8473168
	|-ObjectComparer<GrassSystem.GrassBufferInfo>.Equals
	|
	|-RVA: 0x84733C0 Offset: 0x84733C0 VA: 0x84733C0
	|-ObjectComparer<LightmapStorage.RendererInfo>.Equals
	|
	|-RVA: 0x8473658 Offset: 0x8473658 VA: 0x8473658
	|-ObjectComparer<ParticleSystem.Particle>.Equals
	|
	|-RVA: 0x84738C0 Offset: 0x84738C0 VA: 0x84738C0
	|-ObjectComparer<Player.MHCOMBHKKMK>.Equals
	|
	|-RVA: 0x8473B10 Offset: 0x8473B10 VA: 0x8473B10
	|-ObjectComparer<PlayerAudioComponent.LACMABJNPLK>.Equals
	|
	|-RVA: 0x8473D60 Offset: 0x8473D60 VA: 0x8473D60
	|-ObjectComparer<RegexCharClass.SingleRange>.Equals
	|
	|-RVA: 0x8473FC8 Offset: 0x8473FC8 VA: 0x8473FC8
	|-ObjectComparer<TimeNotificationBehaviour.NotificationEntry>.Equals
	|
	|-RVA: 0x8474230 Offset: 0x8474230 VA: 0x8474230
	|-ObjectComparer<UGCAssetProviderStore.IndexFileCandidate>.Equals
	|
	|-RVA: 0x8474490 Offset: 0x8474490 VA: 0x8474490
	|-ObjectComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Equals
	|
	|-RVA: 0x84746E8 Offset: 0x84746E8 VA: 0x84746E8
	|-ObjectComparer<UIInGameScene.ItemMarkOverlapEntry>.Equals
	|
	|-RVA: 0x8474938 Offset: 0x8474938 VA: 0x8474938
	|-ObjectComparer<UIModelAdminAbuse.PlayerStateBuff>.Equals
	|
	|-RVA: 0x8474B90 Offset: 0x8474B90 VA: 0x8474B90
	|-ObjectComparer<UIPanel.NativeDrawCallRange>.Equals
	|
	|-RVA: 0x8474DF8 Offset: 0x8474DF8 VA: 0x8474DF8
	|-ObjectComparer<UnitySynchronizationContext.WorkRequest>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84669B8 Offset: 0x84669B8 VA: 0x84669B8
	|-ObjectComparer<ArraySegment<byte>>.GetHashCode
	|
	|-RVA: 0x8466C20 Offset: 0x8466C20 VA: 0x8466C20
	|-ObjectComparer<IntervalTree.Entry<object>>.GetHashCode
	|
	|-RVA: 0x8466E78 Offset: 0x8466E78 VA: 0x8466E78
	|-ObjectComparer<KeyValuePair<Bounds, object>>.GetHashCode
	|
	|-RVA: 0x84670C8 Offset: 0x84670C8 VA: 0x84670C8
	|-ObjectComparer<KeyValuePair<byte, uint>>.GetHashCode
	|
	|-RVA: 0x8467320 Offset: 0x8467320 VA: 0x8467320
	|-ObjectComparer<KeyValuePair<HMGPJFPFGNN, object>>.GetHashCode
	|
	|-RVA: 0x8467570 Offset: 0x8467570 VA: 0x8467570
	|-ObjectComparer<KeyValuePair<int, bool>>.GetHashCode
	|
	|-RVA: 0x84677C0 Offset: 0x84677C0 VA: 0x84677C0
	|-ObjectComparer<KeyValuePair<int, short>>.GetHashCode
	|
	|-RVA: 0x8467A10 Offset: 0x8467A10 VA: 0x8467A10
	|-ObjectComparer<KeyValuePair<int, int>>.GetHashCode
	|
	|-RVA: 0x8467C70 Offset: 0x8467C70 VA: 0x8467C70
	|-ObjectComparer<KeyValuePair<int, object>>.GetHashCode
	|
	|-RVA: 0x8467EC0 Offset: 0x8467EC0 VA: 0x8467EC0
	|-ObjectComparer<KeyValuePair<int, uint>>.GetHashCode
	|
	|-RVA: 0x8468120 Offset: 0x8468120 VA: 0x8468120
	|-ObjectComparer<KeyValuePair<long, object>>.GetHashCode
	|
	|-RVA: 0x8468380 Offset: 0x8468380 VA: 0x8468380
	|-ObjectComparer<KeyValuePair<object, bool>>.GetHashCode
	|
	|-RVA: 0x84685E0 Offset: 0x84685E0 VA: 0x84685E0
	|-ObjectComparer<KeyValuePair<object, int>>.GetHashCode
	|
	|-RVA: 0x8468840 Offset: 0x8468840 VA: 0x8468840
	|-ObjectComparer<KeyValuePair<object, long>>.GetHashCode
	|
	|-RVA: 0x8468AA0 Offset: 0x8468AA0 VA: 0x8468AA0
	|-ObjectComparer<KeyValuePair<object, object>>.GetHashCode
	|
	|-RVA: 0x8468D00 Offset: 0x8468D00 VA: 0x8468D00
	|-ObjectComparer<KeyValuePair<ResourceID, object>>.GetHashCode
	|
	|-RVA: 0x8468F60 Offset: 0x8468F60 VA: 0x8468F60
	|-ObjectComparer<KeyValuePair<float, object>>.GetHashCode
	|
	|-RVA: 0x84691B0 Offset: 0x84691B0 VA: 0x84691B0
	|-ObjectComparer<KeyValuePair<uint, bool>>.GetHashCode
	|
	|-RVA: 0x8469400 Offset: 0x8469400 VA: 0x8469400
	|-ObjectComparer<KeyValuePair<uint, int>>.GetHashCode
	|
	|-RVA: 0x8469660 Offset: 0x8469660 VA: 0x8469660
	|-ObjectComparer<KeyValuePair<uint, object>>.GetHashCode
	|
	|-RVA: 0x84698B0 Offset: 0x84698B0 VA: 0x84698B0
	|-ObjectComparer<KeyValuePair<uint, uint>>.GetHashCode
	|
	|-RVA: 0x8469B38 Offset: 0x8469B38 VA: 0x8469B38
	|-ObjectComparer<KeyValuePair<Vector3, float>>.GetHashCode
	|
	|-RVA: 0x8469D88 Offset: 0x8469D88 VA: 0x8469D88
	|-ObjectComparer<ValueTuple<bool>>.GetHashCode
	|
	|-RVA: 0x8469FF0 Offset: 0x8469FF0 VA: 0x8469FF0
	|-ObjectComparer<ValueTuple<object, object, float>>.GetHashCode
	|
	|-RVA: 0x846A240 Offset: 0x846A240 VA: 0x846A240
	|-ObjectComparer<AnimatorClipInfo>.GetHashCode
	|
	|-RVA: 0x846A4A8 Offset: 0x846A4A8 VA: 0x846A4A8
	|-ObjectComparer<AnimatorClipInfoEx>.GetHashCode
	|
	|-RVA: 0x846A700 Offset: 0x846A700 VA: 0x846A700
	|-ObjectComparer<BoneWeight>.GetHashCode
	|
	|-RVA: 0x846A950 Offset: 0x846A950 VA: 0x846A950
	|-ObjectComparer<bool>.GetHashCode
	|
	|-RVA: 0x846ABB8 Offset: 0x846ABB8 VA: 0x846ABB8
	|-ObjectComparer<Bounds>.GetHashCode
	|
	|-RVA: 0x846AE08 Offset: 0x846AE08 VA: 0x846AE08
	|-ObjectComparer<byte>.GetHashCode
	|
	|-RVA: 0x846B058 Offset: 0x846B058 VA: 0x846B058
	|-ObjectComparer<char>.GetHashCode
	|
	|-RVA: 0x846B2E0 Offset: 0x846B2E0 VA: 0x846B2E0
	|-ObjectComparer<Color>.GetHashCode
	|
	|-RVA: 0x846B530 Offset: 0x846B530 VA: 0x846B530
	|-ObjectComparer<Color32>.GetHashCode
	|
	|-RVA: 0x846B7B8 Offset: 0x846B7B8 VA: 0x846B7B8
	|-ObjectComparer<CombineInstance>.GetHashCode
	|
	|-RVA: 0x846BA18 Offset: 0x846BA18 VA: 0x846BA18
	|-ObjectComparer<ConstraintSource>.GetHashCode
	|
	|-RVA: 0x846BC68 Offset: 0x846BC68 VA: 0x846BC68
	|-ObjectComparer<DateTime>.GetHashCode
	|
	|-RVA: 0x846BEB8 Offset: 0x846BEB8 VA: 0x846BEB8
	|-ObjectComparer<double>.GetHashCode
	|
	|-RVA: 0x846C120 Offset: 0x846C120 VA: 0x846C120
	|-ObjectComparer<EntityInfo>.GetHashCode
	|
	|-RVA: 0x846C380 Offset: 0x846C380 VA: 0x846C380
	|-ObjectComparer<FCoroutine>.GetHashCode
	|
	|-RVA: 0x846C5D8 Offset: 0x846C5D8 VA: 0x846C5D8
	|-ObjectComparer<Frame>.GetHashCode
	|
	|-RVA: 0x846C840 Offset: 0x846C840 VA: 0x846C840
	|-ObjectComparer<HMGPJFPFGNN>.GetHashCode
	|
	|-RVA: 0x846CA90 Offset: 0x846CA90 VA: 0x846CA90
	|-ObjectComparer<short>.GetHashCode
	|
	|-RVA: 0x846CCE0 Offset: 0x846CCE0 VA: 0x846CCE0
	|-ObjectComparer<int>.GetHashCode
	|
	|-RVA: 0x846CF30 Offset: 0x846CF30 VA: 0x846CF30
	|-ObjectComparer<Int32Enum>.GetHashCode
	|
	|-RVA: 0x846D180 Offset: 0x846D180 VA: 0x846D180
	|-ObjectComparer<long>.GetHashCode
	|
	|-RVA: 0x846D3D0 Offset: 0x846D3D0 VA: 0x846D3D0
	|-ObjectComparer<IntPtr>.GetHashCode
	|
	|-RVA: 0x846D630 Offset: 0x846D630 VA: 0x846D630
	|-ObjectComparer<IntervalNode>.GetHashCode
	|
	|-RVA: 0x846D898 Offset: 0x846D898 VA: 0x846D898
	|-ObjectComparer<IntervalTreeNode>.GetHashCode
	|
	|-RVA: 0x846DB00 Offset: 0x846DB00 VA: 0x846DB00
	|-ObjectComparer<Matrix4x4>.GetHashCode
	|
	|-RVA: 0x846DCF0 Offset: 0x846DCF0 VA: 0x846DCF0
	|-ObjectComparer<object>.GetHashCode
	|
	|-RVA: 0x846DF50 Offset: 0x846DF50 VA: 0x846DF50
	|-ObjectComparer<Playable>.GetHashCode
	|
	|-RVA: 0x846E1A8 Offset: 0x846E1A8 VA: 0x846E1A8
	|-ObjectComparer<PlayableBinding>.GetHashCode
	|
	|-RVA: 0x846E410 Offset: 0x846E410 VA: 0x846E410
	|-ObjectComparer<PropertyMetadata>.GetHashCode
	|
	|-RVA: 0x846E678 Offset: 0x846E678 VA: 0x846E678
	|-ObjectComparer<PropertyMetadata>.GetHashCode
	|
	|-RVA: 0x846E900 Offset: 0x846E900 VA: 0x846E900
	|-ObjectComparer<Quaternion>.GetHashCode
	|
	|-RVA: 0x846EB68 Offset: 0x846EB68 VA: 0x846EB68
	|-ObjectComparer<RaycastHit>.GetHashCode
	|
	|-RVA: 0x846EDD0 Offset: 0x846EDD0 VA: 0x846EDD0
	|-ObjectComparer<RaycastHit2D>.GetHashCode
	|
	|-RVA: 0x846F058 Offset: 0x846F058 VA: 0x846F058
	|-ObjectComparer<Rect>.GetHashCode
	|
	|-RVA: 0x846F2A8 Offset: 0x846F2A8 VA: 0x846F2A8
	|-ObjectComparer<ResourceID>.GetHashCode
	|
	|-RVA: 0x846F4F8 Offset: 0x846F4F8 VA: 0x846F4F8
	|-ObjectComparer<sbyte>.GetHashCode
	|
	|-RVA: 0x846F748 Offset: 0x846F748 VA: 0x846F748
	|-ObjectComparer<Scene>.GetHashCode
	|
	|-RVA: 0x846F998 Offset: 0x846F998 VA: 0x846F998
	|-ObjectComparer<float>.GetHashCode
	|
	|-RVA: 0x846FC20 Offset: 0x846FC20 VA: 0x846FC20
	|-ObjectComparer<SphericalHarmonicsL2>.GetHashCode
	|
	|-RVA: 0x846FE88 Offset: 0x846FE88 VA: 0x846FE88
	|-ObjectComparer<SubMeshDescriptor>.GetHashCode
	|
	|-RVA: 0x84700F0 Offset: 0x84700F0 VA: 0x84700F0
	|-ObjectComparer<SubmeshInstruction>.GetHashCode
	|
	|-RVA: 0x8470358 Offset: 0x8470358 VA: 0x8470358
	|-ObjectComparer<UGCBytecodeInstruction>.GetHashCode
	|
	|-RVA: 0x84705E0 Offset: 0x84705E0 VA: 0x84705E0
	|-ObjectComparer<UIVertex>.GetHashCode
	|
	|-RVA: 0x8470840 Offset: 0x8470840 VA: 0x8470840
	|-ObjectComparer<UInt128>.GetHashCode
	|
	|-RVA: 0x8470A90 Offset: 0x8470A90 VA: 0x8470A90
	|-ObjectComparer<ushort>.GetHashCode
	|
	|-RVA: 0x8470CE0 Offset: 0x8470CE0 VA: 0x8470CE0
	|-ObjectComparer<uint>.GetHashCode
	|
	|-RVA: 0x8470F30 Offset: 0x8470F30 VA: 0x8470F30
	|-ObjectComparer<UInt32Enum>.GetHashCode
	|
	|-RVA: 0x8471180 Offset: 0x8471180 VA: 0x8471180
	|-ObjectComparer<ulong>.GetHashCode
	|
	|-RVA: 0x84713E0 Offset: 0x84713E0 VA: 0x84713E0
	|-ObjectComparer<Vector2>.GetHashCode
	|
	|-RVA: 0x8471630 Offset: 0x8471630 VA: 0x8471630
	|-ObjectComparer<Vector2Int>.GetHashCode
	|
	|-RVA: 0x84718A8 Offset: 0x84718A8 VA: 0x84718A8
	|-ObjectComparer<Vector3>.GetHashCode
	|
	|-RVA: 0x8471B30 Offset: 0x8471B30 VA: 0x8471B30
	|-ObjectComparer<Vector4>.GetHashCode
	|
	|-RVA: 0x8471D90 Offset: 0x8471D90 VA: 0x8471D90
	|-ObjectComparer<VertexAttributeDescriptor>.GetHashCode
	|
	|-RVA: 0x8472134 Offset: 0x8472134 VA: 0x8472134
	|-ObjectComparer<__Il2CppFullySharedGenericType>.GetHashCode
	|
	|-RVA: 0x84723D0 Offset: 0x84723D0 VA: 0x84723D0
	|-ObjectComparer<AFDNBPBJHOH.GEIKFMLBKKG>.GetHashCode
	|
	|-RVA: 0x8472638 Offset: 0x8472638 VA: 0x8472638
	|-ObjectComparer<AdminAbuseChatHistoryFeed.RenderedRow>.GetHashCode
	|
	|-RVA: 0x8472898 Offset: 0x8472898 VA: 0x8472898
	|-ObjectComparer<AdminAbuseChatHistoryFeed.StableKey>.GetHashCode
	|
	|-RVA: 0x8472B00 Offset: 0x8472B00 VA: 0x8472B00
	|-ObjectComparer<AnimationOutputWeightProcessor.WeightInfo>.GetHashCode
	|
	|-RVA: 0x8472D60 Offset: 0x8472D60 VA: 0x8472D60
	|-ObjectComparer<BeforeRenderHelper.OrderBlock>.GetHashCode
	|
	|-RVA: 0x8472FC0 Offset: 0x8472FC0 VA: 0x8472FC0
	|-ObjectComparer<EIMAALJNGEE.OGFAFDHKNNM>.GetHashCode
	|
	|-RVA: 0x8473210 Offset: 0x8473210 VA: 0x8473210
	|-ObjectComparer<GrassSystem.GrassBufferInfo>.GetHashCode
	|
	|-RVA: 0x8473468 Offset: 0x8473468 VA: 0x8473468
	|-ObjectComparer<LightmapStorage.RendererInfo>.GetHashCode
	|
	|-RVA: 0x8473700 Offset: 0x8473700 VA: 0x8473700
	|-ObjectComparer<ParticleSystem.Particle>.GetHashCode
	|
	|-RVA: 0x8473968 Offset: 0x8473968 VA: 0x8473968
	|-ObjectComparer<Player.MHCOMBHKKMK>.GetHashCode
	|
	|-RVA: 0x8473BB8 Offset: 0x8473BB8 VA: 0x8473BB8
	|-ObjectComparer<PlayerAudioComponent.LACMABJNPLK>.GetHashCode
	|
	|-RVA: 0x8473E08 Offset: 0x8473E08 VA: 0x8473E08
	|-ObjectComparer<RegexCharClass.SingleRange>.GetHashCode
	|
	|-RVA: 0x8474070 Offset: 0x8474070 VA: 0x8474070
	|-ObjectComparer<TimeNotificationBehaviour.NotificationEntry>.GetHashCode
	|
	|-RVA: 0x84742D8 Offset: 0x84742D8 VA: 0x84742D8
	|-ObjectComparer<UGCAssetProviderStore.IndexFileCandidate>.GetHashCode
	|
	|-RVA: 0x8474538 Offset: 0x8474538 VA: 0x8474538
	|-ObjectComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.GetHashCode
	|
	|-RVA: 0x8474790 Offset: 0x8474790 VA: 0x8474790
	|-ObjectComparer<UIInGameScene.ItemMarkOverlapEntry>.GetHashCode
	|
	|-RVA: 0x84749E0 Offset: 0x84749E0 VA: 0x84749E0
	|-ObjectComparer<UIModelAdminAbuse.PlayerStateBuff>.GetHashCode
	|
	|-RVA: 0x8474C38 Offset: 0x8474C38 VA: 0x8474C38
	|-ObjectComparer<UIPanel.NativeDrawCallRange>.GetHashCode
	|
	|-RVA: 0x8474EA0 Offset: 0x8474EA0 VA: 0x8474EA0
	|-ObjectComparer<UnitySynchronizationContext.WorkRequest>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8466A28 Offset: 0x8466A28 VA: 0x8466A28
	|-ObjectComparer<ArraySegment<byte>>..ctor
	|
	|-RVA: 0x8466C90 Offset: 0x8466C90 VA: 0x8466C90
	|-ObjectComparer<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x8466EE8 Offset: 0x8466EE8 VA: 0x8466EE8
	|-ObjectComparer<KeyValuePair<Bounds, object>>..ctor
	|
	|-RVA: 0x8467138 Offset: 0x8467138 VA: 0x8467138
	|-ObjectComparer<KeyValuePair<byte, uint>>..ctor
	|
	|-RVA: 0x8467390 Offset: 0x8467390 VA: 0x8467390
	|-ObjectComparer<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x84675E0 Offset: 0x84675E0 VA: 0x84675E0
	|-ObjectComparer<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0x8467830 Offset: 0x8467830 VA: 0x8467830
	|-ObjectComparer<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x8467A80 Offset: 0x8467A80 VA: 0x8467A80
	|-ObjectComparer<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x8467CE0 Offset: 0x8467CE0 VA: 0x8467CE0
	|-ObjectComparer<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x8467F30 Offset: 0x8467F30 VA: 0x8467F30
	|-ObjectComparer<KeyValuePair<int, uint>>..ctor
	|
	|-RVA: 0x8468190 Offset: 0x8468190 VA: 0x8468190
	|-ObjectComparer<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x84683F0 Offset: 0x84683F0 VA: 0x84683F0
	|-ObjectComparer<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x8468650 Offset: 0x8468650 VA: 0x8468650
	|-ObjectComparer<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0x84688B0 Offset: 0x84688B0 VA: 0x84688B0
	|-ObjectComparer<KeyValuePair<object, long>>..ctor
	|
	|-RVA: 0x8468B10 Offset: 0x8468B10 VA: 0x8468B10
	|-ObjectComparer<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x8468D70 Offset: 0x8468D70 VA: 0x8468D70
	|-ObjectComparer<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x8468FD0 Offset: 0x8468FD0 VA: 0x8468FD0
	|-ObjectComparer<KeyValuePair<float, object>>..ctor
	|
	|-RVA: 0x8469220 Offset: 0x8469220 VA: 0x8469220
	|-ObjectComparer<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x8469470 Offset: 0x8469470 VA: 0x8469470
	|-ObjectComparer<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0x84696D0 Offset: 0x84696D0 VA: 0x84696D0
	|-ObjectComparer<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x8469920 Offset: 0x8469920 VA: 0x8469920
	|-ObjectComparer<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x8469BA8 Offset: 0x8469BA8 VA: 0x8469BA8
	|-ObjectComparer<KeyValuePair<Vector3, float>>..ctor
	|
	|-RVA: 0x8469DF8 Offset: 0x8469DF8 VA: 0x8469DF8
	|-ObjectComparer<ValueTuple<bool>>..ctor
	|
	|-RVA: 0x846A060 Offset: 0x846A060 VA: 0x846A060
	|-ObjectComparer<ValueTuple<object, object, float>>..ctor
	|
	|-RVA: 0x846A2B0 Offset: 0x846A2B0 VA: 0x846A2B0
	|-ObjectComparer<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x846A518 Offset: 0x846A518 VA: 0x846A518
	|-ObjectComparer<AnimatorClipInfoEx>..ctor
	|
	|-RVA: 0x846A770 Offset: 0x846A770 VA: 0x846A770
	|-ObjectComparer<BoneWeight>..ctor
	|
	|-RVA: 0x846A9C0 Offset: 0x846A9C0 VA: 0x846A9C0
	|-ObjectComparer<bool>..ctor
	|
	|-RVA: 0x846AC28 Offset: 0x846AC28 VA: 0x846AC28
	|-ObjectComparer<Bounds>..ctor
	|
	|-RVA: 0x846AE78 Offset: 0x846AE78 VA: 0x846AE78
	|-ObjectComparer<byte>..ctor
	|
	|-RVA: 0x846B0C8 Offset: 0x846B0C8 VA: 0x846B0C8
	|-ObjectComparer<char>..ctor
	|
	|-RVA: 0x846B350 Offset: 0x846B350 VA: 0x846B350
	|-ObjectComparer<Color>..ctor
	|
	|-RVA: 0x846B5A0 Offset: 0x846B5A0 VA: 0x846B5A0
	|-ObjectComparer<Color32>..ctor
	|
	|-RVA: 0x846B828 Offset: 0x846B828 VA: 0x846B828
	|-ObjectComparer<CombineInstance>..ctor
	|
	|-RVA: 0x846BA88 Offset: 0x846BA88 VA: 0x846BA88
	|-ObjectComparer<ConstraintSource>..ctor
	|
	|-RVA: 0x846BCD8 Offset: 0x846BCD8 VA: 0x846BCD8
	|-ObjectComparer<DateTime>..ctor
	|
	|-RVA: 0x846BF28 Offset: 0x846BF28 VA: 0x846BF28
	|-ObjectComparer<double>..ctor
	|
	|-RVA: 0x846C190 Offset: 0x846C190 VA: 0x846C190
	|-ObjectComparer<EntityInfo>..ctor
	|
	|-RVA: 0x846C3F0 Offset: 0x846C3F0 VA: 0x846C3F0
	|-ObjectComparer<FCoroutine>..ctor
	|
	|-RVA: 0x846C648 Offset: 0x846C648 VA: 0x846C648
	|-ObjectComparer<Frame>..ctor
	|
	|-RVA: 0x846C8B0 Offset: 0x846C8B0 VA: 0x846C8B0
	|-ObjectComparer<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x846CB00 Offset: 0x846CB00 VA: 0x846CB00
	|-ObjectComparer<short>..ctor
	|
	|-RVA: 0x846CD50 Offset: 0x846CD50 VA: 0x846CD50
	|-ObjectComparer<int>..ctor
	|
	|-RVA: 0x846CFA0 Offset: 0x846CFA0 VA: 0x846CFA0
	|-ObjectComparer<Int32Enum>..ctor
	|
	|-RVA: 0x846D1F0 Offset: 0x846D1F0 VA: 0x846D1F0
	|-ObjectComparer<long>..ctor
	|
	|-RVA: 0x846D440 Offset: 0x846D440 VA: 0x846D440
	|-ObjectComparer<IntPtr>..ctor
	|
	|-RVA: 0x846D6A0 Offset: 0x846D6A0 VA: 0x846D6A0
	|-ObjectComparer<IntervalNode>..ctor
	|
	|-RVA: 0x846D908 Offset: 0x846D908 VA: 0x846D908
	|-ObjectComparer<IntervalTreeNode>..ctor
	|
	|-RVA: 0x846DB70 Offset: 0x846DB70 VA: 0x846DB70
	|-ObjectComparer<Matrix4x4>..ctor
	|
	|-RVA: 0x846DD60 Offset: 0x846DD60 VA: 0x846DD60
	|-ObjectComparer<object>..ctor
	|
	|-RVA: 0x846DFC0 Offset: 0x846DFC0 VA: 0x846DFC0
	|-ObjectComparer<Playable>..ctor
	|
	|-RVA: 0x846E218 Offset: 0x846E218 VA: 0x846E218
	|-ObjectComparer<PlayableBinding>..ctor
	|
	|-RVA: 0x846E480 Offset: 0x846E480 VA: 0x846E480
	|-ObjectComparer<PropertyMetadata>..ctor
	|
	|-RVA: 0x846E6E8 Offset: 0x846E6E8 VA: 0x846E6E8
	|-ObjectComparer<PropertyMetadata>..ctor
	|
	|-RVA: 0x846E970 Offset: 0x846E970 VA: 0x846E970
	|-ObjectComparer<Quaternion>..ctor
	|
	|-RVA: 0x846EBD8 Offset: 0x846EBD8 VA: 0x846EBD8
	|-ObjectComparer<RaycastHit>..ctor
	|
	|-RVA: 0x846EE40 Offset: 0x846EE40 VA: 0x846EE40
	|-ObjectComparer<RaycastHit2D>..ctor
	|
	|-RVA: 0x846F0C8 Offset: 0x846F0C8 VA: 0x846F0C8
	|-ObjectComparer<Rect>..ctor
	|
	|-RVA: 0x846F318 Offset: 0x846F318 VA: 0x846F318
	|-ObjectComparer<ResourceID>..ctor
	|
	|-RVA: 0x846F568 Offset: 0x846F568 VA: 0x846F568
	|-ObjectComparer<sbyte>..ctor
	|
	|-RVA: 0x846F7B8 Offset: 0x846F7B8 VA: 0x846F7B8
	|-ObjectComparer<Scene>..ctor
	|
	|-RVA: 0x846FA08 Offset: 0x846FA08 VA: 0x846FA08
	|-ObjectComparer<float>..ctor
	|
	|-RVA: 0x846FC90 Offset: 0x846FC90 VA: 0x846FC90
	|-ObjectComparer<SphericalHarmonicsL2>..ctor
	|
	|-RVA: 0x846FEF8 Offset: 0x846FEF8 VA: 0x846FEF8
	|-ObjectComparer<SubMeshDescriptor>..ctor
	|
	|-RVA: 0x8470160 Offset: 0x8470160 VA: 0x8470160
	|-ObjectComparer<SubmeshInstruction>..ctor
	|
	|-RVA: 0x84703C8 Offset: 0x84703C8 VA: 0x84703C8
	|-ObjectComparer<UGCBytecodeInstruction>..ctor
	|
	|-RVA: 0x8470650 Offset: 0x8470650 VA: 0x8470650
	|-ObjectComparer<UIVertex>..ctor
	|
	|-RVA: 0x84708B0 Offset: 0x84708B0 VA: 0x84708B0
	|-ObjectComparer<UInt128>..ctor
	|
	|-RVA: 0x8470B00 Offset: 0x8470B00 VA: 0x8470B00
	|-ObjectComparer<ushort>..ctor
	|
	|-RVA: 0x8470D50 Offset: 0x8470D50 VA: 0x8470D50
	|-ObjectComparer<uint>..ctor
	|
	|-RVA: 0x8470FA0 Offset: 0x8470FA0 VA: 0x8470FA0
	|-ObjectComparer<UInt32Enum>..ctor
	|
	|-RVA: 0x84711F0 Offset: 0x84711F0 VA: 0x84711F0
	|-ObjectComparer<ulong>..ctor
	|
	|-RVA: 0x8471450 Offset: 0x8471450 VA: 0x8471450
	|-ObjectComparer<Vector2>..ctor
	|
	|-RVA: 0x84716A0 Offset: 0x84716A0 VA: 0x84716A0
	|-ObjectComparer<Vector2Int>..ctor
	|
	|-RVA: 0x8471918 Offset: 0x8471918 VA: 0x8471918
	|-ObjectComparer<Vector3>..ctor
	|
	|-RVA: 0x8471BA0 Offset: 0x8471BA0 VA: 0x8471BA0
	|-ObjectComparer<Vector4>..ctor
	|
	|-RVA: 0x8471E00 Offset: 0x8471E00 VA: 0x8471E00
	|-ObjectComparer<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x84721A4 Offset: 0x84721A4 VA: 0x84721A4
	|-ObjectComparer<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8472440 Offset: 0x8472440 VA: 0x8472440
	|-ObjectComparer<AFDNBPBJHOH.GEIKFMLBKKG>..ctor
	|
	|-RVA: 0x84726A8 Offset: 0x84726A8 VA: 0x84726A8
	|-ObjectComparer<AdminAbuseChatHistoryFeed.RenderedRow>..ctor
	|
	|-RVA: 0x8472908 Offset: 0x8472908 VA: 0x8472908
	|-ObjectComparer<AdminAbuseChatHistoryFeed.StableKey>..ctor
	|
	|-RVA: 0x8472B70 Offset: 0x8472B70 VA: 0x8472B70
	|-ObjectComparer<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x8472DD0 Offset: 0x8472DD0 VA: 0x8472DD0
	|-ObjectComparer<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x8473030 Offset: 0x8473030 VA: 0x8473030
	|-ObjectComparer<EIMAALJNGEE.OGFAFDHKNNM>..ctor
	|
	|-RVA: 0x8473280 Offset: 0x8473280 VA: 0x8473280
	|-ObjectComparer<GrassSystem.GrassBufferInfo>..ctor
	|
	|-RVA: 0x84734D8 Offset: 0x84734D8 VA: 0x84734D8
	|-ObjectComparer<LightmapStorage.RendererInfo>..ctor
	|
	|-RVA: 0x8473770 Offset: 0x8473770 VA: 0x8473770
	|-ObjectComparer<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x84739D8 Offset: 0x84739D8 VA: 0x84739D8
	|-ObjectComparer<Player.MHCOMBHKKMK>..ctor
	|
	|-RVA: 0x8473C28 Offset: 0x8473C28 VA: 0x8473C28
	|-ObjectComparer<PlayerAudioComponent.LACMABJNPLK>..ctor
	|
	|-RVA: 0x8473E78 Offset: 0x8473E78 VA: 0x8473E78
	|-ObjectComparer<RegexCharClass.SingleRange>..ctor
	|
	|-RVA: 0x84740E0 Offset: 0x84740E0 VA: 0x84740E0
	|-ObjectComparer<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x8474348 Offset: 0x8474348 VA: 0x8474348
	|-ObjectComparer<UGCAssetProviderStore.IndexFileCandidate>..ctor
	|
	|-RVA: 0x84745A8 Offset: 0x84745A8 VA: 0x84745A8
	|-ObjectComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..ctor
	|
	|-RVA: 0x8474800 Offset: 0x8474800 VA: 0x8474800
	|-ObjectComparer<UIInGameScene.ItemMarkOverlapEntry>..ctor
	|
	|-RVA: 0x8474A50 Offset: 0x8474A50 VA: 0x8474A50
	|-ObjectComparer<UIModelAdminAbuse.PlayerStateBuff>..ctor
	|
	|-RVA: 0x8474CA8 Offset: 0x8474CA8 VA: 0x8474CA8
	|-ObjectComparer<UIPanel.NativeDrawCallRange>..ctor
	|
	|-RVA: 0x8474F10 Offset: 0x8474F10 VA: 0x8474F10
	|-ObjectComparer<UnitySynchronizationContext.WorkRequest>..ctor
	*/
}
