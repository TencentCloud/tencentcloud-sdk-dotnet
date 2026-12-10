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

namespace TencentCloud.Tcr.V20190924.Models
{
    using System.Collections.Generic;

    public class RetentionPolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>版本保留策略Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionId")]
        public long? RetentionId{ get; set; }

        /// <summary>
        /// <p>命名空间的名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NamespaceName")]
        public string NamespaceName{ get; set; }

        /// <summary>
        /// <p>规则列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionRuleList")]
        public RetentionRule[] RetentionRuleList{ get; set; }

        /// <summary>
        /// <p>高级保留规则列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedRuleItems")]
        public RetentionRuleItem[] AdvancedRuleItems{ get; set; }

        /// <summary>
        /// <p>定期执行方式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CronSetting")]
        public string CronSetting{ get; set; }

        /// <summary>
        /// <p>是否启用规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Disabled")]
        public bool? Disabled{ get; set; }

        /// <summary>
        /// <p>基于当前时间根据cronSetting后下一次任务要执行的时间，仅做参考使用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextExecutionTime")]
        public string NextExecutionTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RetentionId", this.RetentionId);
            this.SetParamSimple(map, prefix + "NamespaceName", this.NamespaceName);
            this.SetParamArrayObj(map, prefix + "RetentionRuleList.", this.RetentionRuleList);
            this.SetParamArrayObj(map, prefix + "AdvancedRuleItems.", this.AdvancedRuleItems);
            this.SetParamSimple(map, prefix + "CronSetting", this.CronSetting);
            this.SetParamSimple(map, prefix + "Disabled", this.Disabled);
            this.SetParamSimple(map, prefix + "NextExecutionTime", this.NextExecutionTime);
        }
    }
}

