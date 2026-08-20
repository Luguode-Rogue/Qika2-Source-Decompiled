using System;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Missions.NameMarker
{
	// Token: 0x0200002F RID: 47
	public static class MissionNameMarkerFactory
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060003C9 RID: 969 RVA: 0x00010358 File Offset: 0x0000E558
		// (remove) Token: 0x060003CA RID: 970 RVA: 0x0001038C File Offset: 0x0000E58C
		public static event Action OnProvidersChanged;

		// Token: 0x060003CC RID: 972 RVA: 0x000103F4 File Offset: 0x0000E5F4
		public static MissionNameMarkerFactory.INameMarkerProviderContext PushContext(string name, bool addDefaultProviders)
		{
			MissionNameMarkerFactory.NameMarkerProviderContext nameMarkerProviderContext = new MissionNameMarkerFactory.NameMarkerProviderContext(false, name, new Action(MissionNameMarkerFactory.FireProvidersChangedEvent));
			if (addDefaultProviders)
			{
				MissionNameMarkerFactory.NameMarkerProviderContext nameMarkerProviderContext2 = MissionNameMarkerFactory.DefaultContext as MissionNameMarkerFactory.NameMarkerProviderContext;
				for (int i = 0; i < nameMarkerProviderContext2.ProviderTypes.Count; i++)
				{
					nameMarkerProviderContext.AddProvider(nameMarkerProviderContext2.ProviderTypes[i]);
				}
			}
			MissionNameMarkerFactory._registeredContexts.Add(nameMarkerProviderContext);
			return nameMarkerProviderContext;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00010458 File Offset: 0x0000E658
		public static void PopContext(string contextId)
		{
			for (int i = 0; i < MissionNameMarkerFactory._registeredContexts.Count; i++)
			{
				if (MissionNameMarkerFactory._registeredContexts[i].Id == contextId)
				{
					MissionNameMarkerFactory.PopContext(MissionNameMarkerFactory._registeredContexts[i]);
					return;
				}
			}
			Debug.FailedAssert("Trying to pop a name marker context that was not pushed: " + contextId, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.ViewModelCollection\\Missions\\NameMarker\\MissionNameMarkerFactory.cs", "PopContext", 54);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000104BF File Offset: 0x0000E6BF
		public static void PopContext(MissionNameMarkerFactory.INameMarkerProviderContext context)
		{
			if (context.IsDefaultContext)
			{
				Debug.FailedAssert("Default name marker context cannot be removed", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.ViewModelCollection\\Missions\\NameMarker\\MissionNameMarkerFactory.cs", "PopContext", 61);
				return;
			}
			MissionNameMarkerFactory._registeredContexts.Remove(context);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x000104EC File Offset: 0x0000E6EC
		private static void FireProvidersChangedEvent()
		{
			Action onProvidersChanged = MissionNameMarkerFactory.OnProvidersChanged;
			if (onProvidersChanged == null)
			{
				return;
			}
			onProvidersChanged();
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00010500 File Offset: 0x0000E700
		public static List<MissionNameMarkerProvider> CollectProviders()
		{
			List<MissionNameMarkerProvider> list = new List<MissionNameMarkerProvider>();
			MissionNameMarkerFactory.NameMarkerProviderContext nameMarkerProviderContext = MissionNameMarkerFactory._registeredContexts[MissionNameMarkerFactory._registeredContexts.Count - 1] as MissionNameMarkerFactory.NameMarkerProviderContext;
			for (int i = 0; i < nameMarkerProviderContext.ProviderTypes.Count; i++)
			{
				MissionNameMarkerProvider item = Activator.CreateInstance(nameMarkerProviderContext.ProviderTypes[i]) as MissionNameMarkerProvider;
				list.Add(item);
			}
			return list;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00010564 File Offset: 0x0000E764
		public static void UpdateProviders(MissionNameMarkerProvider[] existingProviders, out List<MissionNameMarkerProvider> addedProviders, out List<MissionNameMarkerProvider> removedProviders)
		{
			addedProviders = new List<MissionNameMarkerProvider>();
			removedProviders = new List<MissionNameMarkerProvider>();
			MissionNameMarkerFactory.NameMarkerProviderContext nameMarkerProviderContext = MissionNameMarkerFactory._registeredContexts[MissionNameMarkerFactory._registeredContexts.Count - 1] as MissionNameMarkerFactory.NameMarkerProviderContext;
			for (int i = 0; i < existingProviders.Length; i++)
			{
				bool flag = true;
				MissionNameMarkerProvider missionNameMarkerProvider = existingProviders[i];
				for (int j = 0; j < nameMarkerProviderContext.ProviderTypes.Count; j++)
				{
					Type right = nameMarkerProviderContext.ProviderTypes[j];
					if (missionNameMarkerProvider.GetType() == right)
					{
						flag = false;
					}
				}
				if (flag)
				{
					removedProviders.Add(missionNameMarkerProvider);
				}
			}
			for (int k = 0; k < nameMarkerProviderContext.ProviderTypes.Count; k++)
			{
				bool flag2 = true;
				Type type = nameMarkerProviderContext.ProviderTypes[k];
				for (int l = 0; l < existingProviders.Length; l++)
				{
					if (existingProviders[l].GetType() == type)
					{
						flag2 = false;
					}
				}
				if (flag2)
				{
					MissionNameMarkerProvider item = Activator.CreateInstance(type) as MissionNameMarkerProvider;
					addedProviders.Add(item);
				}
			}
		}

		// Token: 0x040001F0 RID: 496
		public static readonly MissionNameMarkerFactory.INameMarkerProviderContext DefaultContext = new MissionNameMarkerFactory.NameMarkerProviderContext(true, "DefaultNameMarkerContext", new Action(MissionNameMarkerFactory.FireProvidersChangedEvent));

		// Token: 0x040001F2 RID: 498
		private static List<MissionNameMarkerFactory.INameMarkerProviderContext> _registeredContexts = new List<MissionNameMarkerFactory.INameMarkerProviderContext>
		{
			MissionNameMarkerFactory.DefaultContext
		};

		// Token: 0x020000A0 RID: 160
		public interface INameMarkerProviderContext
		{
			// Token: 0x170001EE RID: 494
			// (get) Token: 0x06000701 RID: 1793
			string Id { get; }

			// Token: 0x170001EF RID: 495
			// (get) Token: 0x06000702 RID: 1794
			bool IsDefaultContext { get; }

			// Token: 0x06000703 RID: 1795
			void AddProvider<T>() where T : MissionNameMarkerProvider, new();

			// Token: 0x06000704 RID: 1796
			void RemoveProvider<T>() where T : MissionNameMarkerProvider, new();
		}

		// Token: 0x020000A1 RID: 161
		private class NameMarkerProviderContext : MissionNameMarkerFactory.INameMarkerProviderContext
		{
			// Token: 0x170001F0 RID: 496
			// (get) Token: 0x06000705 RID: 1797 RVA: 0x00017FBE File Offset: 0x000161BE
			// (set) Token: 0x06000706 RID: 1798 RVA: 0x00017FC6 File Offset: 0x000161C6
			public string Id { get; private set; }

			// Token: 0x170001F1 RID: 497
			// (get) Token: 0x06000707 RID: 1799 RVA: 0x00017FCF File Offset: 0x000161CF
			// (set) Token: 0x06000708 RID: 1800 RVA: 0x00017FD7 File Offset: 0x000161D7
			public bool IsDefaultContext { get; private set; }

			// Token: 0x170001F2 RID: 498
			// (get) Token: 0x06000709 RID: 1801 RVA: 0x00017FE0 File Offset: 0x000161E0
			// (set) Token: 0x0600070A RID: 1802 RVA: 0x00017FE8 File Offset: 0x000161E8
			public List<Type> ProviderTypes { get; private set; }

			// Token: 0x0600070B RID: 1803 RVA: 0x00017FF1 File Offset: 0x000161F1
			public NameMarkerProviderContext(bool isDefault, string id, Action onProvidersChanged)
			{
				this._onProvidersChanged = onProvidersChanged;
				this.IsDefaultContext = isDefault;
				this.Id = id;
				this.ProviderTypes = new List<Type>();
			}

			// Token: 0x0600070C RID: 1804 RVA: 0x00018019 File Offset: 0x00016219
			public void AddProvider<T>() where T : MissionNameMarkerProvider, new()
			{
				this.AddProvider(typeof(T));
			}

			// Token: 0x0600070D RID: 1805 RVA: 0x0001802B File Offset: 0x0001622B
			public void RemoveProvider<T>() where T : MissionNameMarkerProvider, new()
			{
				this.RemoveProvider(typeof(T));
			}

			// Token: 0x0600070E RID: 1806 RVA: 0x00018040 File Offset: 0x00016240
			public void AddProvider(Type tProvider)
			{
				for (int i = 0; i < this.ProviderTypes.Count; i++)
				{
					if (this.ProviderTypes[i] == tProvider)
					{
						Debug.FailedAssert("Provider of type: " + tProvider.Name + " was already added to name marker context: " + this.Id, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.ViewModelCollection\\Missions\\NameMarker\\MissionNameMarkerFactory.cs", "AddProvider", 182);
						return;
					}
				}
				this.ProviderTypes.Add(tProvider);
				Action onProvidersChanged = this._onProvidersChanged;
				if (onProvidersChanged == null)
				{
					return;
				}
				onProvidersChanged();
			}

			// Token: 0x0600070F RID: 1807 RVA: 0x000180C4 File Offset: 0x000162C4
			public void RemoveProvider(Type tProvider)
			{
				int i = 0;
				while (i < this.ProviderTypes.Count)
				{
					if (this.ProviderTypes[i] == tProvider)
					{
						this.ProviderTypes.Remove(tProvider);
						Action onProvidersChanged = this._onProvidersChanged;
						if (onProvidersChanged == null)
						{
							return;
						}
						onProvidersChanged();
						return;
					}
					else
					{
						i++;
					}
				}
				Debug.FailedAssert("Provider of type: " + tProvider.Name + " was not added to name marker context: " + this.Id, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.ViewModelCollection\\Missions\\NameMarker\\MissionNameMarkerFactory.cs", "RemoveProvider", 203);
			}

			// Token: 0x040003E9 RID: 1001
			private Action _onProvidersChanged;
		}
	}
}
