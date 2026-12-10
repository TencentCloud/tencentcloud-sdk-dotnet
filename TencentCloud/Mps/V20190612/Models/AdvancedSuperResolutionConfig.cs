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

    public class AdvancedSuperResolutionConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>能力配置开关，可选值：</p><li>ON：开启；</li><li>OFF：关闭。</li>默认值：ON。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// <p>高级超分类型。</p><p>枚举值：</p><ul><li>standard： 通用超分</li><li>super： 高级超分super版</li><li>ultra： 高级超分ultra版</li><li>fidelity： 高级超分fidelity版</li><li>fidelity_v2： 高级超分fidelity_v2版</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>输出图片模式，默认percent。</p><li> aspect: 超分至指定宽高的较大矩形。</li><li> fixed: 超分至固定宽高，强制缩放。</li><li> percent: 超分倍率，可以为小数。</li>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>超分倍率，可以为小数。<br>注意：当Mode等于percent时使用。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Percent")]
        public float? Percent{ get; set; }

        /// <summary>
        /// <p>目标图片宽度，不能超过4096。<br>注意：当Mode等于aspect或fixed时，优先使用此配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// <p>目标图片高度，不能超过4096。<br>注意：当Mode等于aspect或fixed时，优先使用此配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }

        /// <summary>
        /// <p>目标图片长边长度，不能超过4096。<br>注意：当Mode等于aspect或fixed，且未配置Width和Height字段时使用此配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LongSide")]
        public long? LongSide{ get; set; }

        /// <summary>
        /// <p>目标图片短边长度，不能超过4096。<br>注意：当Mode等于aspect或fixed，且未配置Width和Height字段时使用此配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShortSide")]
        public long? ShortSide{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "Percent", this.Percent);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "LongSide", this.LongSide);
            this.SetParamSimple(map, prefix + "ShortSide", this.ShortSide);
        }
    }
}

