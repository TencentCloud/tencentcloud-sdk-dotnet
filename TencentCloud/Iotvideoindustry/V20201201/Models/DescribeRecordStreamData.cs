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

namespace TencentCloud.Iotvideoindustry.V20201201.Models
{
    using System.Collections.Generic;

    public class DescribeRecordStreamData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Rtsp地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RtspAddr")]
        public string RtspAddr{ get; set; }

        /// <summary>
        /// Rtmp地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RtmpAddr")]
        public string RtmpAddr{ get; set; }

        /// <summary>
        /// Hls地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HlsAddr")]
        public string HlsAddr{ get; set; }

        /// <summary>
        /// Flv地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlvAddr")]
        public string FlvAddr{ get; set; }

        /// <summary>
        /// 流Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StreamId")]
        public string StreamId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RtspAddr", this.RtspAddr);
            this.SetParamSimple(map, prefix + "RtmpAddr", this.RtmpAddr);
            this.SetParamSimple(map, prefix + "HlsAddr", this.HlsAddr);
            this.SetParamSimple(map, prefix + "FlvAddr", this.FlvAddr);
            this.SetParamSimple(map, prefix + "StreamId", this.StreamId);
        }
    }
}

