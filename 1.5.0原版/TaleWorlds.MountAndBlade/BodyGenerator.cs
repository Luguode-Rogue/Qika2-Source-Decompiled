using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001EC RID: 492
	public class BodyGenerator
	{
		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001CCB RID: 7371 RVA: 0x000625EC File Offset: 0x000607EC
		// (set) Token: 0x06001CCC RID: 7372 RVA: 0x000625F4 File Offset: 0x000607F4
		public BasicCharacterObject Character { get; private set; }

		// Token: 0x06001CCD RID: 7373 RVA: 0x00062600 File Offset: 0x00060800
		public BodyGenerator(BasicCharacterObject troop)
		{
			this.Character = troop;
			MBDebug.Print("FaceGen set character> character face key: " + troop.GetBodyProperties(troop.Equipment, -1), 0, Debug.DebugColor.White, 17592186044416UL);
			this.Race = this.Character.Race;
			this.IsFemale = this.Character.IsFemale;
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x0006266C File Offset: 0x0006086C
		public FaceGenerationParams InitBodyGenerator(bool isDressed)
		{
			this.CurrentBodyProperties = this.Character.GetBodyProperties(this.Character.Equipment, -1);
			FaceGenerationParams faceGenerationParams = FaceGenerationParams.Create();
			faceGenerationParams.CurrentRace = this.Character.Race;
			faceGenerationParams.CurrentGender = (this.Character.IsFemale ? 1 : 0);
			faceGenerationParams.CurrentAge = this.Character.Age;
			MBBodyProperties.GetParamsFromKey(ref faceGenerationParams, this.CurrentBodyProperties, isDressed && this.Character.Equipment.EarsAreHidden, isDressed && this.Character.Equipment.MouthIsHidden);
			faceGenerationParams.SetRaceGenderAndAdjustParams(faceGenerationParams.CurrentRace, faceGenerationParams.CurrentGender, (int)faceGenerationParams.CurrentAge);
			return faceGenerationParams;
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x0006272C File Offset: 0x0006092C
		public void RefreshFace(FaceGenerationParams faceGenerationParams, bool hasEquipment)
		{
			MBBodyProperties.ProduceNumericKeyWithParams(faceGenerationParams, hasEquipment && this.Character.Equipment.EarsAreHidden, hasEquipment && this.Character.Equipment.MouthIsHidden, ref this.CurrentBodyProperties);
			this.Race = faceGenerationParams.CurrentRace;
			this.IsFemale = (faceGenerationParams.CurrentGender == 1);
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x0006278C File Offset: 0x0006098C
		public void SaveCurrentCharacter()
		{
			this.Character.UpdatePlayerCharacterBodyProperties(this.CurrentBodyProperties, this.Race, this.IsFemale);
		}

		// Token: 0x040009D1 RID: 2513
		public const string FaceGenTeethAnimationName = "facegen_teeth";

		// Token: 0x040009D2 RID: 2514
		public BodyProperties CurrentBodyProperties;

		// Token: 0x040009D3 RID: 2515
		public BodyProperties BodyPropertiesMin;

		// Token: 0x040009D4 RID: 2516
		public BodyProperties BodyPropertiesMax;

		// Token: 0x040009D5 RID: 2517
		public int Race;

		// Token: 0x040009D6 RID: 2518
		public bool IsFemale;
	}
}
