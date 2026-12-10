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

namespace TencentCloud.Ssa.V20180608.Models
{
    using System.Collections.Generic;

    public class DescribeAssetListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资产列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetList")]
        public AssetList AssetList{ get; set; }

        /// <summary>
        /// 聚合数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AggregationData")]
        public AggregationObj[] AggregationData{ get; set; }

        /// <summary>
        /// 命名空间数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NamespaceData")]
        public string[] NamespaceData{ get; set; }

        /// <summary>
        /// 唯一请求 ID，每次请求都会返回。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "AssetList.", this.AssetList);
            this.SetParamArrayObj(map, prefix + "AggregationData.", this.AggregationData);
            this.SetParamArraySimple(map, prefix + "NamespaceData.", this.NamespaceData);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

