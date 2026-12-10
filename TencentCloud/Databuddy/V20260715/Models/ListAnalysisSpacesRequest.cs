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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class ListAnalysisSpacesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>工作空间 ID。可从当前 DataBuddy 工作空间上下文获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>分析空间类型过滤，枚举值：1=普通空间（默认），2=临时分析空间；null/0 视为 1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceType")]
        public long? SpaceType{ get; set; }

        /// <summary>
        /// <p>页码，从 1 开始；未传默认 1，显式传入必须大于等于 1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>每页数量；未传默认 10，显式传入必须在 10 到 200 之间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>名称关键字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>分析空间id列表（通过listAnalysisSpace接口获取）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisSpaceIds")]
        public string[] AnalysisSpaceIds{ get; set; }

        /// <summary>
        /// <p>起始更新时间，毫秒时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartUpdateTime")]
        public long? StartUpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "SpaceType", this.SpaceType);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamArraySimple(map, prefix + "AnalysisSpaceIds.", this.AnalysisSpaceIds);
            this.SetParamSimple(map, prefix + "StartUpdateTime", this.StartUpdateTime);
        }
    }
}

