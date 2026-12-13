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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class MPSSubtitleBoardConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>字幕压制模块背景配置开关，0关闭，1开启，默认0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleBoardConfigSwitch")]
        public long? SubtitleBoardConfigSwitch{ get; set; }

        /// <summary>
        /// <p>字幕背景底板的x轴坐标位置，取值为整数，单位由 BoardXUnit 指定： - 当 BoardXUnit 为 0（默认，像素）时，取值即像素值，范围为 [-4096,4096]。 - 当 BoardXUnit 为 1（百分比）时，取值表示源视频宽度的百分比，范围为 [-100,100]，例如 10 表示字幕背景底板 x 坐标为源视频宽度的 10%。 默认值：0。 注意：坐标轴原点位于源视频的中轴线底部，字幕底板的基准点在其中轴线底部，参考下图： <img src="https://ie-mps-1258344699.cos.ap-nanjing.tencentcos.cn/common/cloud/mps-demo/102_ai_subtitle/subtitle_style.png" alt="image"></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoardX")]
        public long? BoardX{ get; set; }

        /// <summary>
        /// <p>BoardX单位, 0 像素，1百分比，默认为0，像素</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoardXUnit")]
        public long? BoardXUnit{ get; set; }

        /// <summary>
        /// <p>字幕背景底板的y轴坐标位置，取值为整数，单位由 BoardYUnit 指定： - 当 BoardYUnit 为 0（默认，像素）时，取值即像素值，范围为 [0,4096]。 - 当 BoardYUnit 为 1（百分比）时，取值表示源视频高度的百分比，范围为 [0,100]，例如 10 表示字幕背景底板 y 坐标为源视频高度的 10%。 不传表示不开启字幕背景底板。 注意：坐标轴原点位于源视频的中轴线底部，字幕底板的基准点在其中轴线底部，参考下图： <img src="https://ie-mps-1258344699.cos.ap-nanjing.tencentcos.cn/common/cloud/mps-demo/102_ai_subtitle/subtitle_style.png" alt="image"></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoardY")]
        public long? BoardY{ get; set; }

        /// <summary>
        /// <p>BoardY单位, 0 像素，1百分比，默认为0，像素</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoardYUnit")]
        public long? BoardYUnit{ get; set; }

        /// <summary>
        /// <p>底板的宽度，正整数。 - 代表像素时，取值范围：[0,4096]。 - 代表百分数时，[0, 100]。 开启底板且不填此值时，默认源视频宽像素的90%。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoardWidth")]
        public long? BoardWidth{ get; set; }

        /// <summary>
        /// <p>底板的宽度单位，0 像素，1百分比，默认为0，像素</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoardWidthUnit")]
        public long? BoardWidthUnit{ get; set; }

        /// <summary>
        /// <p>底板的高度，正整数。 - 代表像素时，取值范围：[0,4096]。 - 代表百分数时，[0, 100]。 开启底板且不填此值时，默认为源视频高像素的15%。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoardHeight")]
        public long? BoardHeight{ get; set; }

        /// <summary>
        /// <p>底板的高度单位，0 像素，1百分比，默认为0，像素</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoardHeightUnit")]
        public long? BoardHeightUnit{ get; set; }

        /// <summary>
        /// <p>底板颜色。格式：0xRRGGBB， 默认值：0x000000（黑色）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoardColor")]
        public string BoardColor{ get; set; }

        /// <summary>
        /// <p>字幕背景板透明度，取值范围：[0, 1] <li>0：完全透明</li> <li>1：完全不透明</li> 默认值：0.8。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoardAlpha")]
        public float? BoardAlpha{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubtitleBoardConfigSwitch", this.SubtitleBoardConfigSwitch);
            this.SetParamSimple(map, prefix + "BoardX", this.BoardX);
            this.SetParamSimple(map, prefix + "BoardXUnit", this.BoardXUnit);
            this.SetParamSimple(map, prefix + "BoardY", this.BoardY);
            this.SetParamSimple(map, prefix + "BoardYUnit", this.BoardYUnit);
            this.SetParamSimple(map, prefix + "BoardWidth", this.BoardWidth);
            this.SetParamSimple(map, prefix + "BoardWidthUnit", this.BoardWidthUnit);
            this.SetParamSimple(map, prefix + "BoardHeight", this.BoardHeight);
            this.SetParamSimple(map, prefix + "BoardHeightUnit", this.BoardHeightUnit);
            this.SetParamSimple(map, prefix + "BoardColor", this.BoardColor);
            this.SetParamSimple(map, prefix + "BoardAlpha", this.BoardAlpha);
        }
    }
}

