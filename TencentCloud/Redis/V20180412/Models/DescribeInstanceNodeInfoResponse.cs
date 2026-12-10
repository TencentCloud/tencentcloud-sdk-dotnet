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

namespace TencentCloud.Redis.V20180412.Models
{
    using System.Collections.Generic;

    public class DescribeInstanceNodeInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Proxy节点数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyCount")]
        public long? ProxyCount{ get; set; }

        /// <summary>
        /// Proxy节点信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Proxy")]
        public ProxyNodes[] Proxy{ get; set; }

        /// <summary>
        /// Redis节点数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedisCount")]
        public long? RedisCount{ get; set; }

        /// <summary>
        /// Redis节点信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Redis")]
        public RedisNodes[] Redis{ get; set; }

        /// <summary>
        /// 该参数不再使用，请忽略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TendisCount")]
        public long? TendisCount{ get; set; }

        /// <summary>
        /// 该参数不再使用，请忽略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tendis")]
        public TendisNodes[] Tendis{ get; set; }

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
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

