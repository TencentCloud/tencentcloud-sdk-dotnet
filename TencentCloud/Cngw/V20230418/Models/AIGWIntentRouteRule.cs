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

    public class AIGWIntentRouteRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>意图编码</p><p>枚举值：</p><ul><li>Coder： 代码编写</li><li>Math： 数学计算</li><li>Translation： 翻译</li><li>Flash： 快速问答</li><li>Complex： 复杂推理</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentCode")]
        public string IntentCode{ get; set; }

        /// <summary>
        /// <p>模型服务id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceId")]
        public string ModelServiceId{ get; set; }

        /// <summary>
        /// <p>意图ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentId")]
        public string IntentId{ get; set; }

        /// <summary>
        /// <p>意图名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentName")]
        public string IntentName{ get; set; }

        /// <summary>
        /// <p>当前意图路由规则中目标 ModelServiceId 对应的标准模型名称；为空表示未配置。仅对应 TIONE 模型服务时可配置。非空值最长 256 字节，支持中文、英文、数字、下划线和短横线，须以中文、英文或数字开头。同一网关内不同模型 API 不得使用相同的标准模型名称；同一模型 API 内同一模型服务在多处配置时须保持一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardModelName")]
        public string StandardModelName{ get; set; }

        /// <summary>
        /// <p>意图路由的二级路由配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Target")]
        public AIGWIntentRouteTarget Target{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IntentCode", this.IntentCode);
            this.SetParamSimple(map, prefix + "ModelServiceId", this.ModelServiceId);
            this.SetParamSimple(map, prefix + "IntentId", this.IntentId);
            this.SetParamSimple(map, prefix + "IntentName", this.IntentName);
            this.SetParamSimple(map, prefix + "StandardModelName", this.StandardModelName);
            this.SetParamObj(map, prefix + "Target.", this.Target);
        }
    }
}

