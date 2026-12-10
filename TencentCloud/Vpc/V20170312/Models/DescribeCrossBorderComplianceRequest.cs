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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class DescribeCrossBorderComplianceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// （精确匹配）服务商，可选值：`UNICOM`。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceProvider")]
        public string ServiceProvider{ get; set; }

        /// <summary>
        /// （精确匹配）合规化审批单`ID`。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceId")]
        public ulong? ComplianceId{ get; set; }

        /// <summary>
        /// （模糊查询）公司名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Company")]
        public string Company{ get; set; }

        /// <summary>
        /// （精确匹配）统一社会信用代码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniformSocialCreditCode")]
        public string UniformSocialCreditCode{ get; set; }

        /// <summary>
        /// （模糊查询）法定代表人。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LegalPerson")]
        public string LegalPerson{ get; set; }

        /// <summary>
        /// （精确查询）法人身份证号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LegalPersonId")]
        public string LegalPersonId{ get; set; }

        /// <summary>
        /// （模糊查询）发证机关。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssuingAuthority")]
        public string IssuingAuthority{ get; set; }

        /// <summary>
        /// （模糊查询）营业执照住所。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessAddress")]
        public string BusinessAddress{ get; set; }

        /// <summary>
        /// （精确匹配）邮编。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostCode")]
        public ulong? PostCode{ get; set; }

        /// <summary>
        /// （模糊查询）经办人。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Manager")]
        public string Manager{ get; set; }

        /// <summary>
        /// （精确查询）经办人身份证号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagerId")]
        public string ManagerId{ get; set; }

        /// <summary>
        /// （模糊查询）经办人身份证地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagerAddress")]
        public string ManagerAddress{ get; set; }

        /// <summary>
        /// （精确匹配）经办人联系电话。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagerTelephone")]
        public string ManagerTelephone{ get; set; }

        /// <summary>
        /// （精确匹配）电子邮箱。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// （精确匹配）服务开始日期，如：`2020-07-28`。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceStartDate")]
        public string ServiceStartDate{ get; set; }

        /// <summary>
        /// （精确匹配）服务结束日期，如：`2021-07-28`。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceEndDate")]
        public string ServiceEndDate{ get; set; }

        /// <summary>
        /// （精确匹配）状态。待审批：`PENDING`，通过：`APPROVED `，拒绝：`DENY`。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string State{ get; set; }

        /// <summary>
        /// 偏移量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 返回数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceProvider", this.ServiceProvider);
            this.SetParamSimple(map, prefix + "ComplianceId", this.ComplianceId);
            this.SetParamSimple(map, prefix + "Company", this.Company);
            this.SetParamSimple(map, prefix + "UniformSocialCreditCode", this.UniformSocialCreditCode);
            this.SetParamSimple(map, prefix + "LegalPerson", this.LegalPerson);
            this.SetParamSimple(map, prefix + "LegalPersonId", this.LegalPersonId);
            this.SetParamSimple(map, prefix + "IssuingAuthority", this.IssuingAuthority);
            this.SetParamSimple(map, prefix + "BusinessAddress", this.BusinessAddress);
            this.SetParamSimple(map, prefix + "PostCode", this.PostCode);
            this.SetParamSimple(map, prefix + "Manager", this.Manager);
            this.SetParamSimple(map, prefix + "ManagerId", this.ManagerId);
            this.SetParamSimple(map, prefix + "ManagerAddress", this.ManagerAddress);
            this.SetParamSimple(map, prefix + "ManagerTelephone", this.ManagerTelephone);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "ServiceStartDate", this.ServiceStartDate);
            this.SetParamSimple(map, prefix + "ServiceEndDate", this.ServiceEndDate);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}

