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

    public class AiComposeConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>能力配置开关。</p><li>ON：开启（默认值）；</li><li>OFF：关闭。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// <p>合成模型。可选值：compose-1.0-lite（默认值，可不传）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>画布定义。可省略：省略时取 ZIndex 最小的图层（底层图层）的自然尺寸。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Canvas")]
        public ImageComposeCanvas Canvas{ get; set; }

        /// <summary>
        /// <p>图层列表，图层的唯一来源。至少 1 层、最多 20 层。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Layers")]
        public ImageComposeLayer[] Layers{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamObj(map, prefix + "Canvas.", this.Canvas);
            this.SetParamArrayObj(map, prefix + "Layers.", this.Layers);
        }
    }
}

