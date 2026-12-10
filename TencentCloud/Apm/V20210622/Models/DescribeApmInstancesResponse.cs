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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class DescribeApmInstancesResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>APM 业务系统列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Instances")]
        public ApmInstanceDetail[] Instances{ get; set; }

        /// <summary>
        /// <p>总数</p><p>单位：个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>页码，从1开始 </p><p>单位：页</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageIndex")]
        public long? PageIndex{ get; set; }

        /// <summary>
        /// <p>每页数量，默认20，最大100</p><p>单位：个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "Instances.", this.Instances);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "PageIndex", this.PageIndex);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

