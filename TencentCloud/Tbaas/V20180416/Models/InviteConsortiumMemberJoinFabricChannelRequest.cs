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

namespace TencentCloud.Tbaas.V20180416.Models
{
    using System.Collections.Generic;

    public class InviteConsortiumMemberJoinFabricChannelRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网络ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>通道ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public long? ChannelId{ get; set; }

        /// <summary>
        /// <p>联盟成员AppId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsortiumMemberAppId")]
        public string ConsortiumMemberAppId{ get; set; }

        /// <summary>
        /// <p>限制共识节点（Orderer）数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitOrdererCount")]
        public long? LimitOrdererCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ConsortiumMemberAppId", this.ConsortiumMemberAppId);
            this.SetParamSimple(map, prefix + "LimitOrdererCount", this.LimitOrdererCount);
        }
    }
}

