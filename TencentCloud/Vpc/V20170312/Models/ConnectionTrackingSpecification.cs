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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class ConnectionTrackingSpecification : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>TCP ESTABLISHED 状态的连接跟踪超时时间，单位：秒。取值范围 [60, 432000]，默认值 1200。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcpEstablishedTimeout")]
        public ulong? TcpEstablishedTimeout{ get; set; }

        /// <summary>
        /// <p>TCP TIME_WAIT 状态的连接跟踪超时时间，单位：秒。取值范围 [10, 120]，默认值 60。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcpTimeWaitTimeout")]
        public ulong? TcpTimeWaitTimeout{ get; set; }

        /// <summary>
        /// <p>TCP CLOSE 状态的连接跟踪超时时间，单位：秒。取值范围 [3, 30]，默认值 10。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcpClosedTimeout")]
        public ulong? TcpClosedTimeout{ get; set; }

        /// <summary>
        /// <p>UDP的连接跟踪超时时间，单位：秒。取值范围 [10, 180]，默认值 180。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UdpTimeout")]
        public ulong? UdpTimeout{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TcpEstablishedTimeout", this.TcpEstablishedTimeout);
            this.SetParamSimple(map, prefix + "TcpTimeWaitTimeout", this.TcpTimeWaitTimeout);
            this.SetParamSimple(map, prefix + "TcpClosedTimeout", this.TcpClosedTimeout);
            this.SetParamSimple(map, prefix + "UdpTimeout", this.UdpTimeout);
        }
    }
}

