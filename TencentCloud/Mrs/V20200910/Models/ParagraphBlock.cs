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

    public class ParagraphBlock : TencentCloud.Common.AbstractModel
    {
        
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
        /// 既往史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainDiseaseHistoryText")]
        public string MainDiseaseHistoryText{ get; set; }

        /// <summary>
        /// 现病史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiseasePresentText")]
        public string DiseasePresentText{ get; set; }

        /// <summary>
        /// 个人史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersonalHistoryText")]
        public string PersonalHistoryText{ get; set; }

        /// <summary>
        /// 月经史
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MenstruallHistoryText")]
        [System.Obsolete]
        public string MenstruallHistoryText{ get; set; }

        /// <summary>
        /// 婚育史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObstericalHistoryText")]
        public string ObstericalHistoryText{ get; set; }

        /// <summary>
        /// 家族史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FamilyHistoryText")]
        public string FamilyHistoryText{ get; set; }

        /// <summary>
        /// 过敏史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllergyHistoryText")]
        public string AllergyHistoryText{ get; set; }

        /// <summary>
        /// 病史信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiseaseHistoryText")]
        public string DiseaseHistoryText{ get; set; }

        /// <summary>
        /// 其它诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtherDiagnosisText")]
        public string OtherDiagnosisText{ get; set; }

        /// <summary>
        /// 体格检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BodyExaminationText")]
        public string BodyExaminationText{ get; set; }

        /// <summary>
        /// 专科检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecialistExaminationText")]
        public string SpecialistExaminationText{ get; set; }

        /// <summary>
        /// 治疗结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TreatmentResultText")]
        public string TreatmentResultText{ get; set; }

        /// <summary>
        /// 月经史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MenstrualHistoryText")]
        public string MenstrualHistoryText{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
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
            this.SetParamSimple(map, prefix + "MainDiseaseHistoryText", this.MainDiseaseHistoryText);
            this.SetParamSimple(map, prefix + "DiseasePresentText", this.DiseasePresentText);
            this.SetParamSimple(map, prefix + "PersonalHistoryText", this.PersonalHistoryText);
            this.SetParamSimple(map, prefix + "MenstruallHistoryText", this.MenstruallHistoryText);
            this.SetParamSimple(map, prefix + "ObstericalHistoryText", this.ObstericalHistoryText);
            this.SetParamSimple(map, prefix + "FamilyHistoryText", this.FamilyHistoryText);
            this.SetParamSimple(map, prefix + "AllergyHistoryText", this.AllergyHistoryText);
            this.SetParamSimple(map, prefix + "DiseaseHistoryText", this.DiseaseHistoryText);
            this.SetParamSimple(map, prefix + "OtherDiagnosisText", this.OtherDiagnosisText);
            this.SetParamSimple(map, prefix + "BodyExaminationText", this.BodyExaminationText);
            this.SetParamSimple(map, prefix + "SpecialistExaminationText", this.SpecialistExaminationText);
            this.SetParamSimple(map, prefix + "TreatmentResultText", this.TreatmentResultText);
            this.SetParamSimple(map, prefix + "MenstrualHistoryText", this.MenstrualHistoryText);
        }
    }
}

