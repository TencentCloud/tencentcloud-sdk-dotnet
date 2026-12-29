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

    public class AdaptiveDynamicStreamingTaskInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>转自适应码流模板 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public ulong? Definition{ get; set; }

        /// <summary>
        /// <p>水印列表，支持多张图片或文字水印，最大可支持 10 张。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WatermarkSet")]
        public WatermarkInput[] WatermarkSet{ get; set; }

        /// <summary>
        /// <p>溯源水印。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceWatermark")]
        public TraceWatermarkInput TraceWatermark{ get; set; }

        /// <summary>
        /// <p>版权水印。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CopyRightWatermark")]
        public CopyRightWatermarkInput CopyRightWatermark{ get; set; }

        /// <summary>
        /// <p>数字水印。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlindWatermark")]
        public BlindWatermarkInput BlindWatermark{ get; set; }

        /// <summary>
        /// <p>外挂字幕列表，元素为字幕 ID，支持多个字幕，最大可支持16个。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleSet")]
        public string[] SubtitleSet{ get; set; }

        /// <summary>
        /// <p>字幕压制信息列表。最大可支持 2 个。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleInfoSet")]
        public SubtitleInfoInput[] SubtitleInfoSet{ get; set; }

        /// <summary>
        /// <p>第三方DRM加密信息。暂不支持任务流的方式使用第三方DRM信息发起任务。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrmInfo")]
        public ThirdPartyDrmInfo DrmInfo{ get; set; }

        /// <summary>
        /// <p>输出文件的保存路径。可以使用以下变量名：</p><ul><li><code>{inputName}</code>: 源对象文件名，不含扩展名</li><li><code>{inputFormat}</code>: 源对象文件扩展名，不含 <code>.</code></li><li><code>{format}</code>: 产物扩展名，不含 <code>.</code></li><li><code>{definition}</code>:此子任务使用的处理模板 ID</li><li><code>{inputFileId}</code>: 源媒资的 FileId</li></ul><p>需要设置OutputAsIndependentMedia=ON<br>需要与 <a href="https://cloud.tencent.com/document/product/266/126825">FileID + Path 模式</a>的应用配合使用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputObjectPath")]
        public string OutputObjectPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamArrayObj(map, prefix + "WatermarkSet.", this.WatermarkSet);
            this.SetParamObj(map, prefix + "TraceWatermark.", this.TraceWatermark);
            this.SetParamObj(map, prefix + "CopyRightWatermark.", this.CopyRightWatermark);
            this.SetParamObj(map, prefix + "BlindWatermark.", this.BlindWatermark);
            this.SetParamArraySimple(map, prefix + "SubtitleSet.", this.SubtitleSet);
            this.SetParamArrayObj(map, prefix + "SubtitleInfoSet.", this.SubtitleInfoSet);
            this.SetParamObj(map, prefix + "DrmInfo.", this.DrmInfo);
            this.SetParamSimple(map, prefix + "OutputObjectPath", this.OutputObjectPath);
        }
    }
}

