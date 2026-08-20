using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Missions.Objectives
{
	// Token: 0x020003E8 RID: 1000
	public abstract class MissionObjective
	{
		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06003750 RID: 14160
		public abstract string UniqueId { get; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06003751 RID: 14161
		public abstract TextObject Name { get; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06003752 RID: 14162
		public abstract TextObject Description { get; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06003753 RID: 14163 RVA: 0x000E5A14 File Offset: 0x000E3C14
		public bool IsActive
		{
			get
			{
				return this.IsStarted && !this.IsCompleted;
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06003754 RID: 14164 RVA: 0x000E5A29 File Offset: 0x000E3C29
		// (set) Token: 0x06003755 RID: 14165 RVA: 0x000E5A31 File Offset: 0x000E3C31
		public bool IsStarted { get; private set; }

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06003756 RID: 14166 RVA: 0x000E5A3A File Offset: 0x000E3C3A
		// (set) Token: 0x06003757 RID: 14167 RVA: 0x000E5A42 File Offset: 0x000E3C42
		public bool IsCompleted { get; private set; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06003758 RID: 14168 RVA: 0x000E5A4B File Offset: 0x000E3C4B
		// (set) Token: 0x06003759 RID: 14169 RVA: 0x000E5A53 File Offset: 0x000E3C53
		public Mission Mission { get; private set; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x0600375A RID: 14170 RVA: 0x000E5A5C File Offset: 0x000E3C5C
		// (set) Token: 0x0600375B RID: 14171 RVA: 0x000E5A64 File Offset: 0x000E3C64
		public BasicCharacterObject ObjectiveGiver { get; private set; }

		// Token: 0x140000AE RID: 174
		// (add) Token: 0x0600375C RID: 14172 RVA: 0x000E5A70 File Offset: 0x000E3C70
		// (remove) Token: 0x0600375D RID: 14173 RVA: 0x000E5AA8 File Offset: 0x000E3CA8
		public event Action OnUpdated;

		// Token: 0x0600375E RID: 14174 RVA: 0x000E5ADD File Offset: 0x000E3CDD
		public MissionObjective(Mission mission)
		{
			this._targets = new MBList<MissionObjectiveTarget>();
			this.Mission = mission;
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x000E5AF8 File Offset: 0x000E3CF8
		internal void Start()
		{
			if (this.IsStarted)
			{
				Debug.FailedAssert("Trying to start an objective that was already started.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Objectives\\MissionObjective.cs", "Start", 38);
				return;
			}
			if (this.IsCompleted)
			{
				Debug.FailedAssert("Trying to start a completed objective. This is not allowed, create a new objective instead.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Objectives\\MissionObjective.cs", "Start", 44);
				return;
			}
			this.IsStarted = true;
			this.OnStart();
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x000E5B50 File Offset: 0x000E3D50
		internal void Tick(float dt)
		{
			this.CheckNameUpdates();
			this.OnTick(dt);
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x000E5B60 File Offset: 0x000E3D60
		internal void Complete()
		{
			if (!this.IsStarted)
			{
				Debug.FailedAssert("Trying to complete an objective that was not started yet.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Objectives\\MissionObjective.cs", "Complete", 62);
				return;
			}
			if (this.IsCompleted)
			{
				Debug.FailedAssert("Trying to complete an objective more than once.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Objectives\\MissionObjective.cs", "Complete", 68);
				return;
			}
			this.IsCompleted = true;
			this.OnComplete();
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x000E5BB8 File Offset: 0x000E3DB8
		private void CheckNameUpdates()
		{
			bool flag = false;
			if (this._cachedName != this.Name)
			{
				this._cachedName = this.Name;
				flag = true;
			}
			if (this._cachedDescription != this.Description)
			{
				this._cachedDescription = this.Description;
				flag = true;
			}
			if (flag)
			{
				Action onUpdated = this.OnUpdated;
				if (onUpdated == null)
				{
					return;
				}
				onUpdated();
			}
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x000E5C1C File Offset: 0x000E3E1C
		public virtual MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return default(MissionObjectiveProgressInfo);
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x000E5C32 File Offset: 0x000E3E32
		internal bool GetIsActivationRequirementsMet()
		{
			return this.IsActivationRequirementsMet();
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x000E5C3A File Offset: 0x000E3E3A
		internal bool GetIsCompletionRequirementsMet()
		{
			return this.IsCompletionRequirementsMet();
		}

		// Token: 0x06003766 RID: 14182 RVA: 0x000E5C42 File Offset: 0x000E3E42
		public void SetObjectiveGiver(BasicCharacterObject objectiveGiver)
		{
			this.ObjectiveGiver = objectiveGiver;
			Action onUpdated = this.OnUpdated;
			if (onUpdated == null)
			{
				return;
			}
			onUpdated();
		}

		// Token: 0x06003767 RID: 14183 RVA: 0x000E5C5C File Offset: 0x000E3E5C
		public void AddTarget(MissionObjectiveTarget target)
		{
			if (target == null)
			{
				Debug.FailedAssert("Cannot add null target to mission objective", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Objectives\\MissionObjective.cs", "AddTarget", 123);
				return;
			}
			if (this._targets.Contains(target))
			{
				Debug.FailedAssert(string.Concat(new string[]
				{
					"Trying to add target (",
					target.GetName().ToString(),
					") twice to mission objective (",
					this.UniqueId,
					")"
				}), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Objectives\\MissionObjective.cs", "AddTarget", 129);
				return;
			}
			this._targets.Add(target);
			Action onUpdated = this.OnUpdated;
			if (onUpdated == null)
			{
				return;
			}
			onUpdated();
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x000E5CFC File Offset: 0x000E3EFC
		public void RemoveTarget(MissionObjectiveTarget target)
		{
			if (target == null)
			{
				Debug.FailedAssert("Cannot remove null target from mission objective", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Objectives\\MissionObjective.cs", "RemoveTarget", 141);
				return;
			}
			if (!this._targets.Contains(target))
			{
				Debug.FailedAssert(string.Concat(new string[]
				{
					"Trying to remove non-existent target (",
					target.GetName().ToString(),
					") from objective (",
					this.UniqueId,
					")"
				}), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Objectives\\MissionObjective.cs", "RemoveTarget", 147);
				return;
			}
			this._targets.Remove(target);
			Action onUpdated = this.OnUpdated;
			if (onUpdated == null)
			{
				return;
			}
			onUpdated();
		}

		// Token: 0x06003769 RID: 14185 RVA: 0x000E5DA0 File Offset: 0x000E3FA0
		public void ClearTargets()
		{
			this._targets.Clear();
			Action onUpdated = this.OnUpdated;
			if (onUpdated == null)
			{
				return;
			}
			onUpdated();
		}

		// Token: 0x0600376A RID: 14186 RVA: 0x000E5DBD File Offset: 0x000E3FBD
		public MBReadOnlyList<MissionObjectiveTarget> GetTargetsCopy()
		{
			return this._targets.ToMBList<MissionObjectiveTarget>();
		}

		// Token: 0x0600376B RID: 14187 RVA: 0x000E5DCC File Offset: 0x000E3FCC
		protected MBReadOnlyList<TTarget> GetTargetsCopy<TTarget>() where TTarget : MissionObjectiveTarget
		{
			MBList<TTarget> mblist = new MBList<TTarget>();
			for (int i = 0; i < this._targets.Count; i++)
			{
				TTarget item;
				if ((item = (this._targets[i] as TTarget)) != null)
				{
					mblist.Add(item);
				}
			}
			return mblist;
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x000E5E1C File Offset: 0x000E401C
		protected virtual bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x0600376D RID: 14189 RVA: 0x000E5E1F File Offset: 0x000E401F
		protected virtual bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x0600376E RID: 14190 RVA: 0x000E5E22 File Offset: 0x000E4022
		protected virtual void OnStart()
		{
		}

		// Token: 0x0600376F RID: 14191 RVA: 0x000E5E24 File Offset: 0x000E4024
		protected virtual void OnComplete()
		{
		}

		// Token: 0x06003770 RID: 14192 RVA: 0x000E5E26 File Offset: 0x000E4026
		protected virtual void OnTick(float dt)
		{
		}

		// Token: 0x06003771 RID: 14193 RVA: 0x000E5E28 File Offset: 0x000E4028
		protected virtual void OnTargetAdded(MissionObjectiveTarget target)
		{
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x000E5E2A File Offset: 0x000E402A
		protected virtual void OnTargetRemoved(MissionObjectiveTarget target)
		{
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x000E5E2C File Offset: 0x000E402C
		protected virtual void OnTargetsCleared()
		{
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x000E5E30 File Offset: 0x000E4030
		public static MissionObjective.GenericMissionObjectiveBuilder CreateGenericObjectiveBuilder(Mission mission, string id, TextObject name = null, TextObject description = null)
		{
			GenericMissionObjective objective = new GenericMissionObjective(mission, id, name, description);
			return new MissionObjective.GenericMissionObjectiveBuilder
			{
				Objective = objective
			};
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x000E5E58 File Offset: 0x000E4058
		public static MissionObjective.GenericMissionObjectiveTargetBuilder<T> CreateGenericTargetBuilder<T>(T target, TextObject name, Vec3 staticPosition)
		{
			GenericMissionObjectiveTarget<T> genericMissionObjectiveTarget = new GenericMissionObjectiveTarget<T>(target);
			genericMissionObjectiveTarget.Name = name;
			genericMissionObjectiveTarget.StaticPosition = staticPosition;
			return new MissionObjective.GenericMissionObjectiveTargetBuilder<T>
			{
				Target = genericMissionObjectiveTarget
			};
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x000E5E8B File Offset: 0x000E408B
		public static MissionObjective.GenericMissionObjectiveTargetBuilder<T> CreateGenericTargetBuilder<T>(T target)
		{
			return MissionObjective.CreateGenericTargetBuilder<T>(target, null, Vec3.Invalid);
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x000E5E99 File Offset: 0x000E4099
		public static MissionObjective.GenericMissionObjectiveTargetBuilder<T> CreateGenericTargetBuilder<T>(T target, TextObject name)
		{
			return MissionObjective.CreateGenericTargetBuilder<T>(target, name, Vec3.Invalid);
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x000E5EA7 File Offset: 0x000E40A7
		public static MissionObjective.GenericMissionObjectiveTargetBuilder<T> CreateGenericTargetBuilder<T>(T target, Vec3 staticPosition)
		{
			return MissionObjective.CreateGenericTargetBuilder<T>(target, null, staticPosition);
		}

		// Token: 0x040017D9 RID: 6105
		private MBList<MissionObjectiveTarget> _targets;

		// Token: 0x040017DB RID: 6107
		private TextObject _cachedName;

		// Token: 0x040017DC RID: 6108
		private TextObject _cachedDescription;

		// Token: 0x0200069F RID: 1695
		public struct GenericMissionObjectiveBuilder
		{
			// Token: 0x0600422E RID: 16942 RVA: 0x000FEBCB File Offset: 0x000FCDCB
			public MissionObjective.GenericMissionObjectiveBuilder SetName(TextObject name)
			{
				this.Objective.IName = name;
				return this;
			}

			// Token: 0x0600422F RID: 16943 RVA: 0x000FEBDF File Offset: 0x000FCDDF
			public MissionObjective.GenericMissionObjectiveBuilder SetDescription(TextObject description)
			{
				this.Objective.IDescription = description;
				return this;
			}

			// Token: 0x06004230 RID: 16944 RVA: 0x000FEBF3 File Offset: 0x000FCDF3
			public MissionObjective.GenericMissionObjectiveBuilder SetObjectiveGiver(BasicCharacterObject objectiveGiver)
			{
				this.Objective.SetObjectiveGiver(objectiveGiver);
				return this;
			}

			// Token: 0x06004231 RID: 16945 RVA: 0x000FEC08 File Offset: 0x000FCE08
			public MissionObjective.GenericMissionObjectiveBuilder SetInitialTargets(params MissionObjectiveTarget[] targets)
			{
				this.Objective.ClearTargets();
				if (targets != null)
				{
					for (int i = 0; i < targets.Length; i++)
					{
						this.Objective.AddTarget(targets[i]);
					}
				}
				return this;
			}

			// Token: 0x06004232 RID: 16946 RVA: 0x000FEC45 File Offset: 0x000FCE45
			public MissionObjective.GenericMissionObjectiveBuilder SetIsActivationRequirementsMetCallback(Func<MissionObjective, bool> callback)
			{
				this.Objective.IsActivationRequirementsMetCallback = callback;
				return this;
			}

			// Token: 0x06004233 RID: 16947 RVA: 0x000FEC59 File Offset: 0x000FCE59
			public MissionObjective.GenericMissionObjectiveBuilder SetIsCompletionRequirementsMetCallback(Func<MissionObjective, bool> callback)
			{
				this.Objective.IsCompletionRequirementsMetCallback = callback;
				return this;
			}

			// Token: 0x06004234 RID: 16948 RVA: 0x000FEC6D File Offset: 0x000FCE6D
			public MissionObjective.GenericMissionObjectiveBuilder SetOnStartCallback(Action<MissionObjective> callback)
			{
				this.Objective.OnStartCallback = callback;
				return this;
			}

			// Token: 0x06004235 RID: 16949 RVA: 0x000FEC81 File Offset: 0x000FCE81
			public MissionObjective.GenericMissionObjectiveBuilder SetOnCompleteCallback(Action<MissionObjective> callback)
			{
				this.Objective.OnCompleteCallback = callback;
				return this;
			}

			// Token: 0x06004236 RID: 16950 RVA: 0x000FEC95 File Offset: 0x000FCE95
			public MissionObjective.GenericMissionObjectiveBuilder SetOnTickCallback(Action<MissionObjective, float> callback)
			{
				this.Objective.OnTickCallback = callback;
				return this;
			}

			// Token: 0x06004237 RID: 16951 RVA: 0x000FECA9 File Offset: 0x000FCEA9
			public MissionObjective.GenericMissionObjectiveBuilder SetProgressCallback(Func<MissionObjective, MissionObjectiveProgressInfo> callback)
			{
				this.Objective.GetProgressCallback = callback;
				return this;
			}

			// Token: 0x06004238 RID: 16952 RVA: 0x000FECBD File Offset: 0x000FCEBD
			public MissionObjective Build()
			{
				return this.Objective;
			}

			// Token: 0x04002306 RID: 8966
			internal GenericMissionObjective Objective;
		}

		// Token: 0x020006A0 RID: 1696
		public struct GenericMissionObjectiveTargetBuilder<T>
		{
			// Token: 0x06004239 RID: 16953 RVA: 0x000FECC5 File Offset: 0x000FCEC5
			public MissionObjective.GenericMissionObjectiveTargetBuilder<T> SetIsActiveCallback(Func<T, bool> callback)
			{
				this.Target.IsActiveCallback = callback;
				return this;
			}

			// Token: 0x0600423A RID: 16954 RVA: 0x000FECD9 File Offset: 0x000FCED9
			public MissionObjective.GenericMissionObjectiveTargetBuilder<T> SetGetGlobalPositionCallback(Func<T, Vec3> callback)
			{
				this.Target.GetGlobalPositionCallback = callback;
				return this;
			}

			// Token: 0x0600423B RID: 16955 RVA: 0x000FECED File Offset: 0x000FCEED
			public MissionObjective.GenericMissionObjectiveTargetBuilder<T> SetGetNameCallback(Func<T, TextObject> callback)
			{
				this.Target.GetNameCallback = callback;
				return this;
			}

			// Token: 0x0600423C RID: 16956 RVA: 0x000FED01 File Offset: 0x000FCF01
			public MissionObjectiveTarget<T> Build()
			{
				return this.Target;
			}

			// Token: 0x04002307 RID: 8967
			internal GenericMissionObjectiveTarget<T> Target;
		}
	}
}
