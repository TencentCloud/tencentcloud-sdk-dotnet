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

namespace TencentCloud.Apis.V20240801.Models
{
    using System.Collections.Generic;

    public class PromptModerateConfigDTO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>执行动作</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// <p>响应拦截内容</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InterceptMessage")]
        public string InterceptMessage{ get; set; }

        /// <summary>
        /// <p>检测上下文</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContextScope")]
        public string ContextScope{ get; set; }

        /// <summary>
        /// <p>检测内容类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckTargets")]
        public string[] CheckTargets{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "InterceptMessage", this.InterceptMessage);
            this.SetParamSimple(map, prefix + "ContextScope", this.ContextScope);
            this.SetParamArraySimple(map, prefix + "CheckTargets.", this.CheckTargets);
        }
    }
}

