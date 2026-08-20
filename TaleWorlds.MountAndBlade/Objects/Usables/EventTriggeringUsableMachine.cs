using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Objects.Usables
{
	// Token: 0x020003AC RID: 940
	public class EventTriggeringUsableMachine : UsableMachine
	{
		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x0600359F RID: 13727 RVA: 0x000DD07D File Offset: 0x000DB27D
		public TextObject ActionText
		{
			get
			{
				return GameTexts.FindText(this.ActionTextId, null);
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x060035A0 RID: 13728 RVA: 0x000DD08B File Offset: 0x000DB28B
		public TextObject DescriptionText
		{
			get
			{
				return GameTexts.FindText(this.DescriptionTextId, null);
			}
		}

		// Token: 0x060035A1 RID: 13729 RVA: 0x000DD09C File Offset: 0x000DB29C
		protected internal override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(ScriptComponentBehavior.TickRequirement.Tick);
			using (IEnumerator<ScriptComponentBehavior> enumerator = base.GameEntity.GetScriptComponents().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GenericMissionEventScript item;
					if ((item = (enumerator.Current as GenericMissionEventScript)) != null)
					{
						this._genericMissionEvents.Add(item);
					}
				}
			}
		}

		// Token: 0x060035A2 RID: 13730 RVA: 0x000DD10C File Offset: 0x000DB30C
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			for (int i = 0; i < base.StandingPoints.Count; i++)
			{
				if (base.StandingPoints[i].HasUser)
				{
					foreach (GenericMissionEventScript genericMissionEventScript in this._genericMissionEvents)
					{
						if (!genericMissionEventScript.IsDisabled)
						{
							Game.Current.EventManager.TriggerEvent<GenericMissionEvent>(new GenericMissionEvent(genericMissionEventScript.EventId, genericMissionEventScript.Parameter));
						}
					}
				}
			}
		}

		// Token: 0x060035A3 RID: 13731 RVA: 0x000DD1B0 File Offset: 0x000DB3B0
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = GameTexts.FindText("str_key_action", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			textObject.SetTextVariable("ACTION", this.ActionText);
			return textObject;
		}

		// Token: 0x060035A4 RID: 13732 RVA: 0x000DD1FC File Offset: 0x000DB3FC
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return this.DescriptionText;
		}

		// Token: 0x040016C6 RID: 5830
		public string ActivatorAgentTags;

		// Token: 0x040016C7 RID: 5831
		public string ActionTextId;

		// Token: 0x040016C8 RID: 5832
		public string DescriptionTextId;

		// Token: 0x040016C9 RID: 5833
		private List<GenericMissionEventScript> _genericMissionEvents = new List<GenericMissionEventScript>();
	}
}
