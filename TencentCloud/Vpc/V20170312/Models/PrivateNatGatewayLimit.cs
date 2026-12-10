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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class PrivateNatGatewayLimit : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 私有网络唯一`ID`。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqVpcId")]
        public string UniqVpcId{ get; set; }

        /// <summary>
        /// Vpc下总计可创建私网网关数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalLimit")]
        public ulong? TotalLimit{ get; set; }

        /// <summary>
        /// 可创建私网网关数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Available")]
        public ulong? Available{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UniqVpcId", this.UniqVpcId);
            this.SetParamSimple(map, prefix + "TotalLimit", this.TotalLimit);
            this.SetParamSimple(map, prefix + "Available", this.Available);
        }
    }
}

