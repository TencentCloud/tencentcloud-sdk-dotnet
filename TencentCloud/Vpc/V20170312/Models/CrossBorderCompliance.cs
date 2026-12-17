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

    public class CrossBorderCompliance : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务商，可选值：<code>UNICOM</code>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceProvider")]
        public string ServiceProvider{ get; set; }

        /// <summary>
        /// <p>合规化审批单<code>ID</code>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceId")]
        public ulong? ComplianceId{ get; set; }

        /// <summary>
        /// <p>公司全称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Company")]
        public string Company{ get; set; }

        /// <summary>
        /// <p>统一社会信用代码。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniformSocialCreditCode")]
        public string UniformSocialCreditCode{ get; set; }

        /// <summary>
        /// <p>法定代表人。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LegalPerson")]
        public string LegalPerson{ get; set; }

        /// <summary>
        /// <p>发证机关。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssuingAuthority")]
        public string IssuingAuthority{ get; set; }

        /// <summary>
        /// <p>营业执照。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessLicense")]
        public string BusinessLicense{ get; set; }

        /// <summary>
        /// <p>营业执照住所。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessAddress")]
        public string BusinessAddress{ get; set; }

        /// <summary>
        /// <p>邮编。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostCode")]
        public ulong? PostCode{ get; set; }

        /// <summary>
        /// <p>经办人。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Manager")]
        public string Manager{ get; set; }

        /// <summary>
        /// <p>经办人身份证号。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagerId")]
        public string ManagerId{ get; set; }

        /// <summary>
        /// <p>经办人身份证。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagerIdCard")]
        public string ManagerIdCard{ get; set; }

        /// <summary>
        /// <p>经办人身份证地址。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagerAddress")]
        public string ManagerAddress{ get; set; }

        /// <summary>
        /// <p>经办人联系电话。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagerTelephone")]
        public string ManagerTelephone{ get; set; }

        /// <summary>
        /// <p>电子邮箱。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// <p>服务受理单。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceHandlingForm")]
        public string ServiceHandlingForm{ get; set; }

        /// <summary>
        /// <p>授权函。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationLetter")]
        public string AuthorizationLetter{ get; set; }

        /// <summary>
        /// <p>信息安全承诺书。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SafetyCommitment")]
        public string SafetyCommitment{ get; set; }

        /// <summary>
        /// <p>服务开始时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceStartDate")]
        public string ServiceStartDate{ get; set; }

        /// <summary>
        /// <p>服务截止时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceEndDate")]
        public string ServiceEndDate{ get; set; }

        /// <summary>
        /// <p>状态。待审批：<code>PENDING</code>，已通过：<code>APPROVED</code>，已拒绝：<code>DENY</code>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string State{ get; set; }

        /// <summary>
        /// <p>审批单创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// <p>法定代表人身份证号。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LegalPersonId")]
        public string LegalPersonId{ get; set; }

        /// <summary>
        /// <p>法定代表人身份证。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LegalPersonIdCard")]
        public string LegalPersonIdCard{ get; set; }

        /// <summary>
        /// <p>白名单开关是否开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WhiteListFlag")]
        public bool? WhiteListFlag{ get; set; }

        /// <summary>
        /// <p>账户类型</p><p>枚举值：</p><ul><li>DOMESTIC： 国内站</li><li>INTERNATIONAL： 国际站</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountType")]
        public string AccountType{ get; set; }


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
            this.SetParamSimple(map, prefix + "IssuingAuthority", this.IssuingAuthority);
            this.SetParamSimple(map, prefix + "BusinessLicense", this.BusinessLicense);
            this.SetParamSimple(map, prefix + "BusinessAddress", this.BusinessAddress);
            this.SetParamSimple(map, prefix + "PostCode", this.PostCode);
            this.SetParamSimple(map, prefix + "Manager", this.Manager);
            this.SetParamSimple(map, prefix + "ManagerId", this.ManagerId);
            this.SetParamSimple(map, prefix + "ManagerIdCard", this.ManagerIdCard);
            this.SetParamSimple(map, prefix + "ManagerAddress", this.ManagerAddress);
            this.SetParamSimple(map, prefix + "ManagerTelephone", this.ManagerTelephone);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "ServiceHandlingForm", this.ServiceHandlingForm);
            this.SetParamSimple(map, prefix + "AuthorizationLetter", this.AuthorizationLetter);
            this.SetParamSimple(map, prefix + "SafetyCommitment", this.SafetyCommitment);
            this.SetParamSimple(map, prefix + "ServiceStartDate", this.ServiceStartDate);
            this.SetParamSimple(map, prefix + "ServiceEndDate", this.ServiceEndDate);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "LegalPersonId", this.LegalPersonId);
            this.SetParamSimple(map, prefix + "LegalPersonIdCard", this.LegalPersonIdCard);
            this.SetParamSimple(map, prefix + "WhiteListFlag", this.WhiteListFlag);
            this.SetParamSimple(map, prefix + "AccountType", this.AccountType);
        }
    }
}

