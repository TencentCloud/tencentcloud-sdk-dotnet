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

    public class DescribeVulFixRecommendListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>漏洞列表。首项固定为当前漏洞（IsCurrent=true），其余为推荐合并修复的漏洞</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public VulFixRecommendItem[] Data{ get; set; }

        /// <summary>
        /// <p>总数量，含当前漏洞</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>推荐漏洞数量，不含当前漏洞</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecommendCount")]
        public long? RecommendCount{ get; set; }

        /// <summary>
        /// <p>当前漏洞在所选资产上命中的组件名称列表，用于前端展示「相同资产+相同组件」提示</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaseComponents")]
        public string[] BaseComponents{ get; set; }

        /// <summary>
        /// <p>全量漏洞ID列表（含当前漏洞）。用于前端跨页全选后提交修复任务，避免分页导致漏选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllVulIds")]
        public long?[] AllVulIds{ get; set; }

        /// <summary>
        /// <p>推荐结果是否被截断。<br>true 表示所选资产数超过 500，或推荐漏洞数超过 50，本次未返回完整推荐</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Truncated")]
        public bool? Truncated{ get; set; }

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
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "RecommendCount", this.RecommendCount);
            this.SetParamArraySimple(map, prefix + "BaseComponents.", this.BaseComponents);
            this.SetParamArraySimple(map, prefix + "AllVulIds.", this.AllVulIds);
            this.SetParamSimple(map, prefix + "Truncated", this.Truncated);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

