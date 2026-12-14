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

    public class SandboxStat : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>沙箱模块名</p><p>枚举值：</p><ul><li>ACL：访问控制</li><li>DLP：数据防泄漏</li><li>LLM_AUDIT：LLM 审计</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>已开启规则数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleEnabledCount")]
        public long? RuleEnabledCount{ get; set; }

        /// <summary>
        /// <p>规则总数，即未删除的自定义规则数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleCount")]
        public long? RuleCount{ get; set; }

        /// <summary>
        /// <p>已生效资产数，即至少被该模块一条已开启的主机规则覆盖的主机数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetEnabledCount")]
        public long? AssetEnabledCount{ get; set; }

        /// <summary>
        /// <p>资产总数，即 AI Agent 主机数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCount")]
        public long? AssetCount{ get; set; }

        /// <summary>
        /// <p>未处理告警数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertCount")]
        public long? AlertCount{ get; set; }

        /// <summary>
        /// <p>今日新增告警数，按告警首次产生时间统计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertNewCount")]
        public long? AlertNewCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "RuleEnabledCount", this.RuleEnabledCount);
            this.SetParamSimple(map, prefix + "RuleCount", this.RuleCount);
            this.SetParamSimple(map, prefix + "AssetEnabledCount", this.AssetEnabledCount);
            this.SetParamSimple(map, prefix + "AssetCount", this.AssetCount);
            this.SetParamSimple(map, prefix + "AlertCount", this.AlertCount);
            this.SetParamSimple(map, prefix + "AlertNewCount", this.AlertNewCount);
        }
    }
}

