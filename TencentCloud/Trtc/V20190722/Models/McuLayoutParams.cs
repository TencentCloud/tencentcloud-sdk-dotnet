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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class McuLayoutParams : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>布局模式：动态布局（1：悬浮布局（默认），2：屏幕分享布局，3：九宫格布局），静态布局（4：自定义布局）。最多支持混入16路音视频流，如果用户只上行音频，也会被算作一路；自定义布局中，如果子画面只设置占位图，也被算作一路。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MixLayoutMode")]
        public ulong? MixLayoutMode{ get; set; }

        /// <summary>
        /// <p>纯音频上行是否占布局位置，只在动态布局中有效。0表示纯音频不占布局位置，1表示纯音频占布局位置，不填默认为0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PureAudioHoldPlaceMode")]
        public ulong? PureAudioHoldPlaceMode{ get; set; }

        /// <summary>
        /// <p>自定义模板中有效，指定用户视频在混合画面中的位置，最多支持设置16个输入流。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MixLayoutList")]
        public McuLayout[] MixLayoutList{ get; set; }

        /// <summary>
        /// <p>指定动态布局中悬浮布局和屏幕分享布局的大画面信息，只在悬浮布局和屏幕分享布局有效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxVideoUser")]
        public MaxVideoUser MaxVideoUser{ get; set; }

        /// <summary>
        /// <p>屏幕分享模板、悬浮模板、九宫格模版有效，画面在输出时的显示模式：0为裁剪，1为缩放，2为缩放并显示黑底</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenderMode")]
        public ulong? RenderMode{ get; set; }

        /// <summary>
        /// <p>是否保留上行sei，1：保留 0：不保留，只对动态布局生效，自定义布局不生效</p><p>取值范围：[0, 1]</p><p>默认值：1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableStreamSEI")]
        public ulong? EnableStreamSEI{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MixLayoutMode", this.MixLayoutMode);
            this.SetParamSimple(map, prefix + "PureAudioHoldPlaceMode", this.PureAudioHoldPlaceMode);
            this.SetParamArrayObj(map, prefix + "MixLayoutList.", this.MixLayoutList);
            this.SetParamObj(map, prefix + "MaxVideoUser.", this.MaxVideoUser);
            this.SetParamSimple(map, prefix + "RenderMode", this.RenderMode);
            this.SetParamSimple(map, prefix + "EnableStreamSEI", this.EnableStreamSEI);
        }
    }
}

