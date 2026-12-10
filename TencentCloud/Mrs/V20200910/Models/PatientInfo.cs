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

    public class PatientInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 患者姓名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 患者性别
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sex")]
        public string Sex{ get; set; }

        /// <summary>
        /// 患者年龄
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Age")]
        public string Age{ get; set; }

        /// <summary>
        /// 患者手机号码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string Phone{ get; set; }

        /// <summary>
        /// 患者地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// 患者身份证
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCard")]
        public string IdCard{ get; set; }

        /// <summary>
        /// 健康卡号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCardNo")]
        public string HealthCardNo{ get; set; }

        /// <summary>
        /// 社保卡号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SocialSecurityCardNo")]
        public string SocialSecurityCardNo{ get; set; }

        /// <summary>
        /// 出生日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Birthday")]
        public string Birthday{ get; set; }

        /// <summary>
        /// 民族
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ethnicity")]
        public string Ethnicity{ get; set; }

        /// <summary>
        /// 婚姻状况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Married")]
        public string Married{ get; set; }

        /// <summary>
        /// 职业
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Profession")]
        public string Profession{ get; set; }

        /// <summary>
        /// 教育程度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EducationBackground")]
        public string EducationBackground{ get; set; }

        /// <summary>
        /// 国籍
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nationality")]
        public string Nationality{ get; set; }

        /// <summary>
        /// 籍贯
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BirthPlace")]
        public string BirthPlace{ get; set; }

        /// <summary>
        /// 医保类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MedicalInsuranceType")]
        public string MedicalInsuranceType{ get; set; }

        /// <summary>
        /// 标准化年龄
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgeNorm")]
        public string AgeNorm{ get; set; }

        /// <summary>
        /// 民族。该字段已不再使用，请从Ethnicity取值
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nation")]
        [System.Obsolete]
        public string Nation{ get; set; }

        /// <summary>
        /// 婚姻代码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MarriedCode")]
        public string MarriedCode{ get; set; }

        /// <summary>
        /// 职业代码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProfessionCode")]
        public string ProfessionCode{ get; set; }

        /// <summary>
        /// 居民医保代码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MedicalInsuranceTypeCode")]
        public string MedicalInsuranceTypeCode{ get; set; }

        /// <summary>
        /// 床号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BedNo")]
        public string BedNo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Sex", this.Sex);
            this.SetParamSimple(map, prefix + "Age", this.Age);
            this.SetParamSimple(map, prefix + "Phone", this.Phone);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "IdCard", this.IdCard);
            this.SetParamSimple(map, prefix + "HealthCardNo", this.HealthCardNo);
            this.SetParamSimple(map, prefix + "SocialSecurityCardNo", this.SocialSecurityCardNo);
            this.SetParamSimple(map, prefix + "Birthday", this.Birthday);
            this.SetParamSimple(map, prefix + "Ethnicity", this.Ethnicity);
            this.SetParamSimple(map, prefix + "Married", this.Married);
            this.SetParamSimple(map, prefix + "Profession", this.Profession);
            this.SetParamSimple(map, prefix + "EducationBackground", this.EducationBackground);
            this.SetParamSimple(map, prefix + "Nationality", this.Nationality);
            this.SetParamSimple(map, prefix + "BirthPlace", this.BirthPlace);
            this.SetParamSimple(map, prefix + "MedicalInsuranceType", this.MedicalInsuranceType);
            this.SetParamSimple(map, prefix + "AgeNorm", this.AgeNorm);
            this.SetParamSimple(map, prefix + "Nation", this.Nation);
            this.SetParamSimple(map, prefix + "MarriedCode", this.MarriedCode);
            this.SetParamSimple(map, prefix + "ProfessionCode", this.ProfessionCode);
            this.SetParamSimple(map, prefix + "MedicalInsuranceTypeCode", this.MedicalInsuranceTypeCode);
            this.SetParamSimple(map, prefix + "BedNo", this.BedNo);
        }
    }
}

