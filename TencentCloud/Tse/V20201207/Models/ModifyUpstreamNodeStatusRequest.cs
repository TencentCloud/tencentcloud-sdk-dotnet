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

namespace TencentCloud.Tse.V20201207.Models
{
    using System.Collections.Generic;

    public class ModifyUpstreamNodeStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 网关实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// 服务名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// 访问IP地址或域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }

        /// <summary>
        /// 访问端口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// HEALTHY或UNHEALTHY
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "Host", this.Host);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

