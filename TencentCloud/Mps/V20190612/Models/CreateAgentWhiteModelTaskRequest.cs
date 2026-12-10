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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class CreateAgentWhiteModelTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型档位</p><p>枚举值：</p><ul><li>PRO： 极致质量</li><li>FLASH： 均衡主力</li><li>LITE： 快速草稿</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>输入内容片段（至少一项）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public WhiteModelContent[] Content{ get; set; }

        /// <summary>
        /// <p>续写所基于的前一个任务 ID；空表示新建。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviousTaskId")]
        public string PreviousTaskId{ get; set; }

        /// <summary>
        /// <p>画面宽高比，形如 &quot;16:9&quot;， “4:3”， “1:1”；可空。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AspectRatio")]
        public string AspectRatio{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamArrayObj(map, prefix + "Content.", this.Content);
            this.SetParamSimple(map, prefix + "PreviousTaskId", this.PreviousTaskId);
            this.SetParamSimple(map, prefix + "AspectRatio", this.AspectRatio);
        }
    }
}

