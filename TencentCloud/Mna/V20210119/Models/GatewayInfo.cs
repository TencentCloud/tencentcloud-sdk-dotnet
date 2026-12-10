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

namespace TencentCloud.Mna.V20210119.Models
{
    using System.Collections.Generic;

    public class GatewayInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网关ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>网关名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayName")]
        public string GatewayName{ get; set; }

        /// <summary>
        /// <p>创建时间，单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// <p>网关状态。0：正常，1：异常</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>网关实例数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceSize")]
        public long? InstanceSize{ get; set; }

        /// <summary>
        /// <p>网关内网IP。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayIp")]
        public string GatewayIp{ get; set; }

        /// <summary>
        /// <p>用户名。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// <p>网关接入token。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Token")]
        public string Token{ get; set; }

        /// <summary>
        /// <p>网关注册URL。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegisterCenterUrl")]
        public string RegisterCenterUrl{ get; set; }

        /// <summary>
        /// <p>网关上报URL。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TelemetryUrl")]
        public string TelemetryUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "GatewayName", this.GatewayName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "InstanceSize", this.InstanceSize);
            this.SetParamSimple(map, prefix + "GatewayIp", this.GatewayIp);
            this.SetParamSimple(map, prefix + "Username", this.Username);
            this.SetParamSimple(map, prefix + "Token", this.Token);
            this.SetParamSimple(map, prefix + "RegisterCenterUrl", this.RegisterCenterUrl);
            this.SetParamSimple(map, prefix + "TelemetryUrl", this.TelemetryUrl);
        }
    }
}

