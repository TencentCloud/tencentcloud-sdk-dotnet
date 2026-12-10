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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class DescribeReplayDataRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>应用id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>回放id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplayId")]
        public string ReplayId{ get; set; }

        /// <summary>
        /// <p>session id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>segment id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentId")]
        public long? SegmentId{ get; set; }

        /// <summary>
        /// <p>单个录制分片解压后的最大允许字节数</p><p>取值范围：[1, 8388608]</p><p>单位：字节（Byte）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxDecodedBytes")]
        public long? MaxDecodedBytes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "ReplayId", this.ReplayId);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "SegmentId", this.SegmentId);
            this.SetParamSimple(map, prefix + "MaxDecodedBytes", this.MaxDecodedBytes);
        }
    }
}

