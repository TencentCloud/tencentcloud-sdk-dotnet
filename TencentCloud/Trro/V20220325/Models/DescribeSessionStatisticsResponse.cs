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

namespace TencentCloud.Trro.V20220325.Models
{
    using System.Collections.Generic;

    public class DescribeSessionStatisticsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>会话数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionNum")]
        public ulong? SessionNum{ get; set; }

        /// <summary>
        /// <p>通话时长，单位：分钟</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalDuration")]
        public ulong? TotalDuration{ get; set; }

        /// <summary>
        /// <p>活跃现场设备数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveFieldDeviceNum")]
        public ulong? ActiveFieldDeviceNum{ get; set; }

        /// <summary>
        /// <p>活跃远端设备数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveRemoteDeviceNum")]
        public ulong? ActiveRemoteDeviceNum{ get; set; }

        /// <summary>
        /// <p>优良会话占比，单位：%</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotBadSessionRatio")]
        public ulong? NotBadSessionRatio{ get; set; }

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
            this.SetParamSimple(map, prefix + "SessionNum", this.SessionNum);
            this.SetParamSimple(map, prefix + "TotalDuration", this.TotalDuration);
            this.SetParamSimple(map, prefix + "ActiveFieldDeviceNum", this.ActiveFieldDeviceNum);
            this.SetParamSimple(map, prefix + "ActiveRemoteDeviceNum", this.ActiveRemoteDeviceNum);
            this.SetParamSimple(map, prefix + "NotBadSessionRatio", this.NotBadSessionRatio);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

