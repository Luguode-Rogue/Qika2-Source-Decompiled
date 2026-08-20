using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000140 RID: 320
	public static class MBExtensions
	{
		// Token: 0x06000FE3 RID: 4067 RVA: 0x0002C2E4 File Offset: 0x0002A4E4
		private static Vec2 GetGlobalOrganicDirectionAux(ColumnFormation columnFormation, int depthCount = -1)
		{
			IEnumerable<Agent> unitsAtVanguardFile = columnFormation.GetUnitsAtVanguardFile<Agent>();
			Vec2 vec = Vec2.Zero;
			int num = 0;
			Agent agent = null;
			foreach (Agent agent2 in unitsAtVanguardFile)
			{
				if (agent != null)
				{
					Vec2 v = (agent.Position - agent2.Position).AsVec2.Normalized();
					vec += v;
					num++;
				}
				agent = agent2;
				if (depthCount > 0 && num >= depthCount)
				{
					break;
				}
			}
			if (num == 0)
			{
				return Vec2.Invalid;
			}
			return vec * (1f / (float)num);
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0002C390 File Offset: 0x0002A590
		public static Vec2 GetGlobalOrganicDirection(this ColumnFormation columnFormation)
		{
			return MBExtensions.GetGlobalOrganicDirectionAux(columnFormation, -1);
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0002C399 File Offset: 0x0002A599
		public static Vec2 GetGlobalHeadDirection(this ColumnFormation columnFormation)
		{
			return MBExtensions.GetGlobalOrganicDirectionAux(columnFormation, 3);
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x0002C3A2 File Offset: 0x0002A5A2
		public static IEnumerable<T> FindAllWithType<T>(this IEnumerable<GameEntity> entities) where T : ScriptComponentBehavior
		{
			return entities.SelectMany((GameEntity e) => e.GetScriptComponents<T>());
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x0002C3CC File Offset: 0x0002A5CC
		public static IEnumerable<T> FindAllWithType<T>(this IEnumerable<MissionObject> missionObjects) where T : MissionObject
		{
			return from e in missionObjects
			where e != null && e is T
			select e as T;
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x0002C424 File Offset: 0x0002A624
		public static List<GameEntity> FindAllWithCompatibleType(this IEnumerable<GameEntity> sceneProps, params Type[] types)
		{
			List<GameEntity> list = new List<GameEntity>();
			foreach (GameEntity gameEntity in sceneProps)
			{
				foreach (ScriptComponentBehavior scriptComponentBehavior in gameEntity.GetScriptComponents())
				{
					Type type = scriptComponentBehavior.GetType();
					for (int i = 0; i < types.Length; i++)
					{
						if (types[i].IsAssignableFrom(type))
						{
							list.Add(gameEntity);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x0002C4D4 File Offset: 0x0002A6D4
		public static List<MissionObject> FindAllWithCompatibleType(this IEnumerable<MissionObject> missionObjects, params Type[] types)
		{
			List<MissionObject> list = new List<MissionObject>();
			foreach (MissionObject missionObject in missionObjects)
			{
				if (missionObject != null)
				{
					Type type = missionObject.GetType();
					for (int i = 0; i < types.Length; i++)
					{
						if (types[i].IsAssignableFrom(type))
						{
							list.Add(missionObject);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x0002C550 File Offset: 0x0002A750
		private static void CollectScriptComponentsIncludingChildrenAux<T>(GameEntity entity, MBList<T> list) where T : ScriptComponentBehavior
		{
			IEnumerable<T> scriptComponents = entity.GetScriptComponents<T>();
			list.AddRange(scriptComponents);
			foreach (GameEntity entity2 in entity.GetChildren())
			{
				MBExtensions.CollectScriptComponentsIncludingChildrenAux<T>(entity2, list);
			}
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0002C5AC File Offset: 0x0002A7AC
		private static void CollectScriptComponentsIncludingChildrenAux<T>(WeakGameEntity entity, MBList<T> list) where T : ScriptComponentBehavior
		{
			list.AddRange(entity.GetScriptComponents<T>());
			foreach (WeakGameEntity entity2 in entity.GetChildren())
			{
				MBExtensions.CollectScriptComponentsIncludingChildrenAux<T>(entity2, list);
			}
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x0002C608 File Offset: 0x0002A808
		public static MBList<T> CollectScriptComponentsIncludingChildrenRecursive<T>(this GameEntity entity) where T : ScriptComponentBehavior
		{
			MBList<T> mblist = new MBList<T>();
			MBExtensions.CollectScriptComponentsIncludingChildrenAux<T>(entity, mblist);
			return mblist;
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x0002C624 File Offset: 0x0002A824
		public static MBList<T> CollectScriptComponentsIncludingChildrenRecursive<T>(this WeakGameEntity entity) where T : ScriptComponentBehavior
		{
			MBList<T> mblist = new MBList<T>();
			MBExtensions.CollectScriptComponentsIncludingChildrenAux<T>(entity, mblist);
			return mblist;
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x0002C640 File Offset: 0x0002A840
		public static List<T> CollectScriptComponentsWithTagIncludingChildrenRecursive<T>(this GameEntity entity, string tag) where T : ScriptComponentBehavior
		{
			List<T> list = new List<T>();
			foreach (GameEntity gameEntity in entity.GetChildren())
			{
				if (gameEntity.HasTag(tag))
				{
					IEnumerable<T> scriptComponents = gameEntity.GetScriptComponents<T>();
					list.AddRange(scriptComponents);
				}
				if (gameEntity.ChildCount > 0)
				{
					list.AddRange(gameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(tag));
				}
			}
			return list;
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0002C6BC File Offset: 0x0002A8BC
		public static List<T> CollectScriptComponentsWithTagIncludingChildrenRecursive<T>(this WeakGameEntity entity, string tag) where T : ScriptComponentBehavior
		{
			List<T> list = new List<T>();
			foreach (WeakGameEntity entity2 in entity.GetChildren())
			{
				if (entity2.HasTag(tag))
				{
					list.AddRange(entity2.GetScriptComponents<T>());
				}
				if (entity2.ChildCount > 0)
				{
					list.AddRange(entity2.CollectScriptComponentsWithTagIncludingChildrenRecursive(tag));
				}
			}
			return list;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0002C738 File Offset: 0x0002A938
		public static List<GameEntity> CollectChildrenEntitiesWithTag(this GameEntity entity, string tag)
		{
			List<GameEntity> list = new List<GameEntity>();
			foreach (GameEntity gameEntity in entity.GetChildren())
			{
				if (gameEntity.HasTag(tag))
				{
					list.Add(gameEntity);
				}
				if (gameEntity.ChildCount > 0)
				{
					list.AddRange(gameEntity.CollectChildrenEntitiesWithTag(tag));
				}
			}
			return list;
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0002C7AC File Offset: 0x0002A9AC
		public static List<WeakGameEntity> CollectChildrenEntitiesWithTag(this WeakGameEntity entity, string tag)
		{
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			foreach (WeakGameEntity weakGameEntity in entity.GetChildren())
			{
				if (weakGameEntity.HasTag(tag))
				{
					list.Add(weakGameEntity);
				}
				if (weakGameEntity.ChildCount > 0)
				{
					list.AddRange(weakGameEntity.CollectChildrenEntitiesWithTag(tag));
				}
			}
			return list;
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0002C824 File Offset: 0x0002AA24
		public static WeakGameEntity GetFirstChildEntityWithName(this WeakGameEntity entity, string name)
		{
			foreach (WeakGameEntity result in entity.GetChildren())
			{
				if (result.Name == name)
				{
					return result;
				}
			}
			return WeakGameEntity.Invalid;
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0002C888 File Offset: 0x0002AA88
		public static T GetFirstScriptInFamilyDescending<T>(this GameEntity entity) where T : ScriptComponentBehavior
		{
			T t = entity.GetFirstScriptOfType<T>();
			if (t != null)
			{
				return t;
			}
			foreach (GameEntity entity2 in entity.GetChildren())
			{
				t = entity2.GetFirstScriptInFamilyDescending<T>();
				if (t != null)
				{
					return t;
				}
			}
			return default(T);
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0002C8FC File Offset: 0x0002AAFC
		public static T GetFirstScriptInFamilyDescending<T>(this WeakGameEntity entity) where T : ScriptComponentBehavior
		{
			T t = entity.GetFirstScriptOfType<T>();
			if (t != null)
			{
				return t;
			}
			foreach (WeakGameEntity entity2 in entity.GetChildren())
			{
				t = entity2.GetFirstScriptInFamilyDescending<T>();
				if (t != null)
				{
					return t;
				}
			}
			return default(T);
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0002C974 File Offset: 0x0002AB74
		public static TSource ElementAtOrValue<TSource>(this IEnumerable<TSource> source, int index, TSource value)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (index >= 0)
			{
				IList<TSource> list = source as IList<TSource>;
				if (list == null)
				{
					using (IEnumerator<TSource> enumerator = source.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (index == 0)
							{
								return enumerator.Current;
							}
							index--;
						}
					}
					return value;
				}
				if (index < list.Count)
				{
					return list[index];
				}
			}
			return value;
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0002C9F0 File Offset: 0x0002ABF0
		public static bool IsOpponentOf(this BattleSideEnum s, BattleSideEnum side)
		{
			return (s == BattleSideEnum.Attacker && side == BattleSideEnum.Defender) || (s == BattleSideEnum.Defender && side == BattleSideEnum.Attacker);
		}
	}
}
