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

namespace TencentCloud.Trocket.V20230308.Models
{
    using System.Collections.Generic;

    public class ProducerInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 客户端ID	
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientId")]
        public string ClientId{ get; set; }

        /// <summary>
        /// 客户端IP	
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientIp")]
        public string ClientIp{ get; set; }

        /// <summary>
        /// 客户端语言 
        /// - JAVA((byte) 0)
        /// - CPP((byte) 1) 
        /// - DOTNET((byte) 2) 
        /// - PYTHON((byte) 3)
        /// - DELPHI((byte) 4)
        /// - ERLANG((byte) 5)
        /// - RUBY((byte) 6)
        /// - OTHER((byte) 7)
        /// - HTTP((byte) 8)
        /// - GO((byte) 9)
        /// - PHP((byte) 10)
        /// - OMS((byte) 11)
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Language")]
        public string Language{ get; set; }

        /// <summary>
        /// 客户端版本	
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// 最后生产时间，**Unix时间戳（秒）**
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastUpdateTimestamp")]
        public ulong? LastUpdateTimestamp{ get; set; }

        /// <summary>
        /// 生产者客户端协议类型，枚举如下：
        /// 
        /// - grpc：GRpc协议
        /// - remoting：Remoting协议
        /// - http：HTTP协议
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelProtocol")]
        public string ChannelProtocol{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClientId", this.ClientId);
            this.SetParamSimple(map, prefix + "ClientIp", this.ClientIp);
            this.SetParamSimple(map, prefix + "Language", this.Language);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "LastUpdateTimestamp", this.LastUpdateTimestamp);
            this.SetParamSimple(map, prefix + "ChannelProtocol", this.ChannelProtocol);
        }
    }
}

