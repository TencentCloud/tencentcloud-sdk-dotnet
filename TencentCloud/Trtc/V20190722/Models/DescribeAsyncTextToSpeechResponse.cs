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

    public class DescribeAsyncTextToSpeechResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务状态</p><ul><li>Processing，处理中</li><li>Success，任务成功</li><li>Failed，任务失败</li><li>Expired，任务过期</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>音频下载url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioDownloadUrl")]
        public string AudioDownloadUrl{ get; set; }

        /// <summary>
        /// <p>字幕下载url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleDownloadUrl")]
        public string SubtitleDownloadUrl{ get; set; }

        /// <summary>
        /// <p>音频时长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalDurationMs")]
        public ulong? TotalDurationMs{ get; set; }

        /// <summary>
        /// <p>分段文本对应的结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentResults")]
        public AsyncTTSSegmentResult[] SegmentResults{ get; set; }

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
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "AudioDownloadUrl", this.AudioDownloadUrl);
            this.SetParamSimple(map, prefix + "SubtitleDownloadUrl", this.SubtitleDownloadUrl);
            this.SetParamSimple(map, prefix + "TotalDurationMs", this.TotalDurationMs);
            this.SetParamArrayObj(map, prefix + "SegmentResults.", this.SegmentResults);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

