using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000372 RID: 882
	public class DuelZoneLandmark : ScriptComponentBehavior, IFocusable
	{
		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x060032BB RID: 12987 RVA: 0x000CF9B4 File Offset: 0x000CDBB4
		public FocusableObjectType FocusableObjectType
		{
			get
			{
				return FocusableObjectType.None;
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x060032BC RID: 12988 RVA: 0x000CF9B7 File Offset: 0x000CDBB7
		public virtual bool IsFocusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x000CF9BA File Offset: 0x000CDBBA
		public void OnFocusGain(Agent userAgent)
		{
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x000CF9BC File Offset: 0x000CDBBC
		public void OnFocusLose(Agent userAgent)
		{
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x000CF9BE File Offset: 0x000CDBBE
		public TextObject GetInfoTextForBeingNotInteractable(Agent userAgent)
		{
			return null;
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x000CF9C1 File Offset: 0x000CDBC1
		public TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return null;
		}

		// Token: 0x04001576 RID: 5494
		public TroopType ZoneTroopType;
	}
}
