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

namespace TencentCloud.Trabbit.V20230418.Models
{
    using System.Collections.Generic;

    public class RabbitMQConnection : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 连接名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionName")]
        public string ConnectionName{ get; set; }

        /// <summary>
        /// 客户端ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeerHost")]
        public string PeerHost{ get; set; }

        /// <summary>
        /// 连接状态，包括 starting、tuning、opening、running、flow、blocking、blocked、closing 和 closed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string State{ get; set; }

        /// <summary>
        /// 连接使用用户
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string User{ get; set; }

        /// <summary>
        /// 是否开启ssl
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSL")]
        public bool? SSL{ get; set; }

        /// <summary>
        /// 连接协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// 连接下的channel数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Channels")]
        public long? Channels{ get; set; }

        /// <summary>
        /// 入流量大小，单位 bytes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncomingBytes")]
        public float? IncomingBytes{ get; set; }

        /// <summary>
        /// 出流量大小，单位bytes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutgoingBytes")]
        public float? OutgoingBytes{ get; set; }

        /// <summary>
        /// 心跳间隔时间，默认60s
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Heartbeat")]
        public ulong? Heartbeat{ get; set; }

        /// <summary>
        /// 一个链接最大的channel数，默认1024
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxChannel")]
        public ulong? MaxChannel{ get; set; }

        /// <summary>
        /// 空闲时间点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdleSince")]
        public string IdleSince{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConnectionName", this.ConnectionName);
            this.SetParamSimple(map, prefix + "PeerHost", this.PeerHost);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "User", this.User);
            this.SetParamSimple(map, prefix + "SSL", this.SSL);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Channels", this.Channels);
            this.SetParamSimple(map, prefix + "IncomingBytes", this.IncomingBytes);
            this.SetParamSimple(map, prefix + "OutgoingBytes", this.OutgoingBytes);
            this.SetParamSimple(map, prefix + "Heartbeat", this.Heartbeat);
            this.SetParamSimple(map, prefix + "MaxChannel", this.MaxChannel);
            this.SetParamSimple(map, prefix + "IdleSince", this.IdleSince);
        }
    }
}

