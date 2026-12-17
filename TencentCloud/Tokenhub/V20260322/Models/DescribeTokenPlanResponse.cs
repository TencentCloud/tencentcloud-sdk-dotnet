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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class DescribeTokenPlanResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>套餐 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeamId")]
        public string TeamId{ get; set; }

        /// <summary>
        /// <p>套餐名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>主账号 APP ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>主账号 UIN。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>状态。取值：enable（启用）、disable（停用）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>关停原因。取值：取值：NORMAL（套餐正常）、ISOLATED（隔离/欠费）、FROZEN（冻结）、EXHAUSTED（额度耗尽）、DESTROYED（已销毁）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StopReason")]
        public string StopReason{ get; set; }

        /// <summary>
        /// <p>可创建APIKey 上限。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyMax")]
        public long? ApiKeyMax{ get; set; }

        /// <summary>
        /// <p>云计费预付费资源包 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrepayResourceID")]
        public string PrepayResourceID{ get; set; }

        /// <summary>
        /// <p>创建人，子账号创建的套餐将展示子账号UIN。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// <p>创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>更新时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }

        /// <summary>
        /// <p>套餐包基本信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageInfo")]
        public TokenPlanPackageInfo PackageInfo{ get; set; }

        /// <summary>
        /// <p>自动续费标识。取值：0（手动续费）、1（自动续费）、2（明确不自动续费）。未绑定预付费资源时不返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenewFlag")]
        public long? AutoRenewFlag{ get; set; }

        /// <summary>
        /// <p>降配预检信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DowngradeSpec")]
        public TokenPlanDowngradeSpec DowngradeSpec{ get; set; }

        /// <summary>
        /// <p>当前已创建的 API Key 数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyCount")]
        public long? ApiKeyCount{ get; set; }

        /// <summary>
        /// <p>当前周期 Token 用量明细</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenSummary")]
        public TokenSummary TokenSummary{ get; set; }

        /// <summary>
        /// <p>套餐类型。取值：enterprise（企业版专业套餐）、enterprise-auto（企业版轻享套餐）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductType")]
        public string ProductType{ get; set; }

        /// <summary>
        /// <p>套餐规格规则状态。取值：locked（已锁定，用 SpecChargeMin／SpecChargeStep 选档）、legacy（未记录规则，沿用账号配置）、error（读取失败，不得回退账号配置）。</p><p>枚举值：</p><ul><li>locked： 已锁定，用 SpecChargeMin／SpecChargeStep 选档</li><li>legacy： 未记录规则，沿用账号配置</li><li>error： 读取失败，不得回退账号配置</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecRuleStatus")]
        public string SpecRuleStatus{ get; set; }

        /// <summary>
        /// <p>套餐购买时可锁定的最低规格，即该套餐可购买的最低积分额度。后续运营调整客户配置不影响本套餐。仅当 SpecRuleStatus 为 locked 时返回。</p><p>单位：积分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecChargeMin")]
        public long? SpecChargeMin{ get; set; }

        /// <summary>
        /// <p>套餐购买时刻锁定的递增步长，即相邻两个合法档位之间的积分差值。后续运营调整客户配置不影响本套餐。仅当 SpecRuleStatus 为 locked 时返回。</p><p>单位：积分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecChargeStep")]
        public long? SpecChargeStep{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TeamId", this.TeamId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StopReason", this.StopReason);
            this.SetParamSimple(map, prefix + "ApiKeyMax", this.ApiKeyMax);
            this.SetParamSimple(map, prefix + "PrepayResourceID", this.PrepayResourceID);
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
            this.SetParamObj(map, prefix + "PackageInfo.", this.PackageInfo);
            this.SetParamSimple(map, prefix + "AutoRenewFlag", this.AutoRenewFlag);
            this.SetParamObj(map, prefix + "DowngradeSpec.", this.DowngradeSpec);
            this.SetParamSimple(map, prefix + "ApiKeyCount", this.ApiKeyCount);
            this.SetParamObj(map, prefix + "TokenSummary.", this.TokenSummary);
            this.SetParamSimple(map, prefix + "ProductType", this.ProductType);
            this.SetParamSimple(map, prefix + "SpecRuleStatus", this.SpecRuleStatus);
            this.SetParamSimple(map, prefix + "SpecChargeMin", this.SpecChargeMin);
            this.SetParamSimple(map, prefix + "SpecChargeStep", this.SpecChargeStep);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

