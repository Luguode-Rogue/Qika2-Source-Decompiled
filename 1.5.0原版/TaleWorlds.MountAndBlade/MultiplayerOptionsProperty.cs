using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000325 RID: 805
	[AttributeUsage(AttributeTargets.Field)]
	public class MultiplayerOptionsProperty : Attribute
	{
		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06002DFA RID: 11770 RVA: 0x000B2216 File Offset: 0x000B0416
		public bool HasBounds
		{
			get
			{
				return this.BoundsMax > this.BoundsMin;
			}
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x000B2228 File Offset: 0x000B0428
		public MultiplayerOptionsProperty(MultiplayerOptions.OptionValueType optionValueType, MultiplayerOptionsProperty.ReplicationOccurrence replicationOccurrence, string description = null, int boundsMin = 0, int boundsMax = 0, string[] validGameModes = null, bool hasMultipleSelections = false, Type enumType = null)
		{
			this.OptionValueType = optionValueType;
			this.Replication = replicationOccurrence;
			this.Description = description;
			this.BoundsMin = boundsMin;
			this.BoundsMax = boundsMax;
			this.ValidGameModes = validGameModes;
			this.HasMultipleSelections = hasMultipleSelections;
			this.EnumType = enumType;
		}

		// Token: 0x0400121C RID: 4636
		public readonly MultiplayerOptions.OptionValueType OptionValueType;

		// Token: 0x0400121D RID: 4637
		public readonly MultiplayerOptionsProperty.ReplicationOccurrence Replication;

		// Token: 0x0400121E RID: 4638
		public readonly string Description;

		// Token: 0x0400121F RID: 4639
		public readonly int BoundsMin;

		// Token: 0x04001220 RID: 4640
		public readonly int BoundsMax;

		// Token: 0x04001221 RID: 4641
		public readonly string[] ValidGameModes;

		// Token: 0x04001222 RID: 4642
		public readonly bool HasMultipleSelections;

		// Token: 0x04001223 RID: 4643
		public readonly Type EnumType;

		// Token: 0x0200060B RID: 1547
		public enum ReplicationOccurrence
		{
			// Token: 0x04002070 RID: 8304
			Never,
			// Token: 0x04002071 RID: 8305
			AtMapLoad,
			// Token: 0x04002072 RID: 8306
			Immediately
		}
	}
}
