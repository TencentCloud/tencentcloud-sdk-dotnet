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

namespace TencentCloud.Keewidb.V20220308.Models
{
    using System.Collections.Generic;

    public class DescribeInstanceNodeInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Proxy 节点数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyCount")]
        public long? ProxyCount{ get; set; }

        /// <summary>
        /// Proxy 节点信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Proxy")]
        public ProxyNodeInfo[] Proxy{ get; set; }

        /// <summary>
        /// Redis 节点数量。该参数仅为产品兼容性而保留，并不具有实际意义，可忽略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedisCount")]
        public long? RedisCount{ get; set; }

        /// <summary>
        /// Redis 节点信息。该参数仅为产品兼容性而保留，并不具有实际意义，可忽略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Redis")]
        public RedisNodeInfo[] Redis{ get; set; }

        /// <summary>
        /// Tendis 节点数量。该参数仅为产品兼容性而保留，并不具有实际意义，可忽略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TendisCount")]
        public long? TendisCount{ get; set; }

        /// <summary>
        /// Tendis 节点信息。该参数仅为产品兼容性而保留，并不具有实际意义，可忽略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tendis")]
        public InstanceNodeInfo[] Tendis{ get; set; }

        /// <summary>
        /// KeewiDB 节点数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeeWiDBCount")]
        public long? KeeWiDBCount{ get; set; }

        /// <summary>
        /// KeewiDB 节点信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeeWiDB")]
        public InstanceNodeInfo[] KeeWiDB{ get; set; }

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
            this.SetParamSimple(map, prefix + "ProxyCount", this.ProxyCount);
            this.SetParamArrayObj(map, prefix + "Proxy.", this.Proxy);
            this.SetParamSimple(map, prefix + "RedisCount", this.RedisCount);
            this.SetParamArrayObj(map, prefix + "Redis.", this.Redis);
            this.SetParamSimple(map, prefix + "TendisCount", this.TendisCount);
            this.SetParamArrayObj(map, prefix + "Tendis.", this.Tendis);
            this.SetParamSimple(map, prefix + "KeeWiDBCount", this.KeeWiDBCount);
            this.SetParamArrayObj(map, prefix + "KeeWiDB.", this.KeeWiDB);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

