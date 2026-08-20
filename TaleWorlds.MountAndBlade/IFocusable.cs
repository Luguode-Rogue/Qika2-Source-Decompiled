using System;
using TaleWorlds.Engine;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000373 RID: 883
	public interface IFocusable
	{
		// Token: 0x060032C2 RID: 12994
		void OnFocusGain(Agent userAgent);

		// Token: 0x060032C3 RID: 12995
		void OnFocusLose(Agent userAgent);

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x060032C4 RID: 12996
		FocusableObjectType FocusableObjectType { get; }

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x060032C5 RID: 12997
		bool IsFocusable { get; }

		// Token: 0x060032C6 RID: 12998
		TextObject GetInfoTextForBeingNotInteractable(Agent userAgent);

		// Token: 0x060032C7 RID: 12999
		TextObject GetDescriptionText(WeakGameEntity gameEntity);
	}
}
