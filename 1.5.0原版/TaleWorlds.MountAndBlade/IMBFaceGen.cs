using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001BB RID: 443
	[ScriptingInterfaceBase]
	internal interface IMBFaceGen
	{
		// Token: 0x06001916 RID: 6422
		[EngineMethod("get_num_editable_deform_keys", false, null, false)]
		int GetNumEditableDeformKeys(int race, bool initialGender, float age);

		// Token: 0x06001917 RID: 6423
		[EngineMethod("get_params_from_key", false, null, false)]
		void GetParamsFromKey(ref FaceGenerationParams faceGenerationParams, ref BodyProperties bodyProperties, bool earsAreHidden, bool mouthHidden);

		// Token: 0x06001918 RID: 6424
		[EngineMethod("get_params_max", false, null, false)]
		void GetParamsMax(int race, int curGender, float curAge, ref int hairNum, ref int beardNum, ref int faceTextureNum, ref int mouthTextureNum, ref int faceTattooNum, ref int soundNum, ref int eyebrowNum, ref float scale);

		// Token: 0x06001919 RID: 6425
		[EngineMethod("get_zero_probabilities", false, null, false)]
		void GetZeroProbabilities(int race, int curGender, float curAge, ref float tattooZeroProbability);

		// Token: 0x0600191A RID: 6426
		[EngineMethod("produce_numeric_key_with_params", false, null, false)]
		void ProduceNumericKeyWithParams(ref FaceGenerationParams faceGenerationParams, bool earsAreHidden, bool mouthIsHidden, ref BodyProperties bodyProperties);

		// Token: 0x0600191B RID: 6427
		[EngineMethod("produce_numeric_key_with_default_values", false, null, false)]
		void ProduceNumericKeyWithDefaultValues(ref BodyProperties initialBodyProperties, bool earsAreHidden, bool mouthIsHidden, int race, int gender, float age);

		// Token: 0x0600191C RID: 6428
		[EngineMethod("transform_face_keys_to_default_face", false, null, false)]
		void TransformFaceKeysToDefaultFace(ref FaceGenerationParams faceGenerationParams);

		// Token: 0x0600191D RID: 6429
		[EngineMethod("get_random_body_properties", false, null, false)]
		void GetRandomBodyProperties(int race, int gender, ref BodyProperties bodyPropertiesMin, ref BodyProperties bodyPropertiesMax, int hairCoverType, int seed, string hairTags, string beardTags, string tatooTags, float variationAmount, ref BodyProperties outBodyProperties);

		// Token: 0x0600191E RID: 6430
		[EngineMethod("enforce_constraints", false, null, false)]
		bool EnforceConstraints(ref FaceGenerationParams faceGenerationParams);

		// Token: 0x0600191F RID: 6431
		[EngineMethod("get_deform_key_data", false, null, false)]
		void GetDeformKeyData(int keyNo, ref DeformKeyData deformKeyData, int race, int gender, float age);

		// Token: 0x06001920 RID: 6432
		[EngineMethod("get_face_gen_instances_length", false, null, false)]
		int GetFaceGenInstancesLength(int race, int gender, float age);

		// Token: 0x06001921 RID: 6433
		[EngineMethod("get_scale", false, null, false)]
		float GetScaleFromKey(int race, int gender, ref BodyProperties initialBodyProperties);

		// Token: 0x06001922 RID: 6434
		[EngineMethod("get_voice_records_count", false, null, false)]
		int GetVoiceRecordsCount(int race, int curGender, float age);

		// Token: 0x06001923 RID: 6435
		[EngineMethod("get_hair_color_count", false, null, false)]
		int GetHairColorCount(int race, int curGender, float age);

		// Token: 0x06001924 RID: 6436
		[EngineMethod("get_hair_color_gradient_points", false, null, false)]
		void GetHairColorGradientPoints(int race, int curGender, float age, Vec3[] colors);

		// Token: 0x06001925 RID: 6437
		[EngineMethod("get_tatoo_color_count", false, null, false)]
		int GetTatooColorCount(int race, int curGender, float age);

		// Token: 0x06001926 RID: 6438
		[EngineMethod("get_tatoo_color_gradient_points", false, null, false)]
		void GetTatooColorGradientPoints(int race, int curGender, float age, Vec3[] colors);

		// Token: 0x06001927 RID: 6439
		[EngineMethod("get_skin_color_count", false, null, false)]
		int GetSkinColorCount(int race, int curGender, float age);

		// Token: 0x06001928 RID: 6440
		[EngineMethod("get_maturity_type", false, null, false)]
		int GetMaturityType(float age);

		// Token: 0x06001929 RID: 6441
		[EngineMethod("flush_face_cache", false, null, false)]
		void FlushFaceCache();

		// Token: 0x0600192A RID: 6442
		[EngineMethod("get_voice_type_usable_for_player_data", false, null, false)]
		void GetVoiceTypeUsableForPlayerData(int race, int curGender, float age, bool[] aiArray);

		// Token: 0x0600192B RID: 6443
		[EngineMethod("get_skin_color_gradient_points", false, null, false)]
		void GetSkinColorGradientPoints(int race, int curGender, float age, Vec3[] colors);

		// Token: 0x0600192C RID: 6444
		[EngineMethod("get_race_ids", false, null, false)]
		string GetRaceIds();

		// Token: 0x0600192D RID: 6445
		[EngineMethod("get_hair_indices_by_tag", false, null, false)]
		string GetHairIndicesByTag(int race, int curGender, float age, string tag);

		// Token: 0x0600192E RID: 6446
		[EngineMethod("get_facial_indices_by_tag", false, null, false)]
		string GetFacialIndicesByTag(int race, int curGender, float age, string tag);

		// Token: 0x0600192F RID: 6447
		[EngineMethod("get_tattoo_indices_by_tag", false, null, false)]
		string GetTattooIndicesByTag(int race, int curGender, float age, string tag);
	}
}
