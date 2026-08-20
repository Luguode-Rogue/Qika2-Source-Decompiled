using System;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.Missions
{
	// Token: 0x0200002C RID: 44
	public class MissionAgentAlarmTargetVM : ViewModel
	{
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0000FCA0 File Offset: 0x0000DEA0
		public bool HasCautiousness
		{
			get
			{
				return this.TargetAgent.AIStateFlags.HasAnyFlag(Agent.AIStateFlag.Alarmed) || this.AlarmedBehaviorGroup.AlarmFactor > 0f;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600039C RID: 924 RVA: 0x0000FCC9 File Offset: 0x0000DEC9
		public AlarmedBehaviorGroup AlarmedBehaviorGroup
		{
			get
			{
				if (this._alarmedBehaviorGroupCache == null)
				{
					AgentNavigator agentNavigator = this.TargetAgent.GetComponent<CampaignAgentComponent>().AgentNavigator;
					this._alarmedBehaviorGroupCache = ((agentNavigator != null) ? agentNavigator.GetBehaviorGroup<AlarmedBehaviorGroup>() : null);
				}
				return this._alarmedBehaviorGroupCache;
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000FCFB File Offset: 0x0000DEFB
		public MissionAgentAlarmTargetVM(Agent agent, Action<MissionAgentAlarmTargetVM> onRemove)
		{
			this.TargetAgent = agent;
			this._onRemove = onRemove;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0000FD14 File Offset: 0x0000DF14
		public void UpdateValues()
		{
			string agentAlarmState = MissionAgentAlarmTargetVM.GetAgentAlarmState(this.TargetAgent.AIStateFlags);
			AlarmedBehaviorGroup alarmedBehaviorGroup = this.AlarmedBehaviorGroup;
			float num = (alarmedBehaviorGroup != null) ? alarmedBehaviorGroup.AlarmFactor : 0f;
			if (num > 1f)
			{
				num = MathF.Min(num, 2f);
				num -= 1f;
				num = MathF.Lerp(0.3f, 1f, num, 1E-05f);
			}
			if (!this.IsInVision || !this.IsStealthModeEnabled || ((float)this.AlarmProgress <= 0f && !this.IsMainAgentInVisibilityRange))
			{
				this.AlarmProgress = 0;
				this.AlarmState = MissionAgentAlarmTargetVM.AlarmStateEnum.Invalid.ToString();
				return;
			}
			this.AlarmState = agentAlarmState;
			this.AlarmProgress = (int)(num * 100f);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0000FDDC File Offset: 0x0000DFDC
		private static string GetAgentAlarmState(Agent.AIStateFlag stateFlag)
		{
			if ((stateFlag & Agent.AIStateFlag.Alarmed) == Agent.AIStateFlag.Alarmed)
			{
				return MissionAgentAlarmTargetVM.AlarmStateEnum.Alarmed.ToString();
			}
			if ((stateFlag & Agent.AIStateFlag.Alarmed) == Agent.AIStateFlag.Cautious)
			{
				return MissionAgentAlarmTargetVM.AlarmStateEnum.Cautious.ToString();
			}
			if ((stateFlag & Agent.AIStateFlag.Alarmed) == Agent.AIStateFlag.PatrollingCautious)
			{
				return MissionAgentAlarmTargetVM.AlarmStateEnum.PatrollingCautious.ToString();
			}
			return MissionAgentAlarmTargetVM.AlarmStateEnum.None.ToString();
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0000FE3C File Offset: 0x0000E03C
		public void UpdateScreenPosition(Camera missionCamera)
		{
			Vec3 position = this.TargetAgent.Position;
			position.z += this.TargetAgent.GetEyeGlobalHeight() + 0.35f;
			this._latestX = 0f;
			this._latestY = 0f;
			this._latestW = 0f;
			MBWindowManager.WorldToScreenInsideUsableArea(missionCamera, position, ref this._latestX, ref this._latestY, ref this._latestW);
			this._wPosAfterPositionCalculation = ((this._latestW < 0f) ? -1f : 1.1f);
			this.WSign = (int)this._wPosAfterPositionCalculation;
			this.ScreenPosition = new Vec2(this._latestX, this._latestY);
			int wsign = this.WSign;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000FEF8 File Offset: 0x0000E0F8
		public void ExecuteRemove()
		{
			Action<MissionAgentAlarmTargetVM> onRemove = this._onRemove;
			if (onRemove == null)
			{
				return;
			}
			onRemove(this);
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000FF0B File Offset: 0x0000E10B
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x0000FF13 File Offset: 0x0000E113
		[DataSourceProperty]
		public bool IsStealthModeEnabled
		{
			get
			{
				return this._isStealthModeEnabled;
			}
			set
			{
				if (value != this._isStealthModeEnabled)
				{
					this._isStealthModeEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsStealthModeEnabled");
				}
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0000FF31 File Offset: 0x0000E131
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x0000FF39 File Offset: 0x0000E139
		[DataSourceProperty]
		public bool IsMainAgentInVisibilityRange
		{
			get
			{
				return this._isMainAgentInVisibilityRange;
			}
			set
			{
				if (value != this._isMainAgentInVisibilityRange)
				{
					this._isMainAgentInVisibilityRange = value;
					base.OnPropertyChangedWithValue(value, "IsMainAgentInVisibilityRange");
				}
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0000FF57 File Offset: 0x0000E157
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x0000FF5F File Offset: 0x0000E15F
		[DataSourceProperty]
		public bool IsInVision
		{
			get
			{
				return this._isInVision;
			}
			set
			{
				if (value != this._isInVision)
				{
					this._isInVision = value;
					base.OnPropertyChangedWithValue(value, "IsInVision");
				}
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0000FF7D File Offset: 0x0000E17D
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x0000FF85 File Offset: 0x0000E185
		[DataSourceProperty]
		public bool IsSuspected
		{
			get
			{
				return this._isSuspected;
			}
			set
			{
				if (value != this._isSuspected)
				{
					this._isSuspected = value;
					base.OnPropertyChangedWithValue(value, "IsSuspected");
				}
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0000FFA3 File Offset: 0x0000E1A3
		// (set) Token: 0x060003AB RID: 939 RVA: 0x0000FFAB File Offset: 0x0000E1AB
		[DataSourceProperty]
		public int AlarmProgress
		{
			get
			{
				return this._alarmProgress;
			}
			set
			{
				if (value != this._alarmProgress)
				{
					this._alarmProgress = value;
					base.OnPropertyChangedWithValue(value, "AlarmProgress");
				}
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0000FFC9 File Offset: 0x0000E1C9
		// (set) Token: 0x060003AD RID: 941 RVA: 0x0000FFD1 File Offset: 0x0000E1D1
		[DataSourceProperty]
		public string AlarmState
		{
			get
			{
				return this._alarmState;
			}
			set
			{
				if (value != this._alarmState)
				{
					this._alarmState = value;
					base.OnPropertyChangedWithValue<string>(value, "AlarmState");
				}
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0000FFF4 File Offset: 0x0000E1F4
		// (set) Token: 0x060003AF RID: 943 RVA: 0x0000FFFC File Offset: 0x0000E1FC
		[DataSourceProperty]
		public int WSign
		{
			get
			{
				return this._wSign;
			}
			set
			{
				if (value != this._wSign)
				{
					this._wSign = value;
					base.OnPropertyChangedWithValue(value, "WSign");
				}
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0001001A File Offset: 0x0000E21A
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x00010022 File Offset: 0x0000E222
		[DataSourceProperty]
		public Vec2 ScreenPosition
		{
			get
			{
				return this._screenPosition;
			}
			set
			{
				if (value.x != this._screenPosition.x || value.y != this._screenPosition.y)
				{
					this._screenPosition = value;
					base.OnPropertyChangedWithValue(value, "ScreenPosition");
				}
			}
		}

		// Token: 0x040001D6 RID: 470
		public readonly Agent TargetAgent;

		// Token: 0x040001D7 RID: 471
		private readonly Action<MissionAgentAlarmTargetVM> _onRemove;

		// Token: 0x040001D8 RID: 472
		private float _latestX;

		// Token: 0x040001D9 RID: 473
		private float _latestY;

		// Token: 0x040001DA RID: 474
		private float _latestW;

		// Token: 0x040001DB RID: 475
		private float _wPosAfterPositionCalculation;

		// Token: 0x040001DC RID: 476
		private AlarmedBehaviorGroup _alarmedBehaviorGroupCache;

		// Token: 0x040001DD RID: 477
		private bool _isStealthModeEnabled;

		// Token: 0x040001DE RID: 478
		private bool _isMainAgentInVisibilityRange;

		// Token: 0x040001DF RID: 479
		private bool _isInVision;

		// Token: 0x040001E0 RID: 480
		private bool _isSuspected;

		// Token: 0x040001E1 RID: 481
		private string _alarmState;

		// Token: 0x040001E2 RID: 482
		private int _wSign;

		// Token: 0x040001E3 RID: 483
		private int _alarmProgress;

		// Token: 0x040001E4 RID: 484
		private Vec2 _screenPosition;

		// Token: 0x0200009F RID: 159
		private enum AlarmStateEnum
		{
			// Token: 0x040003E0 RID: 992
			Invalid = -1,
			// Token: 0x040003E1 RID: 993
			None,
			// Token: 0x040003E2 RID: 994
			Default,
			// Token: 0x040003E3 RID: 995
			Cautious,
			// Token: 0x040003E4 RID: 996
			PatrollingCautious,
			// Token: 0x040003E5 RID: 997
			Alarmed
		}
	}
}
