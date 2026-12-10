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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class DescribeApiSecSensitiveRuleListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>是否查询api提取规则策略，true表示查询</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsQueryApiExtractRule")]
        public bool? IsQueryApiExtractRule{ get; set; }

        /// <summary>
        /// <p>是否查询api鉴权规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsQueryApiPrivilegeRule")]
        public bool? IsQueryApiPrivilegeRule{ get; set; }

        /// <summary>
        /// <p>是否查询api场景规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsQueryApiSceneRule")]
        public bool? IsQueryApiSceneRule{ get; set; }

        /// <summary>
        /// <p>查询鉴权配置的时候，该rule只返回鉴权配置的规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// <p>是否查询api自定义事件规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsQueryApiCustomEventRule")]
        public bool? IsQueryApiCustomEventRule{ get; set; }

        /// <summary>
        /// <p>是否查询无效api排除策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsQueryApiExcludeRule")]
        public bool? IsQueryApiExcludeRule{ get; set; }

        /// <summary>
        /// <p>是否查询敏感数据加白规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsQueryApiSensitiveWhiteRule")]
        public bool? IsQueryApiSensitiveWhiteRule{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "IsQueryApiExtractRule", this.IsQueryApiExtractRule);
            this.SetParamSimple(map, prefix + "IsQueryApiPrivilegeRule", this.IsQueryApiPrivilegeRule);
            this.SetParamSimple(map, prefix + "IsQueryApiSceneRule", this.IsQueryApiSceneRule);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "IsQueryApiCustomEventRule", this.IsQueryApiCustomEventRule);
            this.SetParamSimple(map, prefix + "IsQueryApiExcludeRule", this.IsQueryApiExcludeRule);
            this.SetParamSimple(map, prefix + "IsQueryApiSensitiveWhiteRule", this.IsQueryApiSensitiveWhiteRule);
        }
    }
}

