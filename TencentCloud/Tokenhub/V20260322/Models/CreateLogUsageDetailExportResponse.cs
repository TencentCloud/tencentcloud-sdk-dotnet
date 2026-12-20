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

    public class CreateLogUsageDetailExportResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>导出任务 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExportId")]
        public string ExportId{ get; set; }

        /// <summary>
        /// <p>任务状态。取值：</p><ul><li>pending：排队中，等待后台推进</li><li>exporting：CLS 导出中</li><li>merging：CLS 已完成，正在回填结算状态并生成文件</li><li>completed：已完成，DownloadUrl 可用</li><li>failed：失败</li><li>expired：已过期</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>实际生效的起始时间，RFC3339 格式。若请求的 From 早于日志保留期，会被裁剪到此值，此时 Truncated 为 true。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveFrom")]
        public string EffectiveFrom{ get; set; }

        /// <summary>
        /// <p>日志主题当前保留天数。由 CLS 主题配置动态读取，非固定值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionDays")]
        public long? RetentionDays{ get; set; }

        /// <summary>
        /// <p>是否因超出日志保留期被裁剪。为 true 表示请求的起始时间早于保留期，仅导出了保留期内的数据。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Truncated")]
        public bool? Truncated{ get; set; }

        /// <summary>
        /// <p>预估导出条数。预检为强制步骤，创建前必定执行；本字段为预检得到的精确行数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EstimatedRows")]
        public long? EstimatedRows{ get; set; }

        /// <summary>
        /// <p>实际创建的分片数。CLS 单任务有 5000 万条上限，数据量较大时会自动分片。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardCount")]
        public long? ShardCount{ get; set; }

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
            this.SetParamSimple(map, prefix + "ExportId", this.ExportId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "EffectiveFrom", this.EffectiveFrom);
            this.SetParamSimple(map, prefix + "RetentionDays", this.RetentionDays);
            this.SetParamSimple(map, prefix + "Truncated", this.Truncated);
            this.SetParamSimple(map, prefix + "EstimatedRows", this.EstimatedRows);
            this.SetParamSimple(map, prefix + "ShardCount", this.ShardCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

