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

    public class TreatmentRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 入院
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DmissionCondition")]
        [System.Obsolete]
        public string DmissionCondition{ get; set; }

        /// <summary>
        /// 主诉
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChiefComplaint")]
        public string ChiefComplaint{ get; set; }

        /// <summary>
        /// 现病史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiseasePresent")]
        [System.Obsolete]
        public string DiseasePresent{ get; set; }

        /// <summary>
        /// 主要症状体征
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SymptomsAndSigns")]
        public string SymptomsAndSigns{ get; set; }

        /// <summary>
        /// 辅助检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuxiliaryExamination")]
        public string AuxiliaryExamination{ get; set; }

        /// <summary>
        /// 体格检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BodyExamination")]
        public string BodyExamination{ get; set; }

        /// <summary>
        /// 专科检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecialistExamination")]
        public string SpecialistExamination{ get; set; }

        /// <summary>
        /// 精神检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MentalExamination")]
        public string MentalExamination{ get; set; }

        /// <summary>
        /// 检查记录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckRecord")]
        public string CheckRecord{ get; set; }

        /// <summary>
        /// 化验结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InspectResult")]
        public string InspectResult{ get; set; }

        /// <summary>
        /// 切口愈合情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncisionHealing")]
        public string IncisionHealing{ get; set; }

        /// <summary>
        /// 处理意见
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TreatmentSuggestion")]
        public string TreatmentSuggestion{ get; set; }

        /// <summary>
        /// 门诊随访要求
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FollowUpRequirements")]
        public string FollowUpRequirements{ get; set; }

        /// <summary>
        /// 诊疗经过
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckAndTreatmentProcess")]
        public string CheckAndTreatmentProcess{ get; set; }

        /// <summary>
        /// 手术经过
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SurgeryCondition")]
        public string SurgeryCondition{ get; set; }

        /// <summary>
        /// 入院情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConditionChanges")]
        public string ConditionChanges{ get; set; }

        /// <summary>
        /// 出院情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DischargeCondition")]
        public string DischargeCondition{ get; set; }

        /// <summary>
        /// pTNM信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PTNM")]
        public string PTNM{ get; set; }

        /// <summary>
        /// pTNMM信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PTNMM")]
        public string PTNMM{ get; set; }

        /// <summary>
        /// pTNMN信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PTNMN")]
        public string PTNMN{ get; set; }

        /// <summary>
        /// pTNMT信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PTNMT")]
        public string PTNMT{ get; set; }

        /// <summary>
        /// ECOG信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ECOG")]
        public string ECOG{ get; set; }

        /// <summary>
        /// NRS信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NRS")]
        public string NRS{ get; set; }

        /// <summary>
        /// KPS信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KPS")]
        public string KPS{ get; set; }

        /// <summary>
        /// 死亡日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeathDate")]
        public string DeathDate{ get; set; }

        /// <summary>
        /// 复发日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelapseDate")]
        public string RelapseDate{ get; set; }

        /// <summary>
        /// 观测天数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObservationDays")]
        public string ObservationDays{ get; set; }

        /// <summary>
        /// 入院
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdmissionCondition")]
        public string AdmissionCondition{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DmissionCondition", this.DmissionCondition);
            this.SetParamSimple(map, prefix + "ChiefComplaint", this.ChiefComplaint);
            this.SetParamSimple(map, prefix + "DiseasePresent", this.DiseasePresent);
            this.SetParamSimple(map, prefix + "SymptomsAndSigns", this.SymptomsAndSigns);
            this.SetParamSimple(map, prefix + "AuxiliaryExamination", this.AuxiliaryExamination);
            this.SetParamSimple(map, prefix + "BodyExamination", this.BodyExamination);
            this.SetParamSimple(map, prefix + "SpecialistExamination", this.SpecialistExamination);
            this.SetParamSimple(map, prefix + "MentalExamination", this.MentalExamination);
            this.SetParamSimple(map, prefix + "CheckRecord", this.CheckRecord);
            this.SetParamSimple(map, prefix + "InspectResult", this.InspectResult);
            this.SetParamSimple(map, prefix + "IncisionHealing", this.IncisionHealing);
            this.SetParamSimple(map, prefix + "TreatmentSuggestion", this.TreatmentSuggestion);
            this.SetParamSimple(map, prefix + "FollowUpRequirements", this.FollowUpRequirements);
            this.SetParamSimple(map, prefix + "CheckAndTreatmentProcess", this.CheckAndTreatmentProcess);
            this.SetParamSimple(map, prefix + "SurgeryCondition", this.SurgeryCondition);
            this.SetParamSimple(map, prefix + "ConditionChanges", this.ConditionChanges);
            this.SetParamSimple(map, prefix + "DischargeCondition", this.DischargeCondition);
            this.SetParamSimple(map, prefix + "PTNM", this.PTNM);
            this.SetParamSimple(map, prefix + "PTNMM", this.PTNMM);
            this.SetParamSimple(map, prefix + "PTNMN", this.PTNMN);
            this.SetParamSimple(map, prefix + "PTNMT", this.PTNMT);
            this.SetParamSimple(map, prefix + "ECOG", this.ECOG);
            this.SetParamSimple(map, prefix + "NRS", this.NRS);
            this.SetParamSimple(map, prefix + "KPS", this.KPS);
            this.SetParamSimple(map, prefix + "DeathDate", this.DeathDate);
            this.SetParamSimple(map, prefix + "RelapseDate", this.RelapseDate);
            this.SetParamSimple(map, prefix + "ObservationDays", this.ObservationDays);
            this.SetParamSimple(map, prefix + "AdmissionCondition", this.AdmissionCondition);
        }
    }
}

