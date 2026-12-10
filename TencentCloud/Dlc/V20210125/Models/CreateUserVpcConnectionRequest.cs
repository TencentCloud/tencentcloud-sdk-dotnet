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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class CreateUserVpcConnectionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 用户vpcid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserVpcId")]
        public string UserVpcId{ get; set; }

        /// <summary>
        /// 用户子网
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserSubnetId")]
        public string UserSubnetId{ get; set; }

        /// <summary>
        /// 用户终端节点名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserVpcEndpointName")]
        public string UserVpcEndpointName{ get; set; }

        /// <summary>
        /// 引擎网络ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineNetworkId")]
        public string EngineNetworkId{ get; set; }

        /// <summary>
        /// 手动指定vip，不填自动分配子网下的一个ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserVpcEndpointVip")]
        public string UserVpcEndpointVip{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserVpcId", this.UserVpcId);
            this.SetParamSimple(map, prefix + "UserSubnetId", this.UserSubnetId);
            this.SetParamSimple(map, prefix + "UserVpcEndpointName", this.UserVpcEndpointName);
            this.SetParamSimple(map, prefix + "EngineNetworkId", this.EngineNetworkId);
            this.SetParamSimple(map, prefix + "UserVpcEndpointVip", this.UserVpcEndpointVip);
        }
    }
}

