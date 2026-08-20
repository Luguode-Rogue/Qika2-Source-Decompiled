using System;
using System.Collections.Generic;

namespace TaleWorlds.GauntletUI
{
	// Token: 0x02000036 RID: 54
	public class VisualDefinition
	{
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0000FA32 File Offset: 0x0000DC32
		// (set) Token: 0x060003AE RID: 942 RVA: 0x0000FA3A File Offset: 0x0000DC3A
		public string Name { get; private set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060003AF RID: 943 RVA: 0x0000FA43 File Offset: 0x0000DC43
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x0000FA4B File Offset: 0x0000DC4B
		public float TransitionDuration { get; private set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000FA54 File Offset: 0x0000DC54
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x0000FA5C File Offset: 0x0000DC5C
		public float DelayOnBegin { get; private set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x0000FA65 File Offset: 0x0000DC65
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x0000FA6D File Offset: 0x0000DC6D
		public AnimationInterpolation.Type EaseType { get; private set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000FA76 File Offset: 0x0000DC76
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x0000FA7E File Offset: 0x0000DC7E
		public AnimationInterpolation.Function EaseFunction { get; private set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000FA87 File Offset: 0x0000DC87
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x0000FA8F File Offset: 0x0000DC8F
		public Dictionary<string, VisualState> VisualStates { get; private set; }

		// Token: 0x060003B9 RID: 953 RVA: 0x0000FA98 File Offset: 0x0000DC98
		public VisualDefinition(string name, float transitionDuration, float delayOnBegin, AnimationInterpolation.Type easeType, AnimationInterpolation.Function easeFunction)
		{
			this.Name = name;
			this.TransitionDuration = transitionDuration;
			this.DelayOnBegin = delayOnBegin;
			this.EaseType = easeType;
			this.EaseFunction = easeFunction;
			this.VisualStates = new Dictionary<string, VisualState>();
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0000FAD0 File Offset: 0x0000DCD0
		public void AddVisualState(VisualState visualState)
		{
			this.VisualStates.Add(visualState.State, visualState);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0000FAE4 File Offset: 0x0000DCE4
		public VisualState GetVisualState(string state)
		{
			if (this.VisualStates.ContainsKey(state))
			{
				return this.VisualStates[state];
			}
			return null;
		}
	}
}
