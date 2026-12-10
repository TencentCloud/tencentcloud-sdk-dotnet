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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class ClassicalHealth : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 后端服务的内网 IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IP")]
        public string IP{ get; set; }

        /// <summary>
        /// 后端服务的端口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// 负载均衡的监听端口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerPort")]
        public long? ListenerPort{ get; set; }

        /// <summary>
        /// 转发协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// 健康检查结果，1 表示健康，0 表示不健康
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthStatus")]
        public long? HealthStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IP", this.IP);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "ListenerPort", this.ListenerPort);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "HealthStatus", this.HealthStatus);
        }
    }
}

