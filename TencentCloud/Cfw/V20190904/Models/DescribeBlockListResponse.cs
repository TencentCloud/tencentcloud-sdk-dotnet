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

    public class DescribeBlockListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 阻断记录集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public BlockInfo[] Data{ get; set; }

        /// <summary>
        /// 置顶阻断记录集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopData")]
        public BlockInfo[] TopData{ get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// 置顶数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopCount")]
        public long? TopCount{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "Data.", this.Data);
            this.SetParamArrayObj(map, prefix + "TopData.", this.TopData);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "TopCount", this.TopCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

