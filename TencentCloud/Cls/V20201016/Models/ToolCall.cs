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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class ToolCall : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>工具调用id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>工具调用类型，当前只支持function</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>具体的function调用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Function")]
        public ToolCallFunction Function{ get; set; }

        /// <summary>
        /// <p>索引值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public ulong? Index{ get; set; }

        /// <summary>
        /// <p>模型返回的思考签名，执行工具后需在后续请求中原样回传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThoughtSignature")]
        public string ThoughtSignature{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "Function.", this.Function);
            this.SetParamSimple(map, prefix + "Index", this.Index);
            this.SetParamSimple(map, prefix + "ThoughtSignature", this.ThoughtSignature);
        }
    }
}

