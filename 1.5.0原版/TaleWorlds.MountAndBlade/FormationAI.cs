using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200013C RID: 316
	public class FormationAI
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000F34 RID: 3892 RVA: 0x000290B4 File Offset: 0x000272B4
		// (remove) Token: 0x06000F35 RID: 3893 RVA: 0x000290EC File Offset: 0x000272EC
		public event Action<Formation> OnActiveBehaviorChanged;

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x00029121 File Offset: 0x00027321
		// (set) Token: 0x06000F37 RID: 3895 RVA: 0x0002912C File Offset: 0x0002732C
		public BehaviorComponent ActiveBehavior
		{
			get
			{
				return this._activeBehavior;
			}
			private set
			{
				if (this._activeBehavior != value)
				{
					BehaviorComponent activeBehavior = this._activeBehavior;
					if (activeBehavior != null)
					{
						activeBehavior.OnBehaviorCanceled();
					}
					BehaviorComponent activeBehavior2 = this._activeBehavior;
					this._activeBehavior = value;
					this._activeBehavior.OnBehaviorActivated();
					this.ActiveBehavior.PreserveExpireTime = Mission.Current.CurrentTime + 10f;
					if (this.OnActiveBehaviorChanged != null && (activeBehavior2 == null || !activeBehavior2.Equals(value)))
					{
						this.OnActiveBehaviorChanged(this._formation);
					}
				}
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x000291AC File Offset: 0x000273AC
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x000291B4 File Offset: 0x000273B4
		public FormationAI.BehaviorSide Side
		{
			get
			{
				return this._side;
			}
			set
			{
				if (this._side != value)
				{
					this._side = value;
					if (this._side != FormationAI.BehaviorSide.BehaviorSideNotSet)
					{
						foreach (BehaviorComponent behaviorComponent in this._behaviors)
						{
							behaviorComponent.OnValidBehaviorSideChanged();
						}
					}
				}
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x00029220 File Offset: 0x00027420
		// (set) Token: 0x06000F3B RID: 3899 RVA: 0x00029228 File Offset: 0x00027428
		public bool IsMainFormation { get; set; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000F3C RID: 3900 RVA: 0x00029231 File Offset: 0x00027431
		public int BehaviorCount
		{
			get
			{
				return this._behaviors.Count;
			}
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x00029240 File Offset: 0x00027440
		public FormationAI(Formation formation)
		{
			this._formation = formation;
			float num = 0f;
			if (formation.Team != null)
			{
				float num2 = 0.1f * (float)formation.FormationIndex;
				float num3 = 0f;
				if (formation.Team.TeamIndex >= 0)
				{
					num3 = (float)formation.Team.TeamIndex * 0.5f * 0.1f;
				}
				num = num2 + num3;
			}
			this._tickTimer = new Timer(Mission.Current.CurrentTime + 0.5f * num, 0.5f, true);
			this._specialBehaviorData = new List<FormationAI.BehaviorData>();
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000292E8 File Offset: 0x000274E8
		public T SetBehaviorWeight<T>(float w) where T : BehaviorComponent
		{
			using (List<BehaviorComponent>.Enumerator enumerator = this._behaviors.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					T t;
					if ((t = (enumerator.Current as T)) != null)
					{
						t.WeightFactor = w;
						return t;
					}
				}
			}
			throw new MBException("Behavior weight could not be set.");
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00029364 File Offset: 0x00027564
		public void AddAiBehavior(BehaviorComponent behaviorComponent)
		{
			this._behaviors.Add(behaviorComponent);
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00029374 File Offset: 0x00027574
		public T GetBehavior<T>() where T : BehaviorComponent
		{
			using (List<BehaviorComponent>.Enumerator enumerator = this._behaviors.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					T result;
					if ((result = (enumerator.Current as T)) != null)
					{
						return result;
					}
				}
			}
			using (List<FormationAI.BehaviorData>.Enumerator enumerator2 = this._specialBehaviorData.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					T result2;
					if ((result2 = (enumerator2.Current.Behavior as T)) != null)
					{
						return result2;
					}
				}
			}
			return default(T);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0002943C File Offset: 0x0002763C
		public void AddSpecialBehavior(BehaviorComponent behavior, bool purgePreviousSpecialBehaviors = false)
		{
			if (purgePreviousSpecialBehaviors)
			{
				this._specialBehaviorData.Clear();
			}
			this._specialBehaviorData.Add(new FormationAI.BehaviorData
			{
				Behavior = behavior
			});
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00029464 File Offset: 0x00027664
		private bool FindBestBehavior()
		{
			BehaviorComponent behaviorComponent = null;
			float num = float.MinValue;
			foreach (BehaviorComponent behaviorComponent2 in this._behaviors)
			{
				if (behaviorComponent2.WeightFactor > 1E-07f)
				{
					float num2 = behaviorComponent2.GetAIWeight() * behaviorComponent2.WeightFactor;
					if (behaviorComponent2 == this.ActiveBehavior)
					{
						num2 *= MBMath.Lerp(1.2f, 2f, MBMath.ClampFloat((behaviorComponent2.PreserveExpireTime - Mission.Current.CurrentTime) / 5f, 0f, 1f), float.MinValue);
					}
					if (num2 > num)
					{
						if (behaviorComponent2.NavmeshlessTargetPositionPenalty > 0f)
						{
							num2 /= behaviorComponent2.NavmeshlessTargetPositionPenalty;
						}
						behaviorComponent2.PrecalculateMovementOrder();
						num2 *= behaviorComponent2.NavmeshlessTargetPositionPenalty;
						if (num2 > num)
						{
							behaviorComponent = behaviorComponent2;
							num = num2;
						}
					}
				}
			}
			if (behaviorComponent != null)
			{
				this.ActiveBehavior = behaviorComponent;
				if (behaviorComponent != this._behaviors[0])
				{
					this._behaviors.Remove(behaviorComponent);
					this._behaviors.Insert(0, behaviorComponent);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00029594 File Offset: 0x00027794
		private void PreprocessBehaviors()
		{
			if (this._formation.HasAnyEnemyFormationsThatIsNotEmpty())
			{
				FormationAI.BehaviorData behaviorData = this._specialBehaviorData.FirstOrDefault((FormationAI.BehaviorData sd) => !sd.IsPreprocessed);
				if (behaviorData != null)
				{
					behaviorData.Behavior.TickOccasionally();
					float num = behaviorData.Behavior.GetAIWeight();
					if (behaviorData.Behavior == this.ActiveBehavior)
					{
						num *= MBMath.Lerp(1.01f, 1.5f, MBMath.ClampFloat((behaviorData.Behavior.PreserveExpireTime - Mission.Current.CurrentTime) / 5f, 0f, 1f), float.MinValue);
					}
					behaviorData.Weight = num * behaviorData.Preference;
					behaviorData.IsPreprocessed = true;
				}
			}
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x0002965C File Offset: 0x0002785C
		public void Tick()
		{
			if (Mission.Current.AllowAiTicking && (Mission.Current.ForceTickOccasionally || this._tickTimer.Check(Mission.Current.CurrentTime)))
			{
				this.TickOccasionally(this._tickTimer.PreviousDeltaTime);
			}
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x000296AC File Offset: 0x000278AC
		private void TickOccasionally(float dt)
		{
			this._formation.IsAITickedAfterSplit = true;
			if (this.FindBestBehavior())
			{
				if (!this._formation.IsAIControlled)
				{
					if (GameNetwork.IsMultiplayer && Mission.Current.MainAgent != null && !this._formation.Team.IsPlayerGeneral && this._formation.Team.IsPlayerSergeant && this._formation.PlayerOwner == Agent.Main)
					{
						this.ActiveBehavior.RemindSergeantPlayer();
						return;
					}
				}
				else
				{
					this.ActiveBehavior.TickOccasionally();
				}
				return;
			}
			BehaviorComponent behaviorComponent = this.ActiveBehavior;
			if (this._formation.HasAnyEnemyFormationsThatIsNotEmpty())
			{
				this.PreprocessBehaviors();
				foreach (FormationAI.BehaviorData behaviorData in this._specialBehaviorData)
				{
					behaviorData.IsPreprocessed = false;
				}
				if (behaviorComponent is BehaviorStop && this._specialBehaviorData.Count > 0)
				{
					IEnumerable<FormationAI.BehaviorData> source = from sbd in this._specialBehaviorData
					where sbd.Weight > 0f
					select sbd;
					if (source.Any<FormationAI.BehaviorData>())
					{
						behaviorComponent = source.MaxBy((FormationAI.BehaviorData abd) => abd.Weight).Behavior;
					}
				}
				bool isAIControlled = this._formation.IsAIControlled;
				bool flag = false;
				if (this.ActiveBehavior != behaviorComponent)
				{
					BehaviorComponent activeBehavior = this.ActiveBehavior;
					this.ActiveBehavior = behaviorComponent;
					flag = true;
				}
				if (flag || (behaviorComponent != null && behaviorComponent.IsCurrentOrderChanged))
				{
					if (this._formation.IsAIControlled)
					{
						this._formation.SetMovementOrder(behaviorComponent.CurrentOrder);
					}
					behaviorComponent.IsCurrentOrderChanged = false;
				}
			}
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x0002986C File Offset: 0x00027A6C
		public void OnDeploymentFinished()
		{
			foreach (BehaviorComponent behaviorComponent in this._behaviors)
			{
				behaviorComponent.OnDeploymentFinished();
			}
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x000298BC File Offset: 0x00027ABC
		public void OnAgentRemoved(Agent agent)
		{
			foreach (BehaviorComponent behaviorComponent in this._behaviors)
			{
				behaviorComponent.OnAgentRemoved(agent);
			}
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00029910 File Offset: 0x00027B10
		public BehaviorComponent GetBehaviorAtIndex(int index)
		{
			if (index >= 0 && index < this._behaviors.Count)
			{
				return this._behaviors[index];
			}
			return null;
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00029934 File Offset: 0x00027B34
		[Conditional("DEBUG")]
		public void DebugMore()
		{
			if (!MBDebug.IsDisplayingHighLevelAI)
			{
				return;
			}
			foreach (FormationAI.BehaviorData behaviorData in from d in this._specialBehaviorData
			orderby d.Behavior.GetType().ToString()
			select d)
			{
				behaviorData.Behavior.GetType().ToString().Replace("MBModule.Behavior", "");
				behaviorData.Weight.ToString("0.00");
				behaviorData.Preference.ToString("0.00");
			}
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x000299E8 File Offset: 0x00027BE8
		[Conditional("DEBUG")]
		public void DebugScores()
		{
			if (this._formation.PhysicalClass.IsRanged())
			{
				MBDebug.Print("Ranged", 0, Debug.DebugColor.White, 17592186044416UL);
			}
			else if (this._formation.PhysicalClass.IsMeleeCavalry())
			{
				MBDebug.Print("Cavalry", 0, Debug.DebugColor.White, 17592186044416UL);
			}
			else
			{
				MBDebug.Print("Infantry", 0, Debug.DebugColor.White, 17592186044416UL);
			}
			foreach (FormationAI.BehaviorData behaviorData in from d in this._specialBehaviorData
			orderby d.Behavior.GetType().ToString()
			select d)
			{
				string text = behaviorData.Behavior.GetType().ToString().Replace("MBModule.Behavior", "");
				string text2 = behaviorData.Weight.ToString("0.00");
				string text3 = behaviorData.Preference.ToString("0.00");
				MBDebug.Print(string.Concat(new string[]
				{
					text,
					" \t\t w:",
					text2,
					"\t p:",
					text3
				}), 0, Debug.DebugColor.White, 17592186044416UL);
			}
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00029B38 File Offset: 0x00027D38
		public void ResetBehaviorWeights()
		{
			foreach (BehaviorComponent behaviorComponent in this._behaviors)
			{
				behaviorComponent.ResetBehavior();
			}
		}

		// Token: 0x040003C1 RID: 961
		private const float BehaviorPreserveTime = 5f;

		// Token: 0x040003C3 RID: 963
		private readonly Formation _formation;

		// Token: 0x040003C4 RID: 964
		private readonly List<FormationAI.BehaviorData> _specialBehaviorData;

		// Token: 0x040003C5 RID: 965
		private readonly List<BehaviorComponent> _behaviors = new List<BehaviorComponent>();

		// Token: 0x040003C6 RID: 966
		private BehaviorComponent _activeBehavior;

		// Token: 0x040003C7 RID: 967
		private FormationAI.BehaviorSide _side = FormationAI.BehaviorSide.Middle;

		// Token: 0x040003C8 RID: 968
		private readonly Timer _tickTimer;

		// Token: 0x02000457 RID: 1111
		public class BehaviorData
		{
			// Token: 0x040019F3 RID: 6643
			public BehaviorComponent Behavior;

			// Token: 0x040019F4 RID: 6644
			public float Preference = 1f;

			// Token: 0x040019F5 RID: 6645
			public float Weight;

			// Token: 0x040019F6 RID: 6646
			public bool IsRemovedOnCancel;

			// Token: 0x040019F7 RID: 6647
			public bool IsPreprocessed;
		}

		// Token: 0x02000458 RID: 1112
		public enum BehaviorSide
		{
			// Token: 0x040019F9 RID: 6649
			Left,
			// Token: 0x040019FA RID: 6650
			Middle,
			// Token: 0x040019FB RID: 6651
			Right,
			// Token: 0x040019FC RID: 6652
			BehaviorSideNotSet,
			// Token: 0x040019FD RID: 6653
			ValidBehaviorSideCount = 3
		}
	}
}
