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

    public class DescribeExposureStatisticsItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>风险标题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// <p>风险等级</p><p>枚举值：</p><ul><li>emergency： 紧急</li><li>high： 高</li><li>medium： 中</li><li>low： 低</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Severity")]
        public string Severity{ get; set; }

        /// <summary>
        /// <p>风险类型</p><p>枚举值：</p><ul><li>backendhost_high_baseline_risk： 边界后端主机存在弱口令或未授权访问</li><li>all_port_open： 全端口对公网开放</li><li>use_high_risk_port： 使用了高危的端口号</li><li>port_range_open： 按端口范围对公网开放</li><li>waf_access_no_acl： 已接入Waf,未配置回源ACL</li><li>use_unstandard_port： 使用了非标的端口号</li><li>unknown_asset： 发现影子资产</li><li>unaccess_asset： 资产当前无法访问</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public string RuleType{ get; set; }

        /// <summary>
        /// <p>关联风险数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskCount")]
        public ulong? RiskCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "Severity", this.Severity);
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamSimple(map, prefix + "RiskCount", this.RiskCount);
        }
    }
}

