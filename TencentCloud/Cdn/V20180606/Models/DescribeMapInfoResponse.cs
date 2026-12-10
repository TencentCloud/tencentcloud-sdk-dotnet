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

namespace TencentCloud.Cdn.V20180606.Models
{
    using System.Collections.Generic;

    public class DescribeMapInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 映射关系数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MapInfoList")]
        public MapInfo[] MapInfoList{ get; set; }

        /// <summary>
        /// 服务端区域id和子区域id的映射关系。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerRegionRelation")]
        public RegionMapRelation[] ServerRegionRelation{ get; set; }

        /// <summary>
        /// 客户端区域id和子区域id的映射关系。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientRegionRelation")]
        public RegionMapRelation[] ClientRegionRelation{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "MapInfoList.", this.MapInfoList);
            this.SetParamArrayObj(map, prefix + "ServerRegionRelation.", this.ServerRegionRelation);
            this.SetParamArrayObj(map, prefix + "ClientRegionRelation.", this.ClientRegionRelation);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

