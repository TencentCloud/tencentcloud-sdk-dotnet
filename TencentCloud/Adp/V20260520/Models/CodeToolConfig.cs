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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class CodeToolConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>代码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public string Code{ get; set; }

        /// <summary>
        /// <p>示例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Example")]
        public ToolExample Example{ get; set; }

        /// <summary>
        /// <p>输入参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Inputs")]
        public RequestParam[] Inputs{ get; set; }

        /// <summary>
        /// <p>输出参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Outputs")]
        public ResponseParam[] Outputs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamObj(map, prefix + "Example.", this.Example);
            this.SetParamArrayObj(map, prefix + "Inputs.", this.Inputs);
            this.SetParamArrayObj(map, prefix + "Outputs.", this.Outputs);
        }
    }
}

