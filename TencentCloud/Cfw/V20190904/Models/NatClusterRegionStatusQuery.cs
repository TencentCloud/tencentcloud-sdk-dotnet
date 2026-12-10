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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class NatClusterRegionStatusQuery : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>云联网ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnId")]
        public string CcnId{ get; set; }

        /// <summary>
        /// <p>NAT网关ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatInsId")]
        public string NatInsId{ get; set; }

        /// <summary>
        /// <p>资产类型，取值：nat_ccn-CCN+NAT场景，nat-独立NAT场景</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// <p>引流路由方法，0-多路由表模式，1-策略路由模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoutingMode")]
        public long? RoutingMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CcnId", this.CcnId);
            this.SetParamSimple(map, prefix + "NatInsId", this.NatInsId);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "RoutingMode", this.RoutingMode);
        }
    }
}

