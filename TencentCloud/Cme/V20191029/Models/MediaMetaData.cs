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

namespace TencentCloud.Cme.V20191029.Models
{
    using System.Collections.Generic;

    public class MediaMetaData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>大小。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public ulong? Size{ get; set; }

        /// <summary>
        /// <p>容器类型。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Container")]
        public string Container{ get; set; }

        /// <summary>
        /// <p>视频流码率平均值与音频流码率平均值之和，单位：bps。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bitrate")]
        public ulong? Bitrate{ get; set; }

        /// <summary>
        /// <p>视频流高度的最大值，单位：px。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public ulong? Height{ get; set; }

        /// <summary>
        /// <p>视频流宽度的最大值，单位：px。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public ulong? Width{ get; set; }

        /// <summary>
        /// <p>时长，单位：秒。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public float? Duration{ get; set; }

        /// <summary>
        /// <p>视频拍摄时的选择角度，单位：度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rotate")]
        public long? Rotate{ get; set; }

        /// <summary>
        /// <p>视频流信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoStreamInfoSet")]
        public VideoStreamInfo[] VideoStreamInfoSet{ get; set; }

        /// <summary>
        /// <p>音频流信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioStreamInfoSet")]
        public AudioStreamInfo[] AudioStreamInfoSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "Container", this.Container);
            this.SetParamSimple(map, prefix + "Bitrate", this.Bitrate);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "Rotate", this.Rotate);
            this.SetParamArrayObj(map, prefix + "VideoStreamInfoSet.", this.VideoStreamInfoSet);
            this.SetParamArrayObj(map, prefix + "AudioStreamInfoSet.", this.AudioStreamInfoSet);
        }
    }
}

