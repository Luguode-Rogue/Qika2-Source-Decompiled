using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x0200004A RID: 74
	[EngineClass("rglEntity")]
	public sealed class GameEntity : NativeObject
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x000042A4 File Offset: 0x000024A4
		public Scene Scene
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetScene(base.Pointer);
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x000042B6 File Offset: 0x000024B6
		private GameEntity()
		{
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x000042BE File Offset: 0x000024BE
		internal GameEntity(UIntPtr pointer)
		{
			base.Construct(pointer);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x000042CD File Offset: 0x000024CD
		public WeakGameEntity WeakEntity
		{
			get
			{
				return new WeakGameEntity(base.Pointer);
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x000042DA File Offset: 0x000024DA
		public static GameEntity CreateFromWeakEntity(WeakGameEntity weakEntity)
		{
			if (!weakEntity.IsValid)
			{
				return null;
			}
			return new GameEntity(weakEntity.Pointer);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x000042F3 File Offset: 0x000024F3
		public UIntPtr GetScenePointer()
		{
			return EngineApplicationInterface.IGameEntity.GetScenePointer(base.Pointer);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00004308 File Offset: 0x00002508
		public override string ToString()
		{
			return base.Pointer.ToString();
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00004323 File Offset: 0x00002523
		public void ClearEntityComponents(bool resetAll, bool removeScripts, bool deleteChildEntities)
		{
			EngineApplicationInterface.IGameEntity.ClearEntityComponents(base.Pointer, resetAll, removeScripts, deleteChildEntities);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00004338 File Offset: 0x00002538
		public void ClearComponents()
		{
			EngineApplicationInterface.IGameEntity.ClearComponents(base.Pointer);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0000434A File Offset: 0x0000254A
		public void ClearOnlyOwnComponents()
		{
			EngineApplicationInterface.IGameEntity.ClearOnlyOwnComponents(base.Pointer);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0000435C File Offset: 0x0000255C
		public bool CheckResources(bool addToQueue, bool checkFaceResources)
		{
			return EngineApplicationInterface.IGameEntity.CheckResources(base.Pointer, addToQueue, checkFaceResources);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00004370 File Offset: 0x00002570
		public void SetMobility(GameEntity.Mobility mobility)
		{
			EngineApplicationInterface.IGameEntity.SetMobility(base.Pointer, mobility);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00004383 File Offset: 0x00002583
		public GameEntity.Mobility GetMobility()
		{
			return EngineApplicationInterface.IGameEntity.GetMobility(base.Pointer);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00004395 File Offset: 0x00002595
		public void AddMesh(Mesh mesh, bool recomputeBoundingBox = true)
		{
			EngineApplicationInterface.IGameEntity.AddMesh(base.Pointer, mesh.Pointer, recomputeBoundingBox);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000043AE File Offset: 0x000025AE
		public void AddMultiMeshToSkeleton(MetaMesh metaMesh)
		{
			EngineApplicationInterface.IGameEntity.AddMultiMeshToSkeleton(base.Pointer, metaMesh.Pointer);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x000043C6 File Offset: 0x000025C6
		public void AddMultiMeshToSkeletonBone(MetaMesh metaMesh, sbyte boneIndex)
		{
			EngineApplicationInterface.IGameEntity.AddMultiMeshToSkeletonBone(base.Pointer, metaMesh.Pointer, boneIndex);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x000043DF File Offset: 0x000025DF
		public void SetColorToAllMeshesWithTagRecursive(uint color, string tag)
		{
			EngineApplicationInterface.IGameEntity.SetColorToAllMeshesWithTagRecursive(base.Pointer, color, tag);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x000043F3 File Offset: 0x000025F3
		public IEnumerable<Mesh> GetAllMeshesWithTag(string tag)
		{
			List<GameEntity> list = new List<GameEntity>();
			this.GetChildrenRecursive(ref list);
			list.Add(this);
			foreach (GameEntity entity in list)
			{
				int num;
				for (int i = 0; i < entity.MultiMeshComponentCount; i = num + 1)
				{
					MetaMesh multiMesh = entity.GetMetaMesh(i);
					for (int j = 0; j < multiMesh.MeshCount; j = num + 1)
					{
						Mesh meshAtIndex = multiMesh.GetMeshAtIndex(j);
						if (meshAtIndex.HasTag(tag))
						{
							yield return meshAtIndex;
						}
						num = j;
					}
					multiMesh = null;
					num = i;
				}
				for (int i = 0; i < entity.ClothSimulatorComponentCount; i = num + 1)
				{
					ClothSimulatorComponent clothSimulator = entity.GetClothSimulator(i);
					MetaMesh multiMesh = clothSimulator.GetFirstMetaMesh();
					for (int j = 0; j < multiMesh.MeshCount; j = num + 1)
					{
						Mesh meshAtIndex2 = multiMesh.GetMeshAtIndex(j);
						if (meshAtIndex2.HasTag(tag))
						{
							yield return meshAtIndex2;
						}
						num = j;
					}
					multiMesh = null;
					num = i;
				}
				entity = null;
			}
			List<GameEntity>.Enumerator enumerator = default(List<GameEntity>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0000440C File Offset: 0x0000260C
		public void SetColor(uint color1, uint color2, string meshTag)
		{
			foreach (Mesh mesh in this.GetAllMeshesWithTag(meshTag))
			{
				mesh.Color = color1;
				mesh.Color2 = color2;
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00004460 File Offset: 0x00002660
		public uint GetFactorColor()
		{
			return EngineApplicationInterface.IGameEntity.GetFactorColor(base.Pointer);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00004472 File Offset: 0x00002672
		public void SetFactorColor(uint color)
		{
			EngineApplicationInterface.IGameEntity.SetFactorColor(base.Pointer, color);
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00004485 File Offset: 0x00002685
		public void SetAsReplayEntity()
		{
			EngineApplicationInterface.IGameEntity.SetAsReplayEntity(base.Pointer);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00004497 File Offset: 0x00002697
		public void SetClothMaxDistanceMultiplier(float multiplier)
		{
			EngineApplicationInterface.IGameEntity.SetClothMaxDistanceMultiplier(base.Pointer, multiplier);
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x000044AA File Offset: 0x000026AA
		public void RemoveMultiMeshFromSkeleton(MetaMesh metaMesh)
		{
			EngineApplicationInterface.IGameEntity.RemoveMultiMeshFromSkeleton(base.Pointer, metaMesh.Pointer);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x000044C2 File Offset: 0x000026C2
		public void RemoveMultiMeshFromSkeletonBone(MetaMesh metaMesh, sbyte boneIndex)
		{
			EngineApplicationInterface.IGameEntity.RemoveMultiMeshFromSkeletonBone(base.Pointer, metaMesh.Pointer, boneIndex);
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000044DB File Offset: 0x000026DB
		public bool RemoveComponentWithMesh(Mesh mesh)
		{
			return EngineApplicationInterface.IGameEntity.RemoveComponentWithMesh(base.Pointer, mesh.Pointer);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000044F3 File Offset: 0x000026F3
		public void AddComponent(GameEntityComponent component)
		{
			EngineApplicationInterface.IGameEntity.AddComponent(base.Pointer, component.Pointer);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0000450B File Offset: 0x0000270B
		public bool HasComponent(GameEntityComponent component)
		{
			return EngineApplicationInterface.IGameEntity.HasComponent(base.Pointer, component.Pointer);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00004523 File Offset: 0x00002723
		public bool IsInEditorScene()
		{
			return false;
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00004526 File Offset: 0x00002726
		public bool RemoveComponent(GameEntityComponent component)
		{
			return EngineApplicationInterface.IGameEntity.RemoveComponent(base.Pointer, component.Pointer);
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0000453E File Offset: 0x0000273E
		public string GetGuid()
		{
			return EngineApplicationInterface.IGameEntity.GetGuid(base.Pointer);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00004550 File Offset: 0x00002750
		public bool IsGuidValid()
		{
			return EngineApplicationInterface.IGameEntity.IsGuidValid(base.Pointer);
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00004562 File Offset: 0x00002762
		public void SetEnforcedMaximumLodLevel(int lodLevel)
		{
			EngineApplicationInterface.IGameEntity.SetEnforcedMaximumLodLevel(base.Pointer, lodLevel);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00004575 File Offset: 0x00002775
		public float GetLodLevelForDistanceSq(float distSq)
		{
			return EngineApplicationInterface.IGameEntity.GetLodLevelForDistanceSq(base.Pointer, distSq);
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00004588 File Offset: 0x00002788
		public void GetQuickBoneEntitialFrame(sbyte index, out MatrixFrame frame)
		{
			EngineApplicationInterface.IGameEntity.GetQuickBoneEntitialFrame(base.Pointer, index, out frame);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0000459C File Offset: 0x0000279C
		public void UpdateVisibilityMask()
		{
			EngineApplicationInterface.IGameEntity.UpdateVisibilityMask(base.Pointer);
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x000045AE File Offset: 0x000027AE
		public static GameEntity CreateEmpty(Scene scene, bool isModifiableFromEditor = true, bool createPhysics = true, bool callScriptCallbacks = true)
		{
			return EngineApplicationInterface.IGameEntity.CreateEmpty(scene.Pointer, isModifiableFromEditor, (UIntPtr)0UL, createPhysics, callScriptCallbacks);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x000045CA File Offset: 0x000027CA
		public static GameEntity CreateEmptyDynamic(Scene scene, bool isModifiableFromEditor = true)
		{
			GameEntity gameEntity = GameEntity.CreateEmpty(scene, isModifiableFromEditor, true, true);
			gameEntity.SetMobility(GameEntity.Mobility.Dynamic);
			return gameEntity;
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x000045DC File Offset: 0x000027DC
		public static GameEntity CreateEmptyWithoutScene()
		{
			return EngineApplicationInterface.IGameEntity.CreateEmptyWithoutScene();
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x000045E8 File Offset: 0x000027E8
		public static GameEntity CopyFrom(Scene scene, GameEntity entity, bool createPhysics = true, bool callScriptCallbacks = true)
		{
			return EngineApplicationInterface.IGameEntity.CreateEmpty(scene.Pointer, false, entity.Pointer, createPhysics, callScriptCallbacks);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00004603 File Offset: 0x00002803
		public static GameEntity CopyFrom(Scene scene, WeakGameEntity entity, bool createPhysics = true, bool callScriptCallbacks = true)
		{
			return EngineApplicationInterface.IGameEntity.CreateEmpty(scene.Pointer, false, entity.Pointer, createPhysics, callScriptCallbacks);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00004620 File Offset: 0x00002820
		public static GameEntity Instantiate(Scene scene, string prefabName, bool callScriptCallbacks, bool createPhysics = true, string scriptInclusingTag = "")
		{
			uint scriptInclusionHashTag = uint.MaxValue;
			if (scriptInclusingTag.Length > 0)
			{
				scriptInclusionHashTag = Managed.GetStringHashCode(scriptInclusingTag);
			}
			if (scene != null)
			{
				return EngineApplicationInterface.IGameEntity.CreateFromPrefab(scene.Pointer, prefabName, callScriptCallbacks, createPhysics, scriptInclusionHashTag);
			}
			return EngineApplicationInterface.IGameEntity.CreateFromPrefab(new UIntPtr(0U), prefabName, callScriptCallbacks, createPhysics, scriptInclusionHashTag);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00004673 File Offset: 0x00002873
		public void CallScriptCallbacks(bool registerScriptComponents)
		{
			EngineApplicationInterface.IGameEntity.CallScriptCallbacks(base.Pointer, registerScriptComponents);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00004688 File Offset: 0x00002888
		public static GameEntity Instantiate(Scene scene, string prefabName, MatrixFrame frame, bool callScriptCallbacks = true)
		{
			return EngineApplicationInterface.IGameEntity.CreateFromPrefabWithInitialFrameAndRestOffset(scene.Pointer, prefabName, true, ref frame, false, 0f, callScriptCallbacks, uint.MaxValue);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x000046B4 File Offset: 0x000028B4
		public static GameEntity InstantiateWithRestOffset(Scene scene, string prefabName, bool createPhysics, MatrixFrame frame, float restOffset, bool callScriptCallbacks = true, string scriptInclusingTag = "")
		{
			uint scriptInclusionHashTag = uint.MaxValue;
			if (scriptInclusingTag.Length > 0)
			{
				scriptInclusionHashTag = Managed.GetStringHashCode(scriptInclusingTag);
			}
			return EngineApplicationInterface.IGameEntity.CreateFromPrefabWithInitialFrameAndRestOffset(scene.Pointer, prefabName, createPhysics, ref frame, true, restOffset, callScriptCallbacks, scriptInclusionHashTag);
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x000046EF File Offset: 0x000028EF
		private int ScriptCount
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetScriptComponentCount(base.Pointer);
			}
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00004701 File Offset: 0x00002901
		public bool IsGhostObject()
		{
			return EngineApplicationInterface.IGameEntity.IsGhostObject(base.Pointer);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00004713 File Offset: 0x00002913
		public void CreateAndAddScriptComponent(string name, bool callScriptCallbacks)
		{
			EngineApplicationInterface.IGameEntity.CreateAndAddScriptComponent(base.Pointer, name, callScriptCallbacks);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00004727 File Offset: 0x00002927
		public static bool PrefabExists(string name)
		{
			return EngineApplicationInterface.IGameEntity.PrefabExists(name);
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00004734 File Offset: 0x00002934
		public void RemoveScriptComponent(UIntPtr scriptComponent, int removeReason)
		{
			EngineApplicationInterface.IGameEntity.RemoveScriptComponent(base.Pointer, scriptComponent, removeReason);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00004748 File Offset: 0x00002948
		public void SetEntityEnvMapVisibility(bool value)
		{
			EngineApplicationInterface.IGameEntity.SetEntityEnvMapVisibility(base.Pointer, value);
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0000475B File Offset: 0x0000295B
		internal ScriptComponentBehavior GetScriptAtIndex(int index)
		{
			return EngineApplicationInterface.IGameEntity.GetScriptComponentAtIndex(base.Pointer, index);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0000476E File Offset: 0x0000296E
		public bool HasScene()
		{
			return EngineApplicationInterface.IGameEntity.HasScene(base.Pointer);
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00004780 File Offset: 0x00002980
		public bool HasScriptComponent(string scName)
		{
			return EngineApplicationInterface.IGameEntity.HasScriptComponent(base.Pointer, scName);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00004793 File Offset: 0x00002993
		public IEnumerable<ScriptComponentBehavior> GetScriptComponents()
		{
			int count = this.ScriptCount;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				yield return this.GetScriptAtIndex(i);
				num = i;
			}
			yield break;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x000047A3 File Offset: 0x000029A3
		public IEnumerable<T> GetScriptComponents<T>() where T : ScriptComponentBehavior
		{
			int count = this.ScriptCount;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				T t;
				if ((t = (this.GetScriptAtIndex(i) as T)) != null)
				{
					yield return t;
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x000047B4 File Offset: 0x000029B4
		public bool HasScriptOfType<T>() where T : ScriptComponentBehavior
		{
			int scriptCount = this.ScriptCount;
			for (int i = 0; i < scriptCount; i++)
			{
				if (this.GetScriptAtIndex(i) is T)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x000047E8 File Offset: 0x000029E8
		public GameEntity GetFirstChildEntityWithTag(string tag)
		{
			foreach (GameEntity gameEntity in this.GetChildren())
			{
				if (gameEntity.HasTag(tag))
				{
					return gameEntity;
				}
			}
			return null;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00004840 File Offset: 0x00002A40
		public bool HasScriptOfType(Type t)
		{
			return this.GetScriptComponents().Any((ScriptComponentBehavior sc) => sc.GetType().IsAssignableFrom(t));
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00004874 File Offset: 0x00002A74
		public T GetFirstScriptOfTypeInFamily<T>() where T : ScriptComponentBehavior
		{
			T firstScriptOfType = this.GetFirstScriptOfType<T>();
			WeakGameEntity weakGameEntity = this.WeakEntity;
			while (firstScriptOfType == null && weakGameEntity.Parent != null)
			{
				weakGameEntity = weakGameEntity.Parent;
				firstScriptOfType = weakGameEntity.GetFirstScriptOfType<T>();
			}
			return firstScriptOfType;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x000048BC File Offset: 0x00002ABC
		public T GetFirstScriptOfType<T>() where T : ScriptComponentBehavior
		{
			int scriptCount = this.ScriptCount;
			for (int i = 0; i < scriptCount; i++)
			{
				T result;
				if ((result = (this.GetScriptAtIndex(i) as T)) != null)
				{
					return result;
				}
			}
			return default(T);
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00004904 File Offset: 0x00002B04
		public T GetFirstScriptOfTypeRecursive<T>() where T : ScriptComponentBehavior
		{
			int num = this.ScriptCount;
			for (int i = 0; i < num; i++)
			{
				T result;
				if ((result = (this.GetScriptAtIndex(i) as T)) != null)
				{
					return result;
				}
			}
			num = this.ChildCount;
			for (int j = 0; j < num; j++)
			{
				T firstScriptOfTypeRecursive = this.GetChild(j).GetFirstScriptOfTypeRecursive<T>();
				if (firstScriptOfTypeRecursive != null)
				{
					return firstScriptOfTypeRecursive;
				}
			}
			return default(T);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00004978 File Offset: 0x00002B78
		public int GetScriptCountOfTypeRecursive<T>() where T : ScriptComponentBehavior
		{
			int num = this.ScriptCount;
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				if (this.GetScriptAtIndex(i) is T)
				{
					num2++;
				}
			}
			num = this.ChildCount;
			for (int j = 0; j < num; j++)
			{
				num2 += this.GetChild(j).GetScriptCountOfTypeRecursive<T>();
			}
			return num2;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x000049CF File Offset: 0x00002BCF
		internal static GameEntity GetFirstEntityWithName(Scene scene, string entityName)
		{
			return EngineApplicationInterface.IGameEntity.FindWithName(scene.Pointer, entityName);
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x000049E2 File Offset: 0x00002BE2
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x000049F4 File Offset: 0x00002BF4
		public string Name
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetName(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.IGameEntity.SetName(base.Pointer, value);
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00004A07 File Offset: 0x00002C07
		public void SetAlpha(float alpha)
		{
			EngineApplicationInterface.IGameEntity.SetAlpha(base.Pointer, alpha);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00004A1A File Offset: 0x00002C1A
		public void SetVisibilityExcludeParents(bool visible)
		{
			EngineApplicationInterface.IGameEntity.SetVisibilityExcludeParents(base.Pointer, visible);
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00004A2D File Offset: 0x00002C2D
		public void SetReadyToRender(bool ready)
		{
			EngineApplicationInterface.IGameEntity.SetReadyToRender(base.Pointer, ready);
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00004A40 File Offset: 0x00002C40
		public bool GetVisibilityExcludeParents()
		{
			return EngineApplicationInterface.IGameEntity.GetVisibilityExcludeParents(base.Pointer);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00004A52 File Offset: 0x00002C52
		public bool IsVisibleIncludeParents()
		{
			return EngineApplicationInterface.IGameEntity.IsVisibleIncludeParents(base.Pointer);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00004A64 File Offset: 0x00002C64
		public uint GetVisibilityLevelMaskIncludingParents()
		{
			return EngineApplicationInterface.IGameEntity.GetVisibilityLevelMaskIncludingParents(base.Pointer);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00004A76 File Offset: 0x00002C76
		public bool GetEditModeLevelVisibility()
		{
			return EngineApplicationInterface.IGameEntity.GetEditModeLevelVisibility(base.Pointer);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00004A88 File Offset: 0x00002C88
		public void Remove(int removeReason)
		{
			EngineApplicationInterface.IGameEntity.Remove(base.Pointer, removeReason);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00004A9C File Offset: 0x00002C9C
		internal static GameEntity GetFirstEntityWithTag(Scene scene, string tag)
		{
			UIntPtr firstEntityWithTag = EngineApplicationInterface.IGameEntity.GetFirstEntityWithTag(scene.Pointer, tag);
			if (firstEntityWithTag != UIntPtr.Zero)
			{
				return new GameEntity(firstEntityWithTag);
			}
			return null;
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00004AD0 File Offset: 0x00002CD0
		internal static GameEntity GetNextEntityWithTag(Scene scene, GameEntity startEntity, string tag)
		{
			if (!(startEntity != null))
			{
				return GameEntity.GetFirstEntityWithTag(scene, tag);
			}
			UIntPtr nextEntityWithTag = EngineApplicationInterface.IGameEntity.GetNextEntityWithTag(startEntity.Pointer, tag);
			if (nextEntityWithTag != UIntPtr.Zero)
			{
				return new GameEntity(nextEntityWithTag);
			}
			return null;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00004B18 File Offset: 0x00002D18
		internal static GameEntity GetFirstEntityWithTagExpression(Scene scene, string tagExpression)
		{
			UIntPtr firstEntityWithTagExpression = EngineApplicationInterface.IGameEntity.GetFirstEntityWithTagExpression(scene.Pointer, tagExpression);
			if (!(firstEntityWithTagExpression != UIntPtr.Zero))
			{
				return null;
			}
			return new GameEntity(firstEntityWithTagExpression);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00004B4C File Offset: 0x00002D4C
		internal static GameEntity GetNextEntityWithTagExpression(Scene scene, GameEntity startEntity, string tagExpression)
		{
			if (startEntity == null)
			{
				return GameEntity.GetFirstEntityWithTagExpression(scene, tagExpression);
			}
			UIntPtr nextEntityWithTagExpression = EngineApplicationInterface.IGameEntity.GetNextEntityWithTagExpression(startEntity.Pointer, tagExpression);
			if (nextEntityWithTagExpression != UIntPtr.Zero)
			{
				return new GameEntity(nextEntityWithTagExpression);
			}
			return null;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00004B91 File Offset: 0x00002D91
		internal static GameEntity GetNextPrefab(GameEntity current)
		{
			return EngineApplicationInterface.IGameEntity.GetNextPrefab((current == null) ? new UIntPtr(0U) : current.Pointer);
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00004BB4 File Offset: 0x00002DB4
		public static GameEntity CopyFromPrefab(GameEntity prefab)
		{
			if (!(prefab != null))
			{
				return null;
			}
			return EngineApplicationInterface.IGameEntity.CopyFromPrefab(prefab.Pointer);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00004BD1 File Offset: 0x00002DD1
		public static GameEntity CopyFromPrefab(WeakGameEntity prefab)
		{
			if (!(prefab != null))
			{
				return null;
			}
			return EngineApplicationInterface.IGameEntity.CopyFromPrefab(prefab.Pointer);
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00004BEF File Offset: 0x00002DEF
		public void SetUpgradeLevelMask(GameEntity.UpgradeLevelMask mask)
		{
			EngineApplicationInterface.IGameEntity.SetUpgradeLevelMask(base.Pointer, (uint)mask);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00004C02 File Offset: 0x00002E02
		public GameEntity.UpgradeLevelMask GetUpgradeLevelMask()
		{
			return (GameEntity.UpgradeLevelMask)EngineApplicationInterface.IGameEntity.GetUpgradeLevelMask(base.Pointer);
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00004C14 File Offset: 0x00002E14
		public GameEntity.UpgradeLevelMask GetUpgradeLevelMaskCumulative()
		{
			return (GameEntity.UpgradeLevelMask)EngineApplicationInterface.IGameEntity.GetUpgradeLevelMaskCumulative(base.Pointer);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00004C28 File Offset: 0x00002E28
		public int GetUpgradeLevelOfEntity()
		{
			int upgradeLevelMask = (int)this.GetUpgradeLevelMask();
			if ((upgradeLevelMask & 1) > 0)
			{
				return 0;
			}
			if ((upgradeLevelMask & 2) > 0)
			{
				return 1;
			}
			if ((upgradeLevelMask & 4) > 0)
			{
				return 2;
			}
			if ((upgradeLevelMask & 8) > 0)
			{
				return 3;
			}
			return -1;
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00004C5D File Offset: 0x00002E5D
		public string GetOldPrefabName()
		{
			return EngineApplicationInterface.IGameEntity.GetOldPrefabName(base.Pointer);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00004C6F File Offset: 0x00002E6F
		public string GetPrefabName()
		{
			return EngineApplicationInterface.IGameEntity.GetPrefabName(base.Pointer);
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00004C81 File Offset: 0x00002E81
		public void CopyScriptComponentFromAnotherEntity(GameEntity otherEntity, string scriptName)
		{
			EngineApplicationInterface.IGameEntity.CopyScriptComponentFromAnotherEntity(base.Pointer, otherEntity.Pointer, scriptName);
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00004C9A File Offset: 0x00002E9A
		internal static IEnumerable<GameEntity> GetEntitiesWithTag(Scene scene, string tag)
		{
			GameEntity entity = GameEntity.GetFirstEntityWithTag(scene, tag);
			while (entity != null)
			{
				yield return entity;
				entity = GameEntity.GetNextEntityWithTag(scene, entity, tag);
			}
			yield break;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00004CB1 File Offset: 0x00002EB1
		internal static IEnumerable<GameEntity> GetEntitiesWithTagExpression(Scene scene, string tagExpression)
		{
			GameEntity entity = GameEntity.GetFirstEntityWithTagExpression(scene, tagExpression);
			while (entity != null)
			{
				yield return entity;
				entity = GameEntity.GetNextEntityWithTagExpression(scene, entity, tagExpression);
			}
			yield break;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00004CC8 File Offset: 0x00002EC8
		public void SetFrame(ref MatrixFrame frame, bool isTeleportation = true)
		{
			this.SetLocalFrame(ref frame, isTeleportation);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00004CD2 File Offset: 0x00002ED2
		public void SetLocalFrame(ref MatrixFrame frame, bool isTeleportation)
		{
			EngineApplicationInterface.IGameEntity.SetLocalFrame(base.Pointer, ref frame, isTeleportation);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00004CE6 File Offset: 0x00002EE6
		public void SetClothComponentKeepState(MetaMesh metaMesh, bool state)
		{
			EngineApplicationInterface.IGameEntity.SetClothComponentKeepState(base.Pointer, metaMesh.Pointer, state);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00004CFF File Offset: 0x00002EFF
		public void SetClothComponentKeepStateOfAllMeshes(bool state)
		{
			EngineApplicationInterface.IGameEntity.SetClothComponentKeepStateOfAllMeshes(base.Pointer, state);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00004D12 File Offset: 0x00002F12
		public void SetPreviousFrameInvalid()
		{
			EngineApplicationInterface.IGameEntity.SetPreviousFrameInvalid(base.Pointer);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00004D24 File Offset: 0x00002F24
		public MatrixFrame GetFrame()
		{
			return this.GetLocalFrame();
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00004D2C File Offset: 0x00002F2C
		public void GetLocalFrame(out MatrixFrame frame)
		{
			EngineApplicationInterface.IGameEntity.GetLocalFrame(base.Pointer, out frame);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00004D40 File Offset: 0x00002F40
		public MatrixFrame GetLocalFrame()
		{
			MatrixFrame result;
			EngineApplicationInterface.IGameEntity.GetLocalFrame(base.Pointer, out result);
			return result;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00004D60 File Offset: 0x00002F60
		public MatrixFrame GetGlobalFrame()
		{
			MatrixFrame result;
			EngineApplicationInterface.IGameEntity.GetGlobalFrame(base.Pointer, out result);
			return result;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00004D80 File Offset: 0x00002F80
		public MatrixFrame GetGlobalFrameImpreciseForFixedTick()
		{
			MatrixFrame result;
			EngineApplicationInterface.IGameEntity.GetGlobalFrameImpreciseForFixedTick(base.Pointer, out result);
			return result;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00004DA0 File Offset: 0x00002FA0
		public MatrixFrame ComputePreciseGlobalFrameForFixedTickSlow()
		{
			MatrixFrame result = this.GetLocalFrame();
			WeakGameEntity parent = this.WeakEntity.Parent;
			while (parent.Parent != null)
			{
				result = parent.GetLocalFrame().TransformToParent(result);
				parent = parent.Parent;
			}
			result = parent.GetBodyWorldTransform().TransformToParent(result);
			return result;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00004E01 File Offset: 0x00003001
		public void SetGlobalFrame(in MatrixFrame frame, bool isTeleportation = true)
		{
			EngineApplicationInterface.IGameEntity.SetGlobalFrame(base.Pointer, frame, isTeleportation);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00004E18 File Offset: 0x00003018
		public MatrixFrame GetPreviousGlobalFrame()
		{
			MatrixFrame result;
			EngineApplicationInterface.IGameEntity.GetPreviousGlobalFrame(base.Pointer, out result);
			return result;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00004E38 File Offset: 0x00003038
		public MatrixFrame GetBodyWorldTransform()
		{
			MatrixFrame result;
			EngineApplicationInterface.IGameEntity.GetBodyWorldTransform(base.Pointer, out result);
			return result;
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00004E58 File Offset: 0x00003058
		public MatrixFrame GetBodyVisualWorldTransform()
		{
			MatrixFrame result;
			EngineApplicationInterface.IGameEntity.GetBodyVisualWorldTransform(base.Pointer, out result);
			return result;
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00004E78 File Offset: 0x00003078
		public void SetLocalPosition(Vec3 position)
		{
			EngineApplicationInterface.IGameEntity.SetLocalPosition(base.Pointer, position);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00004E8B File Offset: 0x0000308B
		public void UpdateTriadFrameForEditor()
		{
			EngineApplicationInterface.IGameEntity.UpdateTriadFrameForEditor(base.Pointer);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00004EA0 File Offset: 0x000030A0
		public void UpdateTriadFrameForEditorForAllChildren()
		{
			this.UpdateTriadFrameForEditor();
			List<GameEntity> list = new List<GameEntity>();
			this.GetChildrenRecursive(ref list);
			foreach (GameEntity gameEntity in list)
			{
				EngineApplicationInterface.IGameEntity.UpdateTriadFrameForEditor(gameEntity.Pointer);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x00004F0C File Offset: 0x0000310C
		// (set) Token: 0x06000760 RID: 1888 RVA: 0x00004F1E File Offset: 0x0000311E
		public EntityFlags EntityFlags
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetEntityFlags(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.IGameEntity.SetEntityFlags(base.Pointer, value);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x00004F31 File Offset: 0x00003131
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x00004F43 File Offset: 0x00003143
		public EntityVisibilityFlags EntityVisibilityFlags
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetEntityVisibilityFlags(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.IGameEntity.SetEntityVisibilityFlags(base.Pointer, value);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x00004F56 File Offset: 0x00003156
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x00004F68 File Offset: 0x00003168
		public BodyFlags BodyFlag
		{
			get
			{
				return (BodyFlags)EngineApplicationInterface.IGameEntity.GetBodyFlags(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.IGameEntity.SetBodyFlags(base.Pointer, (uint)value);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x00004F7B File Offset: 0x0000317B
		public BodyFlags PhysicsDescBodyFlag
		{
			get
			{
				return (BodyFlags)EngineApplicationInterface.IGameEntity.GetPhysicsDescBodyFlags(base.Pointer);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x00004F8D File Offset: 0x0000318D
		public float Mass
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetMass(base.Pointer);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x00004F9F File Offset: 0x0000319F
		public Vec3 CenterOfMass
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetCenterOfMass(base.Pointer);
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00004FB1 File Offset: 0x000031B1
		public PhysicsMaterial GetPhysicsMaterial()
		{
			return PhysicsMaterial.GetFromIndex(EngineApplicationInterface.IGameEntity.GetPhysicsMaterialIndex(base.Pointer));
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00004FC8 File Offset: 0x000031C8
		public void SetBodyFlags(BodyFlags bodyFlags)
		{
			this.BodyFlag = bodyFlags;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00004FD1 File Offset: 0x000031D1
		public void SetBodyFlagsRecursive(BodyFlags bodyFlags)
		{
			EngineApplicationInterface.IGameEntity.SetBodyFlagsRecursive(base.Pointer, (uint)bodyFlags);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00004FE4 File Offset: 0x000031E4
		public void AddBodyFlags(BodyFlags bodyFlags, bool applyToChildren = true)
		{
			this.BodyFlag |= bodyFlags;
			if (applyToChildren)
			{
				foreach (GameEntity gameEntity in this.GetChildren())
				{
					gameEntity.AddBodyFlags(bodyFlags, true);
				}
			}
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00005044 File Offset: 0x00003244
		public void RemoveBodyFlags(BodyFlags bodyFlags, bool applyToChildren = true)
		{
			this.BodyFlag &= ~bodyFlags;
			if (applyToChildren)
			{
				foreach (GameEntity gameEntity in this.GetChildren())
				{
					gameEntity.RemoveBodyFlags(bodyFlags, true);
				}
			}
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x000050A4 File Offset: 0x000032A4
		public Vec3 GetGlobalScale()
		{
			return EngineApplicationInterface.IGameEntity.GetGlobalScale(base.Pointer);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x000050B8 File Offset: 0x000032B8
		public Vec3 GetLocalScale()
		{
			return this.GetLocalFrame().rotation.GetScaleVector();
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x000050D8 File Offset: 0x000032D8
		public Vec3 GlobalPosition
		{
			get
			{
				return this.GetGlobalFrame().origin;
			}
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x000050E8 File Offset: 0x000032E8
		public void SetAnimationSoundActivation(bool activate)
		{
			EngineApplicationInterface.IGameEntity.SetAnimationSoundActivation(base.Pointer, activate);
			foreach (GameEntity gameEntity in this.GetChildren())
			{
				gameEntity.SetAnimationSoundActivation(activate);
			}
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00005144 File Offset: 0x00003344
		public void CopyComponentsToSkeleton()
		{
			EngineApplicationInterface.IGameEntity.CopyComponentsToSkeleton(base.Pointer);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00005156 File Offset: 0x00003356
		public void AddMeshToBone(sbyte boneIndex, Mesh mesh)
		{
			EngineApplicationInterface.IGameEntity.AddMeshToBone(base.Pointer, mesh.Pointer, boneIndex);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0000516F File Offset: 0x0000336F
		public void ActivateRagdoll()
		{
			EngineApplicationInterface.IGameEntity.ActivateRagdoll(base.Pointer);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00005181 File Offset: 0x00003381
		public void PauseSkeletonAnimation()
		{
			EngineApplicationInterface.IGameEntity.Freeze(base.Pointer, true);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00005194 File Offset: 0x00003394
		public void ResumeSkeletonAnimation()
		{
			EngineApplicationInterface.IGameEntity.Freeze(base.Pointer, false);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x000051A7 File Offset: 0x000033A7
		public bool IsSkeletonAnimationPaused()
		{
			return EngineApplicationInterface.IGameEntity.IsFrozen(base.Pointer);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x000051B9 File Offset: 0x000033B9
		public sbyte GetBoneCount()
		{
			return EngineApplicationInterface.IGameEntity.GetBoneCount(base.Pointer);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x000051CB File Offset: 0x000033CB
		public float GetWaterLevelAtPosition(Vec2 position, bool useWaterRenderer, bool checkWaterBodyEntities)
		{
			return EngineApplicationInterface.IGameEntity.GetWaterLevelAtPosition(base.Pointer, position, useWaterRenderer, checkWaterBodyEntities);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x000051E4 File Offset: 0x000033E4
		public MatrixFrame GetBoneEntitialFrameWithIndex(sbyte boneIndex)
		{
			MatrixFrame result = default(MatrixFrame);
			EngineApplicationInterface.IGameEntity.GetBoneEntitialFrameWithIndex(base.Pointer, boneIndex, ref result);
			return result;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00005210 File Offset: 0x00003410
		public MatrixFrame GetBoneEntitialFrameWithName(string boneName)
		{
			MatrixFrame result = default(MatrixFrame);
			EngineApplicationInterface.IGameEntity.GetBoneEntitialFrameWithName(base.Pointer, boneName, ref result);
			return result;
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x00005239 File Offset: 0x00003439
		public string[] Tags
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetTags(base.Pointer).Split(new char[]
				{
					' '
				});
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0000525B File Offset: 0x0000345B
		public void AddTag(string tag)
		{
			EngineApplicationInterface.IGameEntity.AddTag(base.Pointer, tag);
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0000526E File Offset: 0x0000346E
		public void RemoveTag(string tag)
		{
			EngineApplicationInterface.IGameEntity.RemoveTag(base.Pointer, tag);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00005281 File Offset: 0x00003481
		public bool HasTag(string tag)
		{
			return EngineApplicationInterface.IGameEntity.HasTag(base.Pointer, tag);
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00005294 File Offset: 0x00003494
		public void AddChild(GameEntity gameEntity, bool autoLocalizeFrame = false)
		{
			EngineApplicationInterface.IGameEntity.AddChild(base.Pointer, gameEntity.Pointer, autoLocalizeFrame);
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x000052AD File Offset: 0x000034AD
		public void RemoveChild(GameEntity childEntity, bool keepPhysics, bool keepScenePointer, bool callScriptCallbacks, int removeReason)
		{
			EngineApplicationInterface.IGameEntity.RemoveChild(base.Pointer, childEntity.Pointer, keepPhysics, keepScenePointer, callScriptCallbacks, removeReason);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x000052CB File Offset: 0x000034CB
		public void BreakPrefab()
		{
			EngineApplicationInterface.IGameEntity.BreakPrefab(base.Pointer);
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x000052DD File Offset: 0x000034DD
		public int ChildCount
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetChildCount(base.Pointer);
			}
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x000052EF File Offset: 0x000034EF
		public GameEntity GetChild(int index)
		{
			return EngineApplicationInterface.IGameEntity.GetChild(base.Pointer, index);
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x00005302 File Offset: 0x00003502
		public GameEntity Parent
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetParent(base.Pointer);
			}
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00005314 File Offset: 0x00003514
		public bool HasComplexAnimTree()
		{
			return EngineApplicationInterface.IGameEntity.HasComplexAnimTree(base.Pointer);
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x00005328 File Offset: 0x00003528
		public GameEntity Root
		{
			get
			{
				UIntPtr rootParentPointer = EngineApplicationInterface.IGameEntity.GetRootParentPointer(base.Pointer);
				if (!(rootParentPointer != UIntPtr.Zero))
				{
					return null;
				}
				return new GameEntity(rootParentPointer);
			}
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x0000535B File Offset: 0x0000355B
		public void AddMultiMesh(MetaMesh metaMesh, bool updateVisMask = true)
		{
			EngineApplicationInterface.IGameEntity.AddMultiMesh(base.Pointer, metaMesh.Pointer, updateVisMask);
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00005374 File Offset: 0x00003574
		public bool RemoveMultiMesh(MetaMesh metaMesh)
		{
			return EngineApplicationInterface.IGameEntity.RemoveMultiMesh(base.Pointer, metaMesh.Pointer);
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x0000538C File Offset: 0x0000358C
		public int MultiMeshComponentCount
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetComponentCount(base.Pointer, GameEntity.ComponentType.MetaMesh);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x0000539F File Offset: 0x0000359F
		public int ClothSimulatorComponentCount
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetComponentCount(base.Pointer, GameEntity.ComponentType.ClothSimulator);
			}
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x000053B2 File Offset: 0x000035B2
		public int GetComponentCount(GameEntity.ComponentType componentType)
		{
			return EngineApplicationInterface.IGameEntity.GetComponentCount(base.Pointer, componentType);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x000053C5 File Offset: 0x000035C5
		public void AddAllMeshesOfGameEntity(GameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.AddAllMeshesOfGameEntity(base.Pointer, gameEntity.Pointer);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x000053DD File Offset: 0x000035DD
		public void SetFrameChanged()
		{
			EngineApplicationInterface.IGameEntity.SetFrameChanged(base.Pointer);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x000053EF File Offset: 0x000035EF
		public GameEntityComponent GetComponentAtIndex(int index, GameEntity.ComponentType componentType)
		{
			return EngineApplicationInterface.IGameEntity.GetComponentAtIndex(base.Pointer, componentType, index);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00005403 File Offset: 0x00003603
		public MetaMesh GetMetaMesh(int metaMeshIndex)
		{
			return (MetaMesh)EngineApplicationInterface.IGameEntity.GetComponentAtIndex(base.Pointer, GameEntity.ComponentType.MetaMesh, metaMeshIndex);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0000541C File Offset: 0x0000361C
		public ClothSimulatorComponent GetClothSimulator(int clothSimulatorIndex)
		{
			return (ClothSimulatorComponent)EngineApplicationInterface.IGameEntity.GetComponentAtIndex(base.Pointer, GameEntity.ComponentType.ClothSimulator, clothSimulatorIndex);
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00005435 File Offset: 0x00003635
		public void SetVectorArgument(float vectorArgument0, float vectorArgument1, float vectorArgument2, float vectorArgument3)
		{
			EngineApplicationInterface.IGameEntity.SetVectorArgument(base.Pointer, vectorArgument0, vectorArgument1, vectorArgument2, vectorArgument3);
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0000544C File Offset: 0x0000364C
		public void SetMaterialForAllMeshes(Material material)
		{
			EngineApplicationInterface.IGameEntity.SetMaterialForAllMeshes(base.Pointer, material.Pointer);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00005464 File Offset: 0x00003664
		public bool AddLight(Light light)
		{
			return EngineApplicationInterface.IGameEntity.AddLight(base.Pointer, light.Pointer);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0000547C File Offset: 0x0000367C
		public Light GetLight()
		{
			return EngineApplicationInterface.IGameEntity.GetLight(base.Pointer);
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x0000548E File Offset: 0x0000368E
		public void AddParticleSystemComponent(string particleid)
		{
			EngineApplicationInterface.IGameEntity.AddParticleSystemComponent(base.Pointer, particleid);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x000054A1 File Offset: 0x000036A1
		public void RemoveAllParticleSystems()
		{
			EngineApplicationInterface.IGameEntity.RemoveAllParticleSystems(base.Pointer);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x000054B3 File Offset: 0x000036B3
		public bool CheckPointWithOrientedBoundingBox(Vec3 point)
		{
			return EngineApplicationInterface.IGameEntity.CheckPointWithOrientedBoundingBox(base.Pointer, point);
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x000054C6 File Offset: 0x000036C6
		public void PauseParticleSystem(bool doChildren)
		{
			EngineApplicationInterface.IGameEntity.PauseParticleSystem(base.Pointer, doChildren);
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x000054D9 File Offset: 0x000036D9
		public void ResumeParticleSystem(bool doChildren)
		{
			EngineApplicationInterface.IGameEntity.ResumeParticleSystem(base.Pointer, doChildren);
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x000054EC File Offset: 0x000036EC
		public void BurstEntityParticle(bool doChildren)
		{
			EngineApplicationInterface.IGameEntity.BurstEntityParticle(base.Pointer, doChildren);
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x000054FF File Offset: 0x000036FF
		public void SetRuntimeEmissionRateMultiplier(float emissionRateMultiplier)
		{
			EngineApplicationInterface.IGameEntity.SetRuntimeEmissionRateMultiplier(base.Pointer, emissionRateMultiplier);
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00005512 File Offset: 0x00003712
		public BoundingBox GetLocalBoundingBox()
		{
			return EngineApplicationInterface.IGameEntity.GetLocalBoundingBox(base.Pointer);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00005524 File Offset: 0x00003724
		public BoundingBox GetGlobalBoundingBox()
		{
			return EngineApplicationInterface.IGameEntity.GetGlobalBoundingBox(base.Pointer);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00005536 File Offset: 0x00003736
		public Vec3 GetBoundingBoxMin()
		{
			return EngineApplicationInterface.IGameEntity.GetBoundingBoxMin(base.Pointer);
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00005548 File Offset: 0x00003748
		public void SetHasCustomBoundingBoxValidationSystem(bool hasCustomBoundingBox)
		{
			EngineApplicationInterface.IGameEntity.SetHasCustomBoundingBoxValidationSystem(base.Pointer, hasCustomBoundingBox);
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0000555B File Offset: 0x0000375B
		public void ValidateBoundingBox()
		{
			EngineApplicationInterface.IGameEntity.ValidateBoundingBox(base.Pointer);
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0000556D File Offset: 0x0000376D
		public Vec3 GetBoundingBoxMax()
		{
			return EngineApplicationInterface.IGameEntity.GetBoundingBoxMax(base.Pointer);
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0000557F File Offset: 0x0000377F
		public void UpdateGlobalBounds()
		{
			EngineApplicationInterface.IGameEntity.UpdateGlobalBounds(base.Pointer);
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00005591 File Offset: 0x00003791
		public void RecomputeBoundingBox()
		{
			EngineApplicationInterface.IGameEntity.RecomputeBoundingBox(base.Pointer);
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x000055A3 File Offset: 0x000037A3
		public float GetBoundingBoxRadius()
		{
			return EngineApplicationInterface.IGameEntity.GetRadius(base.Pointer);
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x000055B5 File Offset: 0x000037B5
		public void SetBoundingboxDirty()
		{
			EngineApplicationInterface.IGameEntity.SetBoundingboxDirty(base.Pointer);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x000055C7 File Offset: 0x000037C7
		public Vec3 GlobalBoxMax
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetGlobalBoxMax(base.Pointer);
			}
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x000055DC File Offset: 0x000037DC
		public ValueTuple<Vec3, Vec3> ComputeGlobalPhysicsBoundingBoxMinMax()
		{
			MatrixFrame globalFrame = this.GetGlobalFrame();
			BoundingBox localPhysicsBoundingBox = this.GetLocalPhysicsBoundingBox(true);
			Vec3 item = globalFrame.TransformToParent(localPhysicsBoundingBox.min);
			Vec3 item2 = globalFrame.TransformToParent(localPhysicsBoundingBox.max);
			return new ValueTuple<Vec3, Vec3>(item, item2);
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0000561C File Offset: 0x0000381C
		public void SetContourColor(uint? color, bool alwaysVisible = true)
		{
			if (color != null)
			{
				EngineApplicationInterface.IGameEntity.SetAsContourEntity(base.Pointer, color.Value);
				EngineApplicationInterface.IGameEntity.SetContourState(base.Pointer, alwaysVisible);
				return;
			}
			EngineApplicationInterface.IGameEntity.DisableContour(base.Pointer);
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x0000566B File Offset: 0x0000386B
		public Vec3 GlobalBoxMin
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetGlobalBoxMin(base.Pointer);
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0000567D File Offset: 0x0000387D
		public bool GetHasFrameChanged()
		{
			return EngineApplicationInterface.IGameEntity.HasFrameChanged(base.Pointer);
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0000568F File Offset: 0x0000388F
		public Mesh GetFirstMesh()
		{
			return EngineApplicationInterface.IGameEntity.GetFirstMesh(base.Pointer);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x000056A1 File Offset: 0x000038A1
		public int GetAttachedNavmeshFaceCount()
		{
			return EngineApplicationInterface.IGameEntity.GetAttachedNavmeshFaceCount(base.Pointer);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x000056B3 File Offset: 0x000038B3
		public void GetAttachedNavmeshFaceRecords(PathFaceRecord[] faceRecords)
		{
			EngineApplicationInterface.IGameEntity.GetAttachedNavmeshFaceRecords(base.Pointer, faceRecords);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x000056C6 File Offset: 0x000038C6
		public void SetExternalReferencesUsage(bool value)
		{
			EngineApplicationInterface.IGameEntity.SetExternalReferencesUsage(base.Pointer, value);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x000056D9 File Offset: 0x000038D9
		public void SetMorphFrameOfComponents(float value)
		{
			EngineApplicationInterface.IGameEntity.SetMorphFrameOfComponents(base.Pointer, value);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000056EC File Offset: 0x000038EC
		public void AddEditDataUserToAllMeshes(bool entityComponents, bool skeletonComponents)
		{
			EngineApplicationInterface.IGameEntity.AddEditDataUserToAllMeshes(base.Pointer, entityComponents, skeletonComponents);
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00005700 File Offset: 0x00003900
		public void ReleaseEditDataUserToAllMeshes(bool entityComponents, bool skeletonComponents)
		{
			EngineApplicationInterface.IGameEntity.ReleaseEditDataUserToAllMeshes(base.Pointer, entityComponents, skeletonComponents);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00005714 File Offset: 0x00003914
		public void GetCameraParamsFromCameraScript(Camera cam, ref Vec3 dofParams)
		{
			EngineApplicationInterface.IGameEntity.GetCameraParamsFromCameraScript(base.Pointer, cam.Pointer, ref dofParams);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x0000572D File Offset: 0x0000392D
		public void GetMeshBendedFrame(MatrixFrame worldSpacePosition, ref MatrixFrame output)
		{
			EngineApplicationInterface.IGameEntity.GetMeshBendedPosition(base.Pointer, ref worldSpacePosition, ref output);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00005742 File Offset: 0x00003942
		public void ComputeTrajectoryVolume(float missileSpeed, float verticalAngleMaxInDegrees, float verticalAngleMinInDegrees, float horizontalAngleRangeInDegrees, float airFrictionConstant)
		{
			EngineApplicationInterface.IGameEntity.ComputeTrajectoryVolume(base.Pointer, missileSpeed, verticalAngleMaxInDegrees, verticalAngleMinInDegrees, horizontalAngleRangeInDegrees, airFrictionConstant);
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0000575B File Offset: 0x0000395B
		public void SetAnimTreeChannelParameterForceUpdate(float phase, int channelNo)
		{
			EngineApplicationInterface.IGameEntity.SetAnimTreeChannelParameter(base.Pointer, phase, channelNo);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0000576F File Offset: 0x0000396F
		public void ChangeMetaMeshOrRemoveItIfNotExists(MetaMesh entityMetaMesh, MetaMesh newMetaMesh)
		{
			EngineApplicationInterface.IGameEntity.ChangeMetaMeshOrRemoveItIfNotExists(base.Pointer, (entityMetaMesh != null) ? entityMetaMesh.Pointer : UIntPtr.Zero, (newMetaMesh != null) ? newMetaMesh.Pointer : UIntPtr.Zero);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x000057AD File Offset: 0x000039AD
		public void SetUpdateValidtyOnFrameChangedOfFacesWithId(int faceGroupId, bool updateValidity)
		{
			EngineApplicationInterface.IGameEntity.SetUpdateValidityOnFrameChangedOfFacesWithId(base.Pointer, faceGroupId, updateValidity);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x000057C1 File Offset: 0x000039C1
		public void AttachNavigationMeshFaces(int faceGroupId, bool isConnected, bool isBlocker = false, bool autoLocalize = false, bool finalizeBlockerConvexHullComputation = false, bool updateEntityFrame = true)
		{
			EngineApplicationInterface.IGameEntity.AttachNavigationMeshFaces(base.Pointer, faceGroupId, isConnected, isBlocker, autoLocalize, finalizeBlockerConvexHullComputation, updateEntityFrame);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x000057DC File Offset: 0x000039DC
		public void DetachAllAttachedNavigationMeshFaces()
		{
			EngineApplicationInterface.IGameEntity.DetachAllAttachedNavigationMeshFaces(base.Pointer);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x000057EE File Offset: 0x000039EE
		public void UpdateAttachedNavigationMeshFaces()
		{
			EngineApplicationInterface.IGameEntity.UpdateAttachedNavigationMeshFaces(base.Pointer);
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00005800 File Offset: 0x00003A00
		public void RemoveSkeleton()
		{
			this.Skeleton = null;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x00005809 File Offset: 0x00003A09
		// (set) Token: 0x060007BD RID: 1981 RVA: 0x0000581B File Offset: 0x00003A1B
		public Skeleton Skeleton
		{
			get
			{
				return EngineApplicationInterface.IGameEntity.GetSkeleton(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.IGameEntity.SetSkeleton(base.Pointer, (value != null) ? value.Pointer : UIntPtr.Zero);
			}
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0000583D File Offset: 0x00003A3D
		public void RemoveAllChildren()
		{
			EngineApplicationInterface.IGameEntity.RemoveAllChildren(base.Pointer);
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0000584F File Offset: 0x00003A4F
		public IEnumerable<GameEntity> GetChildren()
		{
			int count = this.ChildCount;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				yield return this.GetChild(i);
				num = i;
			}
			yield break;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0000585F File Offset: 0x00003A5F
		public IEnumerable<GameEntity> GetEntityAndChildren()
		{
			yield return this;
			int count = this.ChildCount;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				yield return this.GetChild(i);
				num = i;
			}
			yield break;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00005870 File Offset: 0x00003A70
		public void GetChildrenRecursive(ref List<GameEntity> children)
		{
			int childCount = this.ChildCount;
			for (int i = 0; i < childCount; i++)
			{
				GameEntity child = this.GetChild(i);
				children.Add(child);
				child.GetChildrenRecursive(ref children);
			}
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x000058A8 File Offset: 0x00003AA8
		public void GetChildrenWithTagRecursive(List<GameEntity> children, string tag)
		{
			int childCount = this.ChildCount;
			for (int i = 0; i < childCount; i++)
			{
				GameEntity child = this.GetChild(i);
				if (child.HasTag(tag))
				{
					children.Add(child);
				}
				child.GetChildrenWithTagRecursive(children, tag);
			}
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x000058E8 File Offset: 0x00003AE8
		public bool IsSelectedOnEditor()
		{
			return EngineApplicationInterface.IGameEntity.IsEntitySelectedOnEditor(base.Pointer);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x000058FA File Offset: 0x00003AFA
		public void SelectEntityOnEditor()
		{
			EngineApplicationInterface.IGameEntity.SelectEntityOnEditor(base.Pointer);
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0000590C File Offset: 0x00003B0C
		public void DeselectEntityOnEditor()
		{
			EngineApplicationInterface.IGameEntity.DeselectEntityOnEditor(base.Pointer);
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0000591E File Offset: 0x00003B1E
		public void SetAsPredisplayEntity()
		{
			EngineApplicationInterface.IGameEntity.SetAsPredisplayEntity(base.Pointer);
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00005930 File Offset: 0x00003B30
		public void RemoveFromPredisplayEntity()
		{
			EngineApplicationInterface.IGameEntity.RemoveFromPredisplayEntity(base.Pointer);
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00005942 File Offset: 0x00003B42
		public void SetNativeScriptComponentVariable(string className, string fieldName, ref ScriptComponentFieldHolder data, RglScriptFieldType variableType)
		{
			EngineApplicationInterface.IGameEntity.SetNativeScriptComponentVariable(base.Pointer, className, fieldName, ref data, variableType);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00005959 File Offset: 0x00003B59
		public void SetManualGlobalBoundingBox(Vec3 boundingBoxStartGlobal, Vec3 boundingBoxEndGlobal)
		{
			EngineApplicationInterface.IGameEntity.SetManualGlobalBoundingBox(base.Pointer, boundingBoxStartGlobal, boundingBoxEndGlobal);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0000596D File Offset: 0x00003B6D
		public bool RayHitEntity(Vec3 rayOrigin, Vec3 rayDirection, float maxLength, ref float resultLength)
		{
			return EngineApplicationInterface.IGameEntity.RayHitEntity(base.Pointer, rayOrigin, rayDirection, maxLength, ref resultLength);
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00005986 File Offset: 0x00003B86
		public bool RayHitEntityWithNormal(Vec3 rayOrigin, Vec3 rayDirection, float maxLength, ref Vec3 resultNormal, ref float resultLength)
		{
			return EngineApplicationInterface.IGameEntity.RayHitEntityWithNormal(base.Pointer, rayOrigin, rayDirection, maxLength, ref resultNormal, ref resultLength);
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x000059A1 File Offset: 0x00003BA1
		public void GetNativeScriptComponentVariable(string className, string fieldName, ref ScriptComponentFieldHolder data, RglScriptFieldType variableType)
		{
			EngineApplicationInterface.IGameEntity.GetNativeScriptComponentVariable(base.Pointer, className, fieldName, ref data, variableType);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x000059B8 File Offset: 0x00003BB8
		public void SetCustomClipPlane(Vec3 clipPosition, Vec3 clipNormal, bool setForChildren)
		{
			EngineApplicationInterface.IGameEntity.SetCustomClipPlane(base.Pointer, clipPosition, clipNormal, setForChildren);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x000059CD File Offset: 0x00003BCD
		public float GetBoundingBoxLongestHalfDimension()
		{
			return BoundingBox.GetLongestHalfDimensionOfBoundingBox(this.GetLocalBoundingBox());
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x000059DC File Offset: 0x00003BDC
		public BoundingBox ComputeBoundingBoxFromLongestHalfDimension(float longestHalfDimensionCoefficient)
		{
			BoundingBox localBoundingBox = this.GetLocalBoundingBox();
			BoundingBox result = default(BoundingBox);
			float num = this.GetBoundingBoxLongestHalfDimension() * longestHalfDimensionCoefficient;
			Vec3 v = new Vec3(num, num, num, -1f);
			result.min = localBoundingBox.center - v;
			result.max = localBoundingBox.center + v;
			result.RecomputeRadius();
			return result;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00005A40 File Offset: 0x00003C40
		public BoundingBox ComputeBoundingBoxIncludeChildren()
		{
			BoundingBox result = default(BoundingBox);
			result.BeginRelaxation();
			foreach (GameEntity gameEntity in this.GetChildren())
			{
				gameEntity.ValidateBoundingBox();
				BoundingBox localBoundingBox = gameEntity.GetLocalBoundingBox();
				result.RelaxWithChildBoundingBox(localBoundingBox, gameEntity.GetLocalFrame());
			}
			result.RecomputeRadius();
			return result;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00005AB8 File Offset: 0x00003CB8
		public void SetManualLocalBoundingBox(in BoundingBox boundingBox)
		{
			EngineApplicationInterface.IGameEntity.SetManualLocalBoundingBox(base.Pointer, boundingBox);
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00005ACB File Offset: 0x00003CCB
		public void RelaxLocalBoundingBox(in BoundingBox boundingBox)
		{
			EngineApplicationInterface.IGameEntity.RelaxLocalBoundingBox(base.Pointer, boundingBox);
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00005ADE File Offset: 0x00003CDE
		public void SetCullMode(MBMeshCullingMode cullMode)
		{
			EngineApplicationInterface.IGameEntity.SetCullMode(base.Pointer, cullMode);
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00005AF4 File Offset: 0x00003CF4
		public GameEntity GetFirstChildEntityWithTagRecursive(string tag)
		{
			UIntPtr firstChildWithTagRecursive = EngineApplicationInterface.IGameEntity.GetFirstChildWithTagRecursive(base.Pointer, tag);
			if (firstChildWithTagRecursive != UIntPtr.Zero)
			{
				return new GameEntity(firstChildWithTagRecursive);
			}
			return null;
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00005B28 File Offset: 0x00003D28
		public override bool Equals(object obj)
		{
			GameEntity gameEntity = (GameEntity)obj;
			return ((gameEntity != null) ? gameEntity.Pointer : UIntPtr.Zero) == ((this != null) ? base.Pointer : UIntPtr.Zero);
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00005B58 File Offset: 0x00003D58
		public override int GetHashCode()
		{
			return base.Pointer.GetHashCode();
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00005B73 File Offset: 0x00003D73
		public static bool operator ==(GameEntity gameEntity, WeakGameEntity weakGameEntity)
		{
			return weakGameEntity.Pointer == ((gameEntity != null) ? gameEntity.Pointer : UIntPtr.Zero);
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00005B91 File Offset: 0x00003D91
		public static bool operator !=(GameEntity gameEntity, WeakGameEntity weakGameEntity)
		{
			return weakGameEntity.Pointer != ((gameEntity != null) ? gameEntity.Pointer : UIntPtr.Zero);
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00005BAF File Offset: 0x00003DAF
		public void SetDoNotCheckVisibility(bool value)
		{
			EngineApplicationInterface.IGameEntity.SetDoNotCheckVisibility(base.Pointer, value);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00005BC2 File Offset: 0x00003DC2
		public static bool operator !=(GameEntity gameEntity1, GameEntity gameEntity2)
		{
			return ((gameEntity1 != null) ? gameEntity1.Pointer : UIntPtr.Zero) != ((gameEntity2 != null) ? gameEntity2.Pointer : UIntPtr.Zero);
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00005BE9 File Offset: 0x00003DE9
		public static bool operator ==(GameEntity gameEntity1, GameEntity gameEntity2)
		{
			return ((gameEntity1 != null) ? gameEntity1.Pointer : UIntPtr.Zero) == ((gameEntity2 != null) ? gameEntity2.Pointer : UIntPtr.Zero);
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00005C10 File Offset: 0x00003E10
		public void SetBoneFrameToAllMeshes(int boneIndex, in MatrixFrame frame)
		{
			EngineApplicationInterface.IGameEntity.SetBoneFrameToAllMeshes(base.Pointer, boneIndex, frame);
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00005C24 File Offset: 0x00003E24
		public Vec2 GetGlobalWindStrengthVectorOfScene()
		{
			return EngineApplicationInterface.IGameEntity.GetGlobalWindStrengthVectorOfScene(base.Pointer);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00005C36 File Offset: 0x00003E36
		public Vec2 GetGlobalWindVelocityOfScene()
		{
			return EngineApplicationInterface.IGameEntity.GetGlobalWindVelocityOfScene(base.Pointer);
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00005C48 File Offset: 0x00003E48
		public Vec3 GetLastFinalRenderCameraPositionOfScene()
		{
			return EngineApplicationInterface.IGameEntity.GetLastFinalRenderCameraPositionOfScene(base.Pointer);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00005C5A File Offset: 0x00003E5A
		public void SetForceDecalsToRender(bool value)
		{
			EngineApplicationInterface.IGameEntity.SetForceDecalsToRender(base.Pointer, value);
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00005C6D File Offset: 0x00003E6D
		public void SetForceNotAffectedBySeason(bool value)
		{
			EngineApplicationInterface.IGameEntity.SetForceNotAffectedBySeason(base.Pointer, value);
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00005C80 File Offset: 0x00003E80
		public bool CheckIsPrefabLinkRootPrefab(int depth)
		{
			return EngineApplicationInterface.IGameEntity.CheckIsPrefabLinkRootPrefab(base.Pointer, depth);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00005C93 File Offset: 0x00003E93
		public void SetupAdditionalBoneBufferForMeshes(int boneCount)
		{
			EngineApplicationInterface.IGameEntity.SetupAdditionalBoneBufferForMeshes(base.Pointer, boneCount);
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00005CA6 File Offset: 0x00003EA6
		public static UIntPtr CreatePhysxCookingInstance()
		{
			return EngineApplicationInterface.IGameEntity.CreatePhysxCookingInstance();
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00005CB2 File Offset: 0x00003EB2
		public static void DeletePhysxCookingInstance(UIntPtr pointer)
		{
			EngineApplicationInterface.IGameEntity.DeletePhysxCookingInstance(pointer);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00005CBF File Offset: 0x00003EBF
		public void DeleteEmptyShape(UIntPtr shape1, UIntPtr shape2)
		{
			EngineApplicationInterface.IGameEntity.DeleteEmptyShape(base.Pointer, shape1, shape2);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00005CD3 File Offset: 0x00003ED3
		public UIntPtr CreateEmptyPhysxShape(bool isVariable, int physxMaterialIndex)
		{
			return EngineApplicationInterface.IGameEntity.CreateEmptyPhysxShape(base.Pointer, isVariable, physxMaterialIndex);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00005CE7 File Offset: 0x00003EE7
		public void SwapPhysxShapeInEntity(UIntPtr oldShape, UIntPtr newShape, bool isVariable)
		{
			EngineApplicationInterface.IGameEntity.SwapPhysxShapeInEntity(base.Pointer, oldShape, newShape, isVariable);
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00005CFC File Offset: 0x00003EFC
		public static void CookTrianglePhysxMesh(UIntPtr cookingInstancePointer, UIntPtr shapePointer, UIntPtr quadPinnedPointer, int physicsMaterial, int numberOfVertices, UIntPtr indicesPinnedPointer, int numberOfIndices)
		{
			EngineApplicationInterface.IGameEntity.CookTrianglePhysxMesh(cookingInstancePointer, shapePointer, quadPinnedPointer, physicsMaterial, numberOfVertices, indicesPinnedPointer, numberOfIndices);
		}

		// Token: 0x020000B3 RID: 179
		[EngineStruct("rglEntity_component_type", true, "rgl_ecomp", false)]
		public enum ComponentType : uint
		{
			// Token: 0x0400035D RID: 861
			MetaMesh,
			// Token: 0x0400035E RID: 862
			Light,
			// Token: 0x0400035F RID: 863
			CompositeComponent,
			// Token: 0x04000360 RID: 864
			ClothSimulator,
			// Token: 0x04000361 RID: 865
			ParticleSystemInstanced,
			// Token: 0x04000362 RID: 866
			TownIcon,
			// Token: 0x04000363 RID: 867
			CustomType1,
			// Token: 0x04000364 RID: 868
			Decal
		}

		// Token: 0x020000B4 RID: 180
		[EngineStruct("rglEntity::Mobility", false, null)]
		public enum Mobility : sbyte
		{
			// Token: 0x04000366 RID: 870
			Stationary,
			// Token: 0x04000367 RID: 871
			Dynamic,
			// Token: 0x04000368 RID: 872
			DynamicForced
		}

		// Token: 0x020000B5 RID: 181
		[Flags]
		public enum UpgradeLevelMask
		{
			// Token: 0x0400036A RID: 874
			None = 0,
			// Token: 0x0400036B RID: 875
			Level0 = 1,
			// Token: 0x0400036C RID: 876
			Level1 = 2,
			// Token: 0x0400036D RID: 877
			Level2 = 4,
			// Token: 0x0400036E RID: 878
			Level3 = 8,
			// Token: 0x0400036F RID: 879
			LevelAll = 15
		}
	}
}
