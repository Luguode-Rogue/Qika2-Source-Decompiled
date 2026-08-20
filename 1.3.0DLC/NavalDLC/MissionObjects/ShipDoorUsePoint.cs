using System;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.MissionObjects
{
	// Token: 0x020000FE RID: 254
	public class ShipDoorUsePoint : UsableMissionObject
	{
		// Token: 0x06001304 RID: 4868 RVA: 0x0008BB89 File Offset: 0x00089D89
		public ShipDoorUsePoint() : base(false)
		{
			this._actionStringId = string.Empty;
			this._descriptionStringId = string.Empty;
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x0008BBA8 File Offset: 0x00089DA8
		protected override void OnInit()
		{
			base.OnInit();
			this._isEnabled = false;
			this.ActionMessage = GameTexts.FindText(string.IsNullOrEmpty(this._actionStringId) ? "str_open_ship_door" : this._actionStringId, null);
			this.ActionMessage.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			this.DescriptionMessage = GameTexts.FindText(string.IsNullOrEmpty(this._descriptionStringId) ? "str_ui_door" : this._descriptionStringId, null);
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x0008BC35 File Offset: 0x00089E35
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return this.DescriptionMessage;
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x0008BC40 File Offset: 0x00089E40
		public override void OnUse(Agent userAgent, sbyte agentBoneIndex)
		{
			base.OnUse(userAgent, agentBoneIndex);
			if (userAgent.IsMainAgent)
			{
				string eventFullName = "event:/mission/movement/foley/door_open";
				Vec3 position = userAgent.Position;
				SoundManager.StartOneShotEvent(eventFullName, position);
				userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x0008BC79 File Offset: 0x00089E79
		public override void OnUseStopped(Agent userAgent, bool isSuccessful, int preferenceIndex)
		{
			base.OnUseStopped(userAgent, isSuccessful, preferenceIndex);
			if (this.LockUserFrames || this.LockUserPositions)
			{
				userAgent.ClearTargetFrame();
			}
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x0008BC9A File Offset: 0x00089E9A
		public override bool IsDisabledForAgent(Agent agent)
		{
			return !this._isEnabled && !agent.IsMainAgent;
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x0008BCB0 File Offset: 0x00089EB0
		public override bool IsUsableByAgent(Agent userAgent)
		{
			return this._isEnabled && userAgent.IsMainAgent && base.GameEntity.GlobalPosition.Distance(Agent.Main.Position) <= 2f;
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x0008BCFC File Offset: 0x00089EFC
		public void SetShipDoorUsePointEnabled(bool isEnabled)
		{
			if (this._isEnabled != isEnabled || this._highlight == null)
			{
				this._isEnabled = isEnabled;
				if (this._highlight == null)
				{
					foreach (WeakGameEntity weakEntity in base.GameEntity.GetChildren())
					{
						if (weakEntity.HasTag("ship_door_highlight"))
						{
							this._highlight = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
						}
					}
				}
				GameEntity highlight = this._highlight;
				if (highlight == null)
				{
					return;
				}
				highlight.SetVisibilityExcludeParents(false);
			}
		}

		// Token: 0x04000AD9 RID: 2777
		private const string ShipDoorHighlightTag = "ship_door_highlight";

		// Token: 0x04000ADA RID: 2778
		private GameEntity _highlight;

		// Token: 0x04000ADB RID: 2779
		private bool _isEnabled;

		// Token: 0x04000ADC RID: 2780
		[EditableScriptComponentVariable(true, "ActionStringId")]
		private string _actionStringId;

		// Token: 0x04000ADD RID: 2781
		[EditableScriptComponentVariable(true, "DescriptionStringId")]
		private string _descriptionStringId;
	}
}
