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

    public class TranscodeTaskInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>视频转码模板 ID。</p>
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
        /// <p>马赛克列表，最大可支持 10 张。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MosaicSet")]
        public MosaicInput[] MosaicSet{ get; set; }

        /// <summary>
        /// <p>片头片尾列表，支持多片头片尾，最大可支持 10 个。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadTailSet")]
        public HeadTailTaskInput[] HeadTailSet{ get; set; }

        /// <summary>
        /// <p>转码后的视频的起始时间偏移，单位：秒。</p><li>不填或填0，表示转码后的视频从原始视频的起始位置开始；</li><li>当数值大于0时（假设为 n），表示转码后的视频从原始视频的第 n 秒位置开始；</li><li>当数值小于0时（假设为 -n），表示转码后的视频从原始视频结束 n 秒前的位置开始。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTimeOffset")]
        public float? StartTimeOffset{ get; set; }

        /// <summary>
        /// <p>转码后视频的终止时间偏移，单位：秒。</p><li>不填或填0，表示转码后的视频持续到原始视频的末尾终止；</li><li>当数值大于0时（假设为 n），表示转码后的视频持续到原始视频第 n 秒时终止；</li><li>当数值小于0时（假设为 -n），表示转码后的视频持续到原始视频结束 n 秒前终止。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTimeOffset")]
        public float? EndTimeOffset{ get; set; }

        /// <summary>
        /// <p>自定义视频转码参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverrideParameter")]
        public OverrideTranscodeParameter OverrideParameter{ get; set; }

        /// <summary>
        /// <p>字幕压制信息列表。最大可支持 2 个。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleInfoSet")]
        public SubtitleInfoInput[] SubtitleInfoSet{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "MosaicSet.", this.MosaicSet);
            this.SetParamArrayObj(map, prefix + "HeadTailSet.", this.HeadTailSet);
            this.SetParamSimple(map, prefix + "StartTimeOffset", this.StartTimeOffset);
            this.SetParamSimple(map, prefix + "EndTimeOffset", this.EndTimeOffset);
            this.SetParamObj(map, prefix + "OverrideParameter.", this.OverrideParameter);
            this.SetParamArrayObj(map, prefix + "SubtitleInfoSet.", this.SubtitleInfoSet);
            this.SetParamSimple(map, prefix + "OutputObjectPath", this.OutputObjectPath);
        }
    }
}

