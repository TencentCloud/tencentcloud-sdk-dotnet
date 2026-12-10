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

namespace TencentCloud.Cloudapp.V20220530.Models
{
    using System.Collections.Generic;

    public class License : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>License ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseId")]
        public string LicenseId{ get; set; }

        /// <summary>
        /// <p>软件授权模式。<table><thead><tr><th>枚举值</th><th>说明</th></tr></thead><tbody><tr><td>Permanent</td><td>永久授权。该授权不受有效期限制。</td></tr><tr><td>Subscription</td><td>订阅授权。授权如果过了有效期，则会进入过期状态。</td></tr><tr><td>Accept</td><td>验收期授权。用于需要验收的软件处于验收期间的授权，授权如果过了验收有效期，则会进入过期状态。</td></tr></tbody></table></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseMode")]
        public string LicenseMode{ get; set; }

        /// <summary>
        /// <p>软件的授权状态。<table><thead><tr><th>枚举值</th><th>说明</th></tr></thead><tbody><tr><td>Issued</td><td>已颁发，等待激活。一般来说，如果软件已经在运行，不会出现该状态。</td></tr><tr><td>Active</td><td>授权在有效期内，这是软件运行期间最常见的状态。</td></tr><tr><td>Expired</td><td>授权已过期。订阅类的软件授权有有效期，如果服务器时间已晚于有效期，则会进入过期状态。</td></tr><tr><td>Isolated</td><td>授权已隔离。有截止日期的授权，当用户授权到期时，先进入此状态，用户可以去续费，超过7天不续费则授权进入Destroyed状态。</td></tr><tr><td>Destroyed</td><td>授权已失效/销毁。用户如果退货软件，则授权会自动失效。</td></tr></tbody></table></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseStatus")]
        public string LicenseStatus{ get; set; }

        /// <summary>
        /// <p>软件供应方 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderId")]
        public ulong? ProviderId{ get; set; }

        /// <summary>
        /// <p>软件包 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SoftwarePackageId")]
        public string SoftwarePackageId{ get; set; }

        /// <summary>
        /// <p>软件包版本。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SoftwarePackageVersion")]
        public string SoftwarePackageVersion{ get; set; }

        /// <summary>
        /// <p>被授权的用户 UIN。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedUserUin")]
        public string AuthorizedUserUin{ get; set; }

        /// <summary>
        /// <p>被授权的应用实例 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedCloudappId")]
        public string AuthorizedCloudappId{ get; set; }

        /// <summary>
        /// <p>被授权的角色 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedCloudappRoleId")]
        public string AuthorizedCloudappRoleId{ get; set; }

        /// <summary>
        /// <p>被授权的软件规格，具体字段请参考结构SaleParam</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedSpecification")]
        public SaleParam[] AuthorizedSpecification{ get; set; }

        /// <summary>
        /// <p>被授权的软件的计费模式。<table><thead><tr><th>枚举值</th><th>说明</th></tr></thead><tbody><tr><td>1</td><td>线上计费，软件的授权从腾讯云线上购买，支持续费、退款等操作。</td></tr><tr><td>2</td><td>线下计费，软件的授权线下签订合同购买，定向客户交付，无法从线上续费和退款。</td></tr><tr><td>4</td><td>免费</td></tr></tbody></table></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingMode")]
        public long? BillingMode{ get; set; }

        /// <summary>
        /// <p>授权时长（单位由LifeSpanUnit确定，枚举值有Y年/M月/D日三种）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifeSpan")]
        public long? LifeSpan{ get; set; }

        /// <summary>
        /// <p>授权颁发时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssueDate")]
        public string IssueDate{ get; set; }

        /// <summary>
        /// <p>授权激活时间，如从未激活则返回 null。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActivationDate")]
        public string ActivationDate{ get; set; }

        /// <summary>
        /// <p>授权过期时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpirationDate")]
        public string ExpirationDate{ get; set; }

        /// <summary>
        /// <p>授权时长单位，枚举值有Y年/M月/D日三种</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifeSpanUnit")]
        public string LifeSpanUnit{ get; set; }

        /// <summary>
        /// <p>授权的类型：Standard正式版/Development开发版/Trial体验版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseType")]
        public string LicenseType{ get; set; }

        /// <summary>
        /// <p>授权的层级：Master 主授权；Child 子授权/增强型授权</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseLevel")]
        public string LicenseLevel{ get; set; }

        /// <summary>
        /// <p>License 内容信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseData")]
        public LicenseData LicenseData{ get; set; }

        /// <summary>
        /// <p>License 颁发地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssueURL")]
        public string IssueURL{ get; set; }

        /// <summary>
        /// <p>商品供应商 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderUin")]
        public string ProviderUin{ get; set; }

        /// <summary>
        /// <p>License 创建来源 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateSource")]
        public string CreateSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LicenseId", this.LicenseId);
            this.SetParamSimple(map, prefix + "LicenseMode", this.LicenseMode);
            this.SetParamSimple(map, prefix + "LicenseStatus", this.LicenseStatus);
            this.SetParamSimple(map, prefix + "ProviderId", this.ProviderId);
            this.SetParamSimple(map, prefix + "SoftwarePackageId", this.SoftwarePackageId);
            this.SetParamSimple(map, prefix + "SoftwarePackageVersion", this.SoftwarePackageVersion);
            this.SetParamSimple(map, prefix + "AuthorizedUserUin", this.AuthorizedUserUin);
            this.SetParamSimple(map, prefix + "AuthorizedCloudappId", this.AuthorizedCloudappId);
            this.SetParamSimple(map, prefix + "AuthorizedCloudappRoleId", this.AuthorizedCloudappRoleId);
            this.SetParamArrayObj(map, prefix + "AuthorizedSpecification.", this.AuthorizedSpecification);
            this.SetParamSimple(map, prefix + "BillingMode", this.BillingMode);
            this.SetParamSimple(map, prefix + "LifeSpan", this.LifeSpan);
            this.SetParamSimple(map, prefix + "IssueDate", this.IssueDate);
            this.SetParamSimple(map, prefix + "ActivationDate", this.ActivationDate);
            this.SetParamSimple(map, prefix + "ExpirationDate", this.ExpirationDate);
            this.SetParamSimple(map, prefix + "LifeSpanUnit", this.LifeSpanUnit);
            this.SetParamSimple(map, prefix + "LicenseType", this.LicenseType);
            this.SetParamSimple(map, prefix + "LicenseLevel", this.LicenseLevel);
            this.SetParamObj(map, prefix + "LicenseData.", this.LicenseData);
            this.SetParamSimple(map, prefix + "IssueURL", this.IssueURL);
            this.SetParamSimple(map, prefix + "ProviderUin", this.ProviderUin);
            this.SetParamSimple(map, prefix + "CreateSource", this.CreateSource);
        }
    }
}

