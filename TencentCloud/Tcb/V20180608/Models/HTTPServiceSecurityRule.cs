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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class HTTPServiceSecurityRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>前端自定义描述，最多 128 字节</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>规则开关：nil/true 启用，false 禁用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>规则类型</p><p>枚举值：</p><ul><li>BASIC： 基础防护</li><li>PRECISE： 精确匹配防护</li></ul><p>默认值：BASIC</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public string RuleType{ get; set; }

        /// <summary>
        /// <p>处置动作</p><p>枚举值：</p><ul><li>DENY： 拦截</li><li>OBSERVE： 观察</li><li>ALLOW： 放行</li></ul><p>默认值：DENY</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// <p>规则优先级，仅 PRECISE 支持 Priority，数值越小优先级越高；同优先级按动作顺序 OBSERVE&gt;ALLOW&gt;DENY</p><p>取值范围：[0, 100]</p><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public ulong? Priority{ get; set; }

        /// <summary>
        /// <p>基础防护与精确匹配统一条件结构；BASIC 仅允许 1 条，PRECISE 最多 20 条</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Conditions")]
        public HTTPServiceSecurityRuleCondition[] Conditions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
            this.SetParamArrayObj(map, prefix + "Conditions.", this.Conditions);
        }
    }
}

