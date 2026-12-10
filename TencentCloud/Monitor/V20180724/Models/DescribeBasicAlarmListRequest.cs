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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class DescribeBasicAlarmListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>接口模块名，当前取值monitor</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// <p>起始时间，默认一天前的时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// <p>结束时间，默认当前时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// <p>分页参数，每页返回的数量，取值1~100，默认20</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>分页参数，页偏移量，从0开始计数，默认0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>根据发生时间排序，取值ASC或DESC</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OccurTimeOrder")]
        public string OccurTimeOrder{ get; set; }

        /// <summary>
        /// <p>根据项目ID过滤</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectIds")]
        public long?[] ProjectIds{ get; set; }

        /// <summary>
        /// <p>根据策略类型过滤</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViewNames")]
        public string[] ViewNames{ get; set; }

        /// <summary>
        /// <p>根据告警状态过滤</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmStatus")]
        public long?[] AlarmStatus{ get; set; }

        /// <summary>
        /// <p>根据告警对象过滤</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjLike")]
        public string ObjLike{ get; set; }

        /// <summary>
        /// <p>根据实例组ID过滤</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceGroupIds")]
        public long?[] InstanceGroupIds{ get; set; }

        /// <summary>
        /// <p>根据指标名过滤</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricNames")]
        public string[] MetricNames{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "OccurTimeOrder", this.OccurTimeOrder);
            this.SetParamArraySimple(map, prefix + "ProjectIds.", this.ProjectIds);
            this.SetParamArraySimple(map, prefix + "ViewNames.", this.ViewNames);
            this.SetParamArraySimple(map, prefix + "AlarmStatus.", this.AlarmStatus);
            this.SetParamSimple(map, prefix + "ObjLike", this.ObjLike);
            this.SetParamArraySimple(map, prefix + "InstanceGroupIds.", this.InstanceGroupIds);
            this.SetParamArraySimple(map, prefix + "MetricNames.", this.MetricNames);
        }
    }
}

