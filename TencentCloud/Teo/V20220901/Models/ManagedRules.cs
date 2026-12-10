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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class ManagedRules : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>托管规则是否开启。取值有：<li>on：开启，所有托管规则按配置生效；</li><li>off：关闭，所有托管规则不生效。</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public string Enabled{ get; set; }

        /// <summary>
        /// <p>评估模式是否开启，仅在 Enabled 参数为 on 时有效。取值有：<li>on：开启，表示所有托管规则以观察模式生效；</li><li>off：关闭，表示所有托管规则以实际配置生效。</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectionOnly")]
        public string DetectionOnly{ get; set; }

        /// <summary>
        /// <p>托管规则深度分析选项是否开启，仅在 Enabled 参数为 on 时有效。取值有：<li>on：开启，对请求进行深度分析后进行处理；</li><li>off：关闭，对请求不进行深度分析，直接进行处理。</li> <br>此参数待废弃，深度分析规则开关迁移至 SemanticAnalysisRules.Enabled 参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SemanticAnalysis")]
        public string SemanticAnalysis{ get; set; }

        /// <summary>
        /// <p>深度分析配置选项，识别请求中的恶意行为（如：SQL 注入，XSS 攻击等），对恶意请求进行日志记录和拦截。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SemanticAnalysisRules")]
        public SemanticAnalysisRules SemanticAnalysisRules{ get; set; }

        /// <summary>
        /// <p>托管规则自动更新选项。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoUpdate")]
        public ManagedRuleAutoUpdate AutoUpdate{ get; set; }

        /// <summary>
        /// <p>托管规则组的配置。如果此结构传空数组或 GroupId 未包含在列表内将按照默认方式处理。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagedRuleGroups")]
        public ManagedRuleGroup[] ManagedRuleGroups{ get; set; }

        /// <summary>
        /// <p>高频扫描防护配置选项，当某一访客的请求频繁命中「配置为拦截」的托管规则时，在一段时间内封禁该访客所有请求。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrequentScanningProtection")]
        public FrequentScanningProtection FrequentScanningProtection{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "DetectionOnly", this.DetectionOnly);
            this.SetParamSimple(map, prefix + "SemanticAnalysis", this.SemanticAnalysis);
            this.SetParamObj(map, prefix + "SemanticAnalysisRules.", this.SemanticAnalysisRules);
            this.SetParamObj(map, prefix + "AutoUpdate.", this.AutoUpdate);
            this.SetParamArrayObj(map, prefix + "ManagedRuleGroups.", this.ManagedRuleGroups);
            this.SetParamObj(map, prefix + "FrequentScanningProtection.", this.FrequentScanningProtection);
        }
    }
}

