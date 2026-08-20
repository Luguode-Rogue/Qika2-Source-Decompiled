using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x0200005F RID: 95
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public class HasTableauCache : Attribute
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x00008C6C File Offset: 0x00006E6C
		// (set) Token: 0x06000967 RID: 2407 RVA: 0x00008C74 File Offset: 0x00006E74
		public Type TableauCacheType { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x00008C7D File Offset: 0x00006E7D
		// (set) Token: 0x06000969 RID: 2409 RVA: 0x00008C85 File Offset: 0x00006E85
		public Type MaterialCacheIDGetType { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x00008C8E File Offset: 0x00006E8E
		// (set) Token: 0x0600096B RID: 2411 RVA: 0x00008C95 File Offset: 0x00006E95
		internal static Dictionary<Type, MaterialCacheIDGetMethodDelegate> TableauCacheTypes { get; private set; }

		// Token: 0x0600096C RID: 2412 RVA: 0x00008C9D File Offset: 0x00006E9D
		public HasTableauCache(Type tableauCacheType, Type materialCacheIDGetType)
		{
			this.TableauCacheType = tableauCacheType;
			this.MaterialCacheIDGetType = materialCacheIDGetType;
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x00008CB4 File Offset: 0x00006EB4
		public static void CollectTableauCacheTypes()
		{
			HasTableauCache.TableauCacheTypes = new Dictionary<Type, MaterialCacheIDGetMethodDelegate>();
			HasTableauCache.CollectTableauCacheTypesFrom(typeof(HasTableauCache).Assembly);
			Assembly[] referencingAssembliesSafe = typeof(HasTableauCache).Assembly.GetReferencingAssembliesSafe(null);
			for (int i = 0; i < referencingAssembliesSafe.Length; i++)
			{
				HasTableauCache.CollectTableauCacheTypesFrom(referencingAssembliesSafe[i]);
			}
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x00008D0C File Offset: 0x00006F0C
		private static void CollectTableauCacheTypesFrom(Assembly assembly)
		{
			object[] customAttributesSafe = assembly.GetCustomAttributesSafe(typeof(HasTableauCache), true);
			if (customAttributesSafe.Length != 0)
			{
				foreach (HasTableauCache hasTableauCache in customAttributesSafe)
				{
					MethodInfo method = hasTableauCache.MaterialCacheIDGetType.GetMethod("GetMaterialCacheID", BindingFlags.Static | BindingFlags.Public);
					MaterialCacheIDGetMethodDelegate value = (MaterialCacheIDGetMethodDelegate)Delegate.CreateDelegate(typeof(MaterialCacheIDGetMethodDelegate), method);
					HasTableauCache.TableauCacheTypes.Add(hasTableauCache.TableauCacheType, value);
				}
			}
		}
	}
}
