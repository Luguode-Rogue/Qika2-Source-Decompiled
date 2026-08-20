using System;
using System.Collections.Generic;
using System.Xml;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000312 RID: 786
	public abstract class MPOnSpawnPerkEffectBase : MPPerkEffectBase, IOnSpawnPerkEffect
	{
		// Token: 0x06002D12 RID: 11538 RVA: 0x000AE580 File Offset: 0x000AC780
		protected override void Deserialize(XmlNode node)
		{
			string text;
			if (node == null)
			{
				text = null;
			}
			else
			{
				XmlAttributeCollection attributes = node.Attributes;
				if (attributes == null)
				{
					text = null;
				}
				else
				{
					XmlAttribute xmlAttribute = attributes["is_disabled_in_warmup"];
					text = ((xmlAttribute != null) ? xmlAttribute.Value : null);
				}
			}
			string text2 = text;
			base.IsDisabledInWarmup = (((text2 != null) ? text2.ToLower() : null) == "true");
			string text3;
			if (node == null)
			{
				text3 = null;
			}
			else
			{
				XmlAttributeCollection attributes2 = node.Attributes;
				if (attributes2 == null)
				{
					text3 = null;
				}
				else
				{
					XmlAttribute xmlAttribute2 = attributes2["target"];
					text3 = ((xmlAttribute2 != null) ? xmlAttribute2.Value : null);
				}
			}
			string text4 = text3;
			this.EffectTarget = MPOnSpawnPerkEffectBase.Target.Any;
			if (text4 != null && !Enum.TryParse<MPOnSpawnPerkEffectBase.Target>(text4, true, out this.EffectTarget))
			{
				this.EffectTarget = MPOnSpawnPerkEffectBase.Target.Any;
				Debug.FailedAssert("provided 'target' is invalid", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Network\\Gameplay\\Perks\\MPOnSpawnPerkEffectBase.cs", "Deserialize", 38);
			}
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x000AE633 File Offset: 0x000AC833
		public virtual float GetTroopCountMultiplier()
		{
			return 0f;
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x000AE63A File Offset: 0x000AC83A
		public virtual int GetExtraTroopCount()
		{
			return 0;
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x000AE63D File Offset: 0x000AC83D
		public virtual List<ValueTuple<EquipmentIndex, EquipmentElement>> GetAlternativeEquipments(bool isPlayer, List<ValueTuple<EquipmentIndex, EquipmentElement>> alternativeEquipments, bool getAll = false)
		{
			return alternativeEquipments;
		}

		// Token: 0x06002D16 RID: 11542 RVA: 0x000AE640 File Offset: 0x000AC840
		public virtual float GetDrivenPropertyBonusOnSpawn(bool isPlayer, DrivenProperty drivenProperty, float baseValue)
		{
			return 0f;
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x000AE647 File Offset: 0x000AC847
		public virtual float GetHitpoints(bool isPlayer)
		{
			return 0f;
		}

		// Token: 0x040011E1 RID: 4577
		protected MPOnSpawnPerkEffectBase.Target EffectTarget;

		// Token: 0x020005FE RID: 1534
		protected enum Target
		{
			// Token: 0x04002050 RID: 8272
			Player,
			// Token: 0x04002051 RID: 8273
			Troops,
			// Token: 0x04002052 RID: 8274
			Any
		}
	}
}
