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

    public class CreateAgentMemoryEvolutionReviewResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 进化记录 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvolutionId")]
        public string EvolutionId{ get; set; }

        /// <summary>
        /// 审批 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReviewId")]
        public string ReviewId{ get; set; }

        /// <summary>
        /// 审批状态：受理时恒为 SUBMITTING（整轮驳回也一样，后台首次跟踪后变为 REJECTED）；命中 ClientToken 时是首次审批当前的状态，可能已是终态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 发布的变更数，取自 kinfra 审批响应；响应没拿到时用最近一次拉全后的计数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AcceptedChangeCount")]
        public long? AcceptedChangeCount{ get; set; }

        /// <summary>
        /// 未发布（被单条驳回）的变更数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RejectedChangeCount")]
        public long? RejectedChangeCount{ get; set; }

        /// <summary>
        /// 审批人
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reviewer")]
        public MemberRef Reviewer{ get; set; }

        /// <summary>
        /// 审批时间（RFC3339，UTC）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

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
            this.SetParamSimple(map, prefix + "EvolutionId", this.EvolutionId);
            this.SetParamSimple(map, prefix + "ReviewId", this.ReviewId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "AcceptedChangeCount", this.AcceptedChangeCount);
            this.SetParamSimple(map, prefix + "RejectedChangeCount", this.RejectedChangeCount);
            this.SetParamObj(map, prefix + "Reviewer.", this.Reviewer);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

