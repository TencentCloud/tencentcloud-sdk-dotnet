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

namespace TencentCloud.Workbuddyenterprise.V20260709.Models
{
    using System.Collections.Generic;

    public class DescribeMemoryEvolutionReviewListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 满足过滤条件的总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// 待审中 48 小时内到期的数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiringSoonCount")]
        public long? ExpiringSoonCount{ get; set; }

        /// <summary>
        /// 待办列表（分页后），最近创建的在前；空为 []
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReviewSet")]
        public MemoryEvolutionTodo[] ReviewSet{ get; set; }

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
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "ExpiringSoonCount", this.ExpiringSoonCount);
            this.SetParamArrayObj(map, prefix + "ReviewSet.", this.ReviewSet);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

