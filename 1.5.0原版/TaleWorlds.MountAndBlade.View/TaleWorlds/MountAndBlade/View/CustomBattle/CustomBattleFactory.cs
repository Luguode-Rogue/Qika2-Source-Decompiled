using System;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.View.CustomBattle
{
	// Token: 0x020000A9 RID: 169
	public static class CustomBattleFactory
	{
		// Token: 0x060005DF RID: 1503 RVA: 0x0002A488 File Offset: 0x00028688
		public static void RegisterProvider<T>() where T : ICustomBattleProvider, new()
		{
			Type typeFromHandle = typeof(T);
			for (int i = 0; i < CustomBattleFactory._providers.Count; i++)
			{
				if (CustomBattleFactory._providers[i].GetType() == typeFromHandle)
				{
					Debug.FailedAssert("Custom battle provider was already registered: " + typeFromHandle.Name, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.View\\CustomBattle\\CustomBattleFactory.cs", "RegisterProvider", 18);
					return;
				}
			}
			if (typeFromHandle.Name.ToLowerInvariant().Contains("naval"))
			{
				CustomBattleFactory._providers.Insert(0, typeFromHandle);
				return;
			}
			CustomBattleFactory._providers.Add(typeFromHandle);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0002A51E File Offset: 0x0002871E
		public static void StartCustomBattleWithProvider<T>() where T : ICustomBattleProvider, new()
		{
			(Activator.CreateInstance(typeof(T)) as ICustomBattleProvider).StartCustomBattle();
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0002A539 File Offset: 0x00028739
		public static void StartCustomBattle()
		{
			if (CustomBattleFactory._providers.Count > 0)
			{
				(Activator.CreateInstance(CustomBattleFactory._providers[0]) as ICustomBattleProvider).StartCustomBattle();
			}
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0002A562 File Offset: 0x00028762
		public static int GetProviderCount()
		{
			return CustomBattleFactory._providers.Count;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0002A570 File Offset: 0x00028770
		public static List<ICustomBattleProvider> CollectProviders()
		{
			List<ICustomBattleProvider> list = new List<ICustomBattleProvider>();
			for (int i = 0; i < CustomBattleFactory._providers.Count; i++)
			{
				ICustomBattleProvider item = Activator.CreateInstance(CustomBattleFactory._providers[i]) as ICustomBattleProvider;
				list.Add(item);
			}
			return list;
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0002A5B8 File Offset: 0x000287B8
		public static ICustomBattleProvider CollectNextProvider(Type currentProviderType)
		{
			int index = (CustomBattleFactory._providers.IndexOf(currentProviderType) + 1) % CustomBattleFactory._providers.Count;
			return Activator.CreateInstance(CustomBattleFactory._providers[index]) as ICustomBattleProvider;
		}

		// Token: 0x0400033E RID: 830
		private static readonly List<Type> _providers = new List<Type>();
	}
}
