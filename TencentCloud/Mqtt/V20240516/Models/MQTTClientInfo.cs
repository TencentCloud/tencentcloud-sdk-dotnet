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

namespace TencentCloud.Mqtt.V20240516.Models
{
    using System.Collections.Generic;

    public class MQTTClientInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 客户端ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientId")]
        public string ClientId{ get; set; }

        /// <summary>
        /// 客户端网络地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientAddress")]
        public string ClientAddress{ get; set; }

        /// <summary>
        /// MQTT 协议版本
        /// 3：表示MQTT 3.1版本
        /// 4：表示 MQTT 3.1.1
        /// 5：表示MQTT 5.0协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtocolVersion")]
        public long? ProtocolVersion{ get; set; }

        /// <summary>
        /// 保持连接时间，单位：秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keepalive")]
        public long? Keepalive{ get; set; }

        /// <summary>
        /// 连接状态，CONNECTED 已连接，DISCONNECTED 未连接
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionStatus")]
        public string ConnectionStatus{ get; set; }

        /// <summary>
        /// 客户端创建时间，毫秒级时间戳 。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// 上次建立连接时间，毫秒级时间戳 。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectTime")]
        public long? ConnectTime{ get; set; }

        /// <summary>
        /// 上次断开连接时间，仅对持久会话（cleanSession=false）并且客户端当前未连接时有意义，毫秒级时间戳 。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisconnectTime")]
        public long? DisconnectTime{ get; set; }

        /// <summary>
        /// 客户端的订阅列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MQTTClientSubscriptions")]
        public MQTTClientSubscription[] MQTTClientSubscriptions{ get; set; }

        /// <summary>
        /// clean-session标志，在客户端使用mqtt5协议时，该字段即clean-start
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CleanSession")]
        public bool? CleanSession{ get; set; }

        /// <summary>
        /// MQTT5协议：expireIntervalInSeconds
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireIntervalInSeconds")]
        public long? ExpireIntervalInSeconds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClientId", this.ClientId);
            this.SetParamSimple(map, prefix + "ClientAddress", this.ClientAddress);
            this.SetParamSimple(map, prefix + "ProtocolVersion", this.ProtocolVersion);
            this.SetParamSimple(map, prefix + "Keepalive", this.Keepalive);
            this.SetParamSimple(map, prefix + "ConnectionStatus", this.ConnectionStatus);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ConnectTime", this.ConnectTime);
            this.SetParamSimple(map, prefix + "DisconnectTime", this.DisconnectTime);
            this.SetParamArrayObj(map, prefix + "MQTTClientSubscriptions.", this.MQTTClientSubscriptions);
            this.SetParamSimple(map, prefix + "CleanSession", this.CleanSession);
            this.SetParamSimple(map, prefix + "ExpireIntervalInSeconds", this.ExpireIntervalInSeconds);
        }
    }
}

