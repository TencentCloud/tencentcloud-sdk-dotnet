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

    public class SemanticAnalysisRules : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>深度分析规则是否开启。取值有：<li>on：开启，深度分析规则生效；</li><li>off：关闭，深度分析规则不生效。</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public string Enabled{ get; set; }

        /// <summary>
        /// <p>深度分析下规则项的具体配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleActions")]
        public ManagedRuleAction[] RuleActions{ get; set; }

        /// <summary>
        /// <p>深度分析配置信息，仅出参使用。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaData")]
        public ManagedRuleGroupMeta MetaData{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamArrayObj(map, prefix + "RuleActions.", this.RuleActions);
            this.SetParamObj(map, prefix + "MetaData.", this.MetaData);
        }
    }
}

