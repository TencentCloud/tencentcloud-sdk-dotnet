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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class CreateLogUsageDetailExportRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>起始时间，RFC3339 格式（例如：2026-10-01T00:00:00+08:00）。最大 32 字符。必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("From")]
        public string From{ get; set; }

        /// <summary>
        /// <p>结束时间，RFC3339 格式（例如：2026-10-02T00:00:00+08:00）。最大 32 字符。必填，且必须晚于 From。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("To")]
        public string To{ get; set; }

        /// <summary>
        /// <p>服务类型。必填。取值：</p><ul><li>tokenhub：TokenHub 按量付费</li><li>token_plan_personal_common：TokenPlan 个人版</li><li>token_plan_personal_hy：TokenPlan 个人版（混元）</li><li>token_plan_enterprise：TokenPlan 企业版</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// <p>排序方向。取值：</p><ul><li>asc：按时间升序</li><li>desc：按时间降序（默认）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public string Sort{ get; set; }

        /// <summary>
        /// <p>在线推理服务 ID（endpoint id）。选填，仅 tokenhub 场景生效。可通过 DescribeEndpointList 接口获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// <p>套餐 ID。选填，仅 token_plan_enterprise 场景生效。可通过 DescribeTokenPlanList 接口获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeamId")]
        public string TeamId{ get; set; }

        /// <summary>
        /// <p>APIKey ID 精确过滤。选填。可通过 DescribeApiKeyList 或 DescribeTokenPlanApiKeyList 接口获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyId")]
        public string ApiKeyId{ get; set; }

        /// <summary>
        /// <p>HTTP 状态码过滤（如 200、429）。选填，仅 tokenhub 场景生效。取值为三位数字字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>模糊搜索关键字（匹配 request_id / api_key_id 等）。选填。支持字母、数字、点、下划线和中划线，最大 128 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>模型分类过滤。选填。取值：llm / embedding / multimodal / vision / speech。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelType")]
        public string ModelType{ get; set; }

        /// <summary>
        /// <p>模型 ID 精确过滤（如 glm-4.5-turbo）。选填。可通过 DescribeModelList 接口获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        public string ModelId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "From", this.From);
            this.SetParamSimple(map, prefix + "To", this.To);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamSimple(map, prefix + "Sort", this.Sort);
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "TeamId", this.TeamId);
            this.SetParamSimple(map, prefix + "ApiKeyId", this.ApiKeyId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "ModelType", this.ModelType);
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
        }
    }
}

