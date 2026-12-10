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

namespace TencentCloud.Cme.V20191029.Models
{
    using System.Collections.Generic;

    public class ListMediaResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 符合条件的媒体记录总数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaterialTotalCount")]
        public long? MaterialTotalCount{ get; set; }

        /// <summary>
        /// 浏览分类路径下的媒体列表信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaterialInfoSet")]
        public MaterialInfo[] MaterialInfoSet{ get; set; }

        /// <summary>
        /// 浏览分类路径下的一级子类。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassInfoSet")]
        public ClassInfo[] ClassInfoSet{ get; set; }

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
            this.SetParamSimple(map, prefix + "MaterialTotalCount", this.MaterialTotalCount);
            this.SetParamArrayObj(map, prefix + "MaterialInfoSet.", this.MaterialInfoSet);
            this.SetParamArrayObj(map, prefix + "ClassInfoSet.", this.ClassInfoSet);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

