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

    public class AIGWLLMParamRewriteConfigV2 : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则格式。取值：v2。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Schema")]
        public string Schema{ get; set; }

        /// <summary>
        /// 是否启用参数改写。true 表示启用，false 表示停用。停用后已保存的规则不生效。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// 是否来自旧结构。true 表示该配置或动作由旧结构转换而来，类型为 unset，可以按旧结构写回。不改变 add 和 set 的执行方式。false 表示调用方直接提交的有序规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Legacy")]
        public bool? Legacy{ get; set; }

        /// <summary>
        /// 请求阶段规则列表。最多 32 条。规则位置只允许 req-body 或 req-query。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestRules")]
        public AIGWLLMParamRewriteRuleV2[] RequestRules{ get; set; }

        /// <summary>
        /// 响应阶段规则列表。最多 32 条。规则位置只允许 resp-body。非空数组按元素改写，空数组保持为空数组，空对象可以写入子字段。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseRules")]
        public AIGWLLMParamRewriteRuleV2[] ResponseRules{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Schema", this.Schema);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "Legacy", this.Legacy);
            this.SetParamArrayObj(map, prefix + "RequestRules.", this.RequestRules);
            this.SetParamArrayObj(map, prefix + "ResponseRules.", this.ResponseRules);
        }
    }
}

