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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class DescribeClusterMonitorInfosRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 引擎Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngineId")]
        public string DataEngineId{ get; set; }

        /// <summary>
        /// 任务创建时间的起始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeStart")]
        public string TimeStart{ get; set; }

        /// <summary>
        /// 任务创建时间的结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeEnd")]
        public string TimeEnd{ get; set; }

        /// <summary>
        /// 指标名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DataEngineId", this.DataEngineId);
            this.SetParamSimple(map, prefix + "TimeStart", this.TimeStart);
            this.SetParamSimple(map, prefix + "TimeEnd", this.TimeEnd);
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
        }
    }
}

