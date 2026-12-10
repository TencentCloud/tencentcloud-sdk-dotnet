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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeCustomRiskRulesResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>风险规则数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>风险规则列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskRuleList")]
        public CustomRiskRuleItem[] RiskRuleList{ get; set; }

        /// <summary>
        /// <p>云厂商选项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderList")]
        public AttributeOptionSet[] ProviderList{ get; set; }

        /// <summary>
        /// <p>资产类型选项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeList")]
        public AttributeOptionSet[] AssetTypeList{ get; set; }

        /// <summary>
        /// <p>安全条款规范</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardNameList")]
        public StandardItem[] StandardNameList{ get; set; }

        /// <summary>
        /// <p>风险等级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleSeverityList")]
        public RuleStatisticsItem[] RuleSeverityList{ get; set; }

        /// <summary>
        /// <p>检查类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckTypeList")]
        public RuleStatisticsItem[] CheckTypeList{ get; set; }

        /// <summary>
        /// <p>安全分类</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassifyList")]
        public RuleStatisticsItem[] ClassifyList{ get; set; }

        /// <summary>
        /// <p>安全规范</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardList")]
        public RuleStatisticsItem[] StandardList{ get; set; }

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
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamArrayObj(map, prefix + "RiskRuleList.", this.RiskRuleList);
            this.SetParamArrayObj(map, prefix + "ProviderList.", this.ProviderList);
            this.SetParamArrayObj(map, prefix + "AssetTypeList.", this.AssetTypeList);
            this.SetParamArrayObj(map, prefix + "StandardNameList.", this.StandardNameList);
            this.SetParamArrayObj(map, prefix + "RuleSeverityList.", this.RuleSeverityList);
            this.SetParamArrayObj(map, prefix + "CheckTypeList.", this.CheckTypeList);
            this.SetParamArrayObj(map, prefix + "ClassifyList.", this.ClassifyList);
            this.SetParamArrayObj(map, prefix + "StandardList.", this.StandardList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

