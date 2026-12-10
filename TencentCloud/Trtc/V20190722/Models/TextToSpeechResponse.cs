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

    public class TextToSpeechResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Base64编码的音频数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Audio")]
        public string Audio{ get; set; }

        /// <summary>
        /// <p>字幕对齐数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alignments")]
        public AlignmentItem[] Alignments{ get; set; }

        /// <summary>
        /// <p>音频时长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalDurationMs")]
        public ulong? TotalDurationMs{ get; set; }

        /// <summary>
        /// <p>&lt;p&gt;扩展信息&lt;p&gt;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraInfo")]
        public string ExtraInfo{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Audio", this.Audio);
            this.SetParamArrayObj(map, prefix + "Alignments.", this.Alignments);
            this.SetParamSimple(map, prefix + "TotalDurationMs", this.TotalDurationMs);
            this.SetParamSimple(map, prefix + "ExtraInfo", this.ExtraInfo);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

