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

namespace TencentCloud.Dbbrain.V20210527.Models
{
    using System.Collections.Generic;

    public class Aggregation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 平均执行时间（ms）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvgExecTime")]
        public long? AvgExecTime{ get; set; }

        /// <summary>
        /// 平均扫描行数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvgDocsExamined")]
        public long? AvgDocsExamined{ get; set; }

        /// <summary>
        /// 产生慢查次数（/天）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlowLogCount")]
        public long? SlowLogCount{ get; set; }

        /// <summary>
        /// 内存排序次数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortCount")]
        public long? SortCount{ get; set; }

        /// <summary>
        /// 慢查模板概览。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlowLogs")]
        public string[] SlowLogs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AvgExecTime", this.AvgExecTime);
            this.SetParamSimple(map, prefix + "AvgDocsExamined", this.AvgDocsExamined);
            this.SetParamSimple(map, prefix + "SlowLogCount", this.SlowLogCount);
            this.SetParamSimple(map, prefix + "SortCount", this.SortCount);
            this.SetParamArraySimple(map, prefix + "SlowLogs.", this.SlowLogs);
        }
    }
}

