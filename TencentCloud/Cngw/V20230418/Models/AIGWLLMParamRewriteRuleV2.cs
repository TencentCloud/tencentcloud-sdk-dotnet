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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWLLMParamRewriteRuleV2 : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 位置。规则取值：
        /// - req-body：请求 Body
        /// - req-query：请求 Query
        /// - resp-body：响应 Body
        /// 条件还可以取 req-header、resp-header。请求阶段只能使用请求侧位置，响应阶段只能使用响应侧位置。Header 键名不区分大小写。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }

        /// <summary>
        /// 匹配条件列表。最多 5 条，全部满足才执行。条件按改写前的原始内容判断。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Conditions")]
        public AIGWLLMParamRewriteCondition[] Conditions{ get; set; }

        /// <summary>
        /// 动作列表。按数组顺序执行，后一条可以看到前一条的写入结果。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Actions")]
        public AIGWLLMParamRewriteAction[] Actions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Location", this.Location);
            this.SetParamArrayObj(map, prefix + "Conditions.", this.Conditions);
            this.SetParamArrayObj(map, prefix + "Actions.", this.Actions);
        }
    }
}

