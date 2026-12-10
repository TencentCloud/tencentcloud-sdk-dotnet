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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class DescribeTaskResultSummaryResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 严重风险影响的节点数量,返回7天数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SeriousRiskNodeCount")]
        public ulong?[] SeriousRiskNodeCount{ get; set; }

        /// <summary>
        /// 高风险影响的节点的数量,返回7天数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighRiskNodeCount")]
        public ulong?[] HighRiskNodeCount{ get; set; }

        /// <summary>
        /// 中风险检查项的节点数量,返回7天数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MiddleRiskNodeCount")]
        public ulong?[] MiddleRiskNodeCount{ get; set; }

        /// <summary>
        /// 提示风险检查项的节点数量,返回7天数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HintRiskNodeCount")]
        public ulong?[] HintRiskNodeCount{ get; set; }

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
            this.SetParamArraySimple(map, prefix + "SeriousRiskNodeCount.", this.SeriousRiskNodeCount);
            this.SetParamArraySimple(map, prefix + "HighRiskNodeCount.", this.HighRiskNodeCount);
            this.SetParamArraySimple(map, prefix + "MiddleRiskNodeCount.", this.MiddleRiskNodeCount);
            this.SetParamArraySimple(map, prefix + "HintRiskNodeCount.", this.HintRiskNodeCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

