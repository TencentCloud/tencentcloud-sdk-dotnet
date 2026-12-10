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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeAssetTagAttributesResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>过滤条件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterConditions")]
        public FilterDataObject[] FilterConditions{ get; set; }

        /// <summary>
        /// <p>打标策略通用属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaggingAttributes")]
        public FilterDataObject[] TaggingAttributes{ get; set; }

        /// <summary>
        /// <p>已有标签键列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagKeyList")]
        public FilterDataObject[] TagKeyList{ get; set; }

        /// <summary>
        /// <p>可选颜色列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColorOptions")]
        public FilterDataObject[] ColorOptions{ get; set; }

        /// <summary>
        /// <p>资产类型列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeList")]
        public FilterDataObject[] AssetTypeList{ get; set; }

        /// <summary>
        /// <p>标签树</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagTree")]
        public AssetTagTreeNode[] TagTree{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "FilterConditions.", this.FilterConditions);
            this.SetParamArrayObj(map, prefix + "TaggingAttributes.", this.TaggingAttributes);
            this.SetParamArrayObj(map, prefix + "TagKeyList.", this.TagKeyList);
            this.SetParamArrayObj(map, prefix + "ColorOptions.", this.ColorOptions);
            this.SetParamArrayObj(map, prefix + "AssetTypeList.", this.AssetTypeList);
            this.SetParamArrayObj(map, prefix + "TagTree.", this.TagTree);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

