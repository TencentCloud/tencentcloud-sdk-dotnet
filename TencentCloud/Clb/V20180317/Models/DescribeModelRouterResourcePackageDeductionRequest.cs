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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class DescribeModelRouterResourcePackageDeductionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>抵扣起始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductionTimeBegin")]
        public string DeductionTimeBegin{ get; set; }

        /// <summary>
        /// <p>抵扣截止时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductionTimeEnd")]
        public string DeductionTimeEnd{ get; set; }

        /// <summary>
        /// <p>模型路由资源包Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelRouterResourcePackageId")]
        public string ModelRouterResourcePackageId{ get; set; }

        /// <summary>
        /// <p>返回的数量</p><p>取值范围：[0, 100]</p><p>默认值：20</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>数据偏移量</p><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>排序方式：asc，desc</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortBy")]
        public string SortBy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeductionTimeBegin", this.DeductionTimeBegin);
            this.SetParamSimple(map, prefix + "DeductionTimeEnd", this.DeductionTimeEnd);
            this.SetParamSimple(map, prefix + "ModelRouterResourcePackageId", this.ModelRouterResourcePackageId);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "SortBy", this.SortBy);
        }
    }
}

