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

    public class AiExpansionConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>能力配置开关，可选值：  ON：开启； OFF：关闭。 默认值：ON。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// <p>扩图目标比例，需与 Width 或 Height 之一搭配使用，用于推算另一边（Width、Height 都指定时忽略）</p><p>入参限制：当前支持&quot;1:1&quot; &quot;3:2&quot; &quot;2:3&quot; &quot;3:4&quot; &quot;4:3&quot; &quot;4:5&quot; &quot;5:4&quot; &quot;9:16&quot; &quot;16:9&quot; &quot;21:9&quot;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AspectRatio")]
        public string AspectRatio{ get; set; }

        /// <summary>
        /// <p>目标宽度，需与 Height 或 AspectRatio 搭配使用。 宽、高中较短的一边不能超过 2048（最大 4096×2048）</p><p>取值范围：[128, 4096]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// <p>目标高度。需与 Width 或 AspectRatio 搭配使用。 宽、高中较短的一边不能超过 2048（最大 4096×2048）</p><p>取值范围：[128, 4096]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "AspectRatio", this.AspectRatio);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
        }
    }
}

