/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class TreatmentRecordBlock : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 免疫组化
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Immunohistochemistry")]
        public ImmunohistochemistryBlock Immunohistochemistry{ get; set; }

        /// <summary>
        /// 主诉
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChiefComplaint")]
        public ChiefComplaintBlock ChiefComplaint{ get; set; }

        /// <summary>
        /// 入院情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdmissionCondition")]
        public AdmissionConditionBlock AdmissionCondition{ get; set; }

        /// <summary>
        /// 查体
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BodyExamination")]
        public BodyExaminationBlock BodyExamination{ get; set; }

        /// <summary>
        /// 入院诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdmissionDiagnosis")]
        public AdmissionDiagnosisBlock AdmissionDiagnosis{ get; set; }

        /// <summary>
        /// 入院中医诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdmissionTraditionalDiagnosis")]
        public AdmissionDiagnosisBlock AdmissionTraditionalDiagnosis{ get; set; }

        /// <summary>
        /// 入院西医诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdmissionModernDiagnosis")]
        public AdmissionDiagnosisBlock AdmissionModernDiagnosis{ get; set; }

        /// <summary>
        /// 病理诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathologicalDiagnosis")]
        public PathologicalDiagnosisBlock PathologicalDiagnosis{ get; set; }

        /// <summary>
        /// 现病史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiseasePresent")]
        public DiseasePresentBlock DiseasePresent{ get; set; }

        /// <summary>
        /// 体征
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SymptomsAndSigns")]
        public DiseasePresentBlock SymptomsAndSigns{ get; set; }

        /// <summary>
        /// 辅助检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuxiliaryExamination")]
        public DiseasePresentBlock AuxiliaryExamination{ get; set; }

        /// <summary>
        /// 特殊检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecialistExamination")]
        public DiseasePresentBlock SpecialistExamination{ get; set; }

        /// <summary>
        /// 精神检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MentalExamination")]
        public DiseasePresentBlock MentalExamination{ get; set; }

        /// <summary>
        /// 检查记录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckRecord")]
        public DiseasePresentBlock CheckRecord{ get; set; }

        /// <summary>
        /// 检查结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InspectResult")]
        public DiseasePresentBlock InspectResult{ get; set; }

        /// <summary>
        /// 治疗经过
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckAndTreatmentProcess")]
        public DiseasePresentBlock CheckAndTreatmentProcess{ get; set; }

        /// <summary>
        /// 手术经过
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SurgeryCondition")]
        public SurgeryConditionBlock SurgeryCondition{ get; set; }

        /// <summary>
        /// 切口愈合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncisionHealing")]
        public DiseasePresentBlock IncisionHealing{ get; set; }

        /// <summary>
        /// 出院诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DischargeDiagnosis")]
        public DischargeDiagnosisBlock DischargeDiagnosis{ get; set; }

        /// <summary>
        /// 出院中医诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DischargeTraditionalDiagnosis")]
        public DiseasePresentBlock DischargeTraditionalDiagnosis{ get; set; }

        /// <summary>
        /// 出院西医诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DischargeModernDiagnosis")]
        public DischargeDiagnosisBlock DischargeModernDiagnosis{ get; set; }

        /// <summary>
        /// 出院情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DischargeCondition")]
        public DischargeConditionBlock DischargeCondition{ get; set; }

        /// <summary>
        /// 出院医嘱
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DischargeInstructions")]
        public DiseasePresentBlock DischargeInstructions{ get; set; }

        /// <summary>
        /// 治疗建议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TreatmentSuggestion")]
        public DiseasePresentBlock TreatmentSuggestion{ get; set; }

        /// <summary>
        /// 随访
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FollowUpRequirements")]
        public DiseasePresentBlock FollowUpRequirements{ get; set; }

        /// <summary>
        /// 治疗情况变化
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConditionChanges")]
        public DiseasePresentBlock ConditionChanges{ get; set; }

        /// <summary>
        /// 收缩压
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PulmonaryArterySystolicPressure")]
        public DiseasePresentBlock PulmonaryArterySystolicPressure{ get; set; }

        /// <summary>
        /// bclc分期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BCLC")]
        public DiseasePresentBlock BCLC{ get; set; }

        /// <summary>
        /// PTNM分期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PTNM")]
        public PTNMBlock PTNM{ get; set; }

        /// <summary>
        /// ECOG评分
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ECOG")]
        public DiseasePresentBlock ECOG{ get; set; }

        /// <summary>
        /// NRS评分
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NRS")]
        public DiseasePresentBlock NRS{ get; set; }

        /// <summary>
        /// kps评分
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KPS")]
        public DiseasePresentBlock KPS{ get; set; }

        /// <summary>
        /// 癌症分期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cancerstaging")]
        public ClinicalStaging Cancerstaging{ get; set; }

        /// <summary>
        /// 死亡时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeathDate")]
        public DeathDateBlock DeathDate{ get; set; }

        /// <summary>
        /// 复发日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelapseDate")]
        public RelapseDateBlock RelapseDate{ get; set; }

        /// <summary>
        /// 观察日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObservationDays")]
        public DeathDateBlock ObservationDays{ get; set; }

        /// <summary>
        /// 切口愈合情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncisionHealingText")]
        public string IncisionHealingText{ get; set; }

        /// <summary>
        /// 辅助检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuxiliaryExaminationText")]
        public string AuxiliaryExaminationText{ get; set; }

        /// <summary>
        /// 特殊检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecialExamText")]
        public string SpecialExamText{ get; set; }

        /// <summary>
        /// 门诊诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutpatientDiagnosisText")]
        public string OutpatientDiagnosisText{ get; set; }

        /// <summary>
        /// 入院情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdmissionConditionText")]
        public string AdmissionConditionText{ get; set; }

        /// <summary>
        /// 诊疗经过
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckAndTreatmentProcessText")]
        public string CheckAndTreatmentProcessText{ get; set; }

        /// <summary>
        /// 体征
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SymptomsAndSignsText")]
        public string SymptomsAndSignsText{ get; set; }

        /// <summary>
        /// 出院医嘱
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DischargeInstructionsText")]
        public string DischargeInstructionsText{ get; set; }

        /// <summary>
        /// 入院诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdmissionDiagnosisText")]
        public string AdmissionDiagnosisText{ get; set; }

        /// <summary>
        /// 手术情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SurgeryConditionText")]
        public string SurgeryConditionText{ get; set; }

        /// <summary>
        /// 病理诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathologicalDiagnosisText")]
        public string PathologicalDiagnosisText{ get; set; }

        /// <summary>
        /// 出院情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DischargeConditionText")]
        public string DischargeConditionText{ get; set; }

        /// <summary>
        /// 检查记录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckRecordText")]
        public string CheckRecordText{ get; set; }

        /// <summary>
        /// 主诉
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChiefComplaintText")]
        public string ChiefComplaintText{ get; set; }

        /// <summary>
        /// 出院诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DischargeDiagnosisText")]
        public string DischargeDiagnosisText{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Immunohistochemistry.", this.Immunohistochemistry);
            this.SetParamObj(map, prefix + "ChiefComplaint.", this.ChiefComplaint);
            this.SetParamObj(map, prefix + "AdmissionCondition.", this.AdmissionCondition);
            this.SetParamObj(map, prefix + "BodyExamination.", this.BodyExamination);
            this.SetParamObj(map, prefix + "AdmissionDiagnosis.", this.AdmissionDiagnosis);
            this.SetParamObj(map, prefix + "AdmissionTraditionalDiagnosis.", this.AdmissionTraditionalDiagnosis);
            this.SetParamObj(map, prefix + "AdmissionModernDiagnosis.", this.AdmissionModernDiagnosis);
            this.SetParamObj(map, prefix + "PathologicalDiagnosis.", this.PathologicalDiagnosis);
            this.SetParamObj(map, prefix + "DiseasePresent.", this.DiseasePresent);
            this.SetParamObj(map, prefix + "SymptomsAndSigns.", this.SymptomsAndSigns);
            this.SetParamObj(map, prefix + "AuxiliaryExamination.", this.AuxiliaryExamination);
            this.SetParamObj(map, prefix + "SpecialistExamination.", this.SpecialistExamination);
            this.SetParamObj(map, prefix + "MentalExamination.", this.MentalExamination);
            this.SetParamObj(map, prefix + "CheckRecord.", this.CheckRecord);
            this.SetParamObj(map, prefix + "InspectResult.", this.InspectResult);
            this.SetParamObj(map, prefix + "CheckAndTreatmentProcess.", this.CheckAndTreatmentProcess);
            this.SetParamObj(map, prefix + "SurgeryCondition.", this.SurgeryCondition);
            this.SetParamObj(map, prefix + "IncisionHealing.", this.IncisionHealing);
            this.SetParamObj(map, prefix + "DischargeDiagnosis.", this.DischargeDiagnosis);
            this.SetParamObj(map, prefix + "DischargeTraditionalDiagnosis.", this.DischargeTraditionalDiagnosis);
            this.SetParamObj(map, prefix + "DischargeModernDiagnosis.", this.DischargeModernDiagnosis);
            this.SetParamObj(map, prefix + "DischargeCondition.", this.DischargeCondition);
            this.SetParamObj(map, prefix + "DischargeInstructions.", this.DischargeInstructions);
            this.SetParamObj(map, prefix + "TreatmentSuggestion.", this.TreatmentSuggestion);
            this.SetParamObj(map, prefix + "FollowUpRequirements.", this.FollowUpRequirements);
            this.SetParamObj(map, prefix + "ConditionChanges.", this.ConditionChanges);
            this.SetParamObj(map, prefix + "PulmonaryArterySystolicPressure.", this.PulmonaryArterySystolicPressure);
            this.SetParamObj(map, prefix + "BCLC.", this.BCLC);
            this.SetParamObj(map, prefix + "PTNM.", this.PTNM);
            this.SetParamObj(map, prefix + "ECOG.", this.ECOG);
            this.SetParamObj(map, prefix + "NRS.", this.NRS);
            this.SetParamObj(map, prefix + "KPS.", this.KPS);
            this.SetParamObj(map, prefix + "Cancerstaging.", this.Cancerstaging);
            this.SetParamObj(map, prefix + "DeathDate.", this.DeathDate);
            this.SetParamObj(map, prefix + "RelapseDate.", this.RelapseDate);
            this.SetParamObj(map, prefix + "ObservationDays.", this.ObservationDays);
            this.SetParamSimple(map, prefix + "IncisionHealingText", this.IncisionHealingText);
            this.SetParamSimple(map, prefix + "AuxiliaryExaminationText", this.AuxiliaryExaminationText);
            this.SetParamSimple(map, prefix + "SpecialExamText", this.SpecialExamText);
            this.SetParamSimple(map, prefix + "OutpatientDiagnosisText", this.OutpatientDiagnosisText);
            this.SetParamSimple(map, prefix + "AdmissionConditionText", this.AdmissionConditionText);
            this.SetParamSimple(map, prefix + "CheckAndTreatmentProcessText", this.CheckAndTreatmentProcessText);
            this.SetParamSimple(map, prefix + "SymptomsAndSignsText", this.SymptomsAndSignsText);
            this.SetParamSimple(map, prefix + "DischargeInstructionsText", this.DischargeInstructionsText);
            this.SetParamSimple(map, prefix + "AdmissionDiagnosisText", this.AdmissionDiagnosisText);
            this.SetParamSimple(map, prefix + "SurgeryConditionText", this.SurgeryConditionText);
            this.SetParamSimple(map, prefix + "PathologicalDiagnosisText", this.PathologicalDiagnosisText);
            this.SetParamSimple(map, prefix + "DischargeConditionText", this.DischargeConditionText);
            this.SetParamSimple(map, prefix + "CheckRecordText", this.CheckRecordText);
            this.SetParamSimple(map, prefix + "ChiefComplaintText", this.ChiefComplaintText);
            this.SetParamSimple(map, prefix + "DischargeDiagnosisText", this.DischargeDiagnosisText);
        }
    }
}

