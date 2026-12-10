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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class AnalyzeAuditLogsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例 ID。可通过 [DescribeDBInstances](https://cloud.tencent.com/document/product/236/15872) 接口获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 要分析的日志开始时间，格式为："2023-02-16 00:00:20"。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// 要分析的日志结束时间，格式为："2023-02-16 00:10:20"。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// 聚合维度的排序条件。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AggregationConditions")]
        public AggregationCondition[] AggregationConditions{ get; set; }

        /// <summary>
        /// 已废弃。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditLogFilter")]
        [System.Obsolete]
        public AuditLogFilter AuditLogFilter{ get; set; }

        /// <summary>
        /// 该过滤条件下的审计日志结果集作为分析日志。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogFilter")]
        public InstanceAuditLogFilters[] LogFilter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamArrayObj(map, prefix + "AggregationConditions.", this.AggregationConditions);
            this.SetParamObj(map, prefix + "AuditLogFilter.", this.AuditLogFilter);
            this.SetParamArrayObj(map, prefix + "LogFilter.", this.LogFilter);
        }
    }
}

