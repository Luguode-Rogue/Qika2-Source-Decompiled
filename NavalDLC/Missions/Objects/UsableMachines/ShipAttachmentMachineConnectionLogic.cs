using System;
using TaleWorlds.Engine;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B5 RID: 181
	public class ShipAttachmentMachineConnectionLogic : ScriptComponentBehavior
	{
		// Token: 0x06000DFB RID: 3579 RVA: 0x0006DDA0 File Offset: 0x0006BFA0
		private void FillAttachmentMachinesList()
		{
			this._ownerShip = base.GameEntity.Root.GetFirstScriptOfType<MissionShip>();
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x0006DDC9 File Offset: 0x0006BFC9
		protected override void OnInit()
		{
			base.OnInit();
			this.FillAttachmentMachinesList();
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0006DDD7 File Offset: 0x0006BFD7
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0006DDDC File Offset: 0x0006BFDC
		protected override void OnTick(float dt)
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.AttachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling && shipAttachmentMachine.CurrentAttachment.ShouldLookForBetterConnections())
				{
					ShipAttachmentPointMachine attachmentTarget = shipAttachmentMachine.CurrentAttachment.AttachmentTarget;
					MissionShip ownerShip = attachmentTarget.OwnerShip;
					float num = ShipAttachmentMachine.ComputePotentialAttachmentValue(shipAttachmentMachine, attachmentTarget, false, false, true);
					if (num > 0f)
					{
						float num2 = num * 1.2f;
						ShipAttachmentPointMachine shipAttachmentPointMachine = null;
						foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in ownerShip.AttachmentPointMachines)
						{
							if (attachmentTarget != shipAttachmentPointMachine2 && shipAttachmentPointMachine2.CurrentAttachment == null)
							{
								ShipAttachmentMachine linkedAttachmentMachine = shipAttachmentPointMachine2.LinkedAttachmentMachine;
								if (((linkedAttachmentMachine != null) ? linkedAttachmentMachine.CurrentAttachment : null) == null)
								{
									float num3 = ShipAttachmentMachine.ComputePotentialAttachmentValue(shipAttachmentMachine, attachmentTarget, true, true, false);
									if (num3 > num2)
									{
										num2 = num3;
										shipAttachmentPointMachine = shipAttachmentPointMachine2;
									}
								}
							}
						}
						if (shipAttachmentPointMachine != null)
						{
							shipAttachmentMachine.CurrentAttachment.Destroy();
							shipAttachmentMachine.ConnectWithAttachmentPointMachine(shipAttachmentPointMachine, false, false, false);
						}
					}
				}
			}
		}

		// Token: 0x040008CE RID: 2254
		private MissionShip _ownerShip;
	}
}
